<#
.SYNOPSIS
Runs the pilot training on the default configuration, measures its time and evaluates the model in short matches.

.DESCRIPTION
Loads the Release assemblies (run Build.ps1 -Configuration Release first) and writes to OutputDirectory:
pilot-weights.txt, pilot-progress.csv, pilot-curve.csv, pilot-curve.png and pilot-training.md.
Training: TdTrainer on ExperimentConfig.Default with Games, ControlInterval and ControlGames taken from the parameters,
new Random(Seed); one stopwatch that pauses during the control matches measures the training time.
Control: every ControlInterval games and after the last game, LearnedPlayer of depth 1 on the current weights plays
ControlGames games against RandomPlayer and against GreedyPlayer (openings new Random(Seed + 1), Random player
new Random(Seed + 2), new generators at every point), as the control points of the trainer.
Final evaluation: the trained model and the model with zero weights, EvaluationGames games against each opponent:
depth 1 against RandomPlayer and GreedyPlayer, depth 2 against AlphaBetaPlayer with HeuristicEvaluator of depth 2;
openings new Random(1001), Random player new Random(1002) - seeds apart from training and control.

.EXAMPLE
powershell -NoProfile -ExecutionPolicy Bypass -File scripts\Train-Pilot.ps1 -OutputDirectory D:\Measurements
#>
param(
    [Parameter(Mandatory = $true)]
    [string]$OutputDirectory,
    [ValidateRange(1, 10000000)]
    [int]$Games = 50000,
    [ValidateRange(1, 10000000)]
    [int]$ControlInterval = 5000,
    [ValidateRange(1, 100000)]
    [int]$ControlGames = 100,
    [ValidateRange(1, 100000)]
    [int]$EvaluationGames = 200
)
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$culture = [Globalization.CultureInfo]::InvariantCulture
$progressInterval = 1000
$forecastGames = 50000
$thresholdMinutes = 20
$evaluationOpeningsSeed = 1001
$evaluationRandomSeed = 1002
$controlDepth = 1
$chartWidth = 800
$chartHeight = 500
$newLine = "`r`n"

function Import-ReleaseAssembly([string]$path) {
    if (-not (Test-Path -LiteralPath $path -PathType Leaf)) {
        throw "Release assembly was not found: $path. Run Build.ps1 -Configuration Release first."
    }
    Add-Type -Path $path
}

function Format-Number([double]$value, [string]$format) {
    return $value.ToString($format, $culture)
}

function Get-RepositoryHead([string]$repositoryRoot) {
    try {
        $output = @(& git -C $repositoryRoot rev-parse HEAD 2>$null)
        if ($LASTEXITCODE -eq 0 -and $output.Count -gt 0) {
            return ([string]$output[0]).Trim()
        }
    }
    catch {
    }
    return 'unknown'
}

function Get-ReportHeader([string]$title, [string]$repositoryRoot, [string]$parameters) {
    $processor = @(Get-CimInstance -ClassName Win32_Processor)[0]
    $system = Get-CimInstance -ClassName Win32_OperatingSystem
    $lines = @(
        "# $title",
        '',
        '| Item | Value |',
        '| --- | --- |',
        ('| Date | ' + (Get-Date).ToString('yyyy-MM-dd HH:mm:ss zzz', $culture) + ' |'),
        ('| Repository HEAD | ' + (Get-RepositoryHead $repositoryRoot) + ' |'),
        ('| Processor | ' + ([string]$processor.Name).Trim() + ' |'),
        ('| Logical processors | ' + [Environment]::ProcessorCount.ToString($culture) + ' |'),
        ('| Operating system | ' + $system.Caption + ' ' + $system.Version + ' |'),
        ('| PowerShell | ' + $PSVersionTable.PSVersion.ToString() + ' |'),
        '| Configuration | Release |',
        ('| Parameters | ' + $parameters + ' |'),
        # Protocol of A.6: the versions of the evaluators and of the weights file, and the tie-breaking rule.
        '| Heuristic weights version | h1 |',
        ('| Feature schema | ' + [Reversi.AI.FeatureExtractor]::SchemaVersion.ToString($culture) + ' |'),
        '| Weights format | REVERSI-WEIGHTS v1 |',
        '| Tie-breaking | the first move in the cell order (c = 8·r + k) among equal scores |')
    return $lines
}

function Write-TextFile([string]$path, [string[]]$lines) {
    [IO.File]::WriteAllText($path, (($lines -join $newLine) + $newLine), (New-Object Text.UTF8Encoding($false)))
}

function Get-InnerException([Exception]$exception) {
    while ($exception -is [Management.Automation.MethodInvocationException] -and $null -ne $exception.InnerException) {
        $exception = $exception.InnerException
    }
    return $exception
}

# Factory of LearnedPlayer on the given weights and depth for MatchRunner.
function New-LearnedFactory($weights, [int]$depth) {
    $evaluator = [Reversi.AI.LinearEvaluator]::new($weights)
    return [Func[Reversi.Core.PlayerColor, Reversi.Core.Player]]{
        param($color)
        [Reversi.AI.LearnedPlayer]::new($color, $evaluator, $depth)
    }.GetNewClosure()
}

function New-RandomFactory([int]$seed) {
    $generator = New-Object Random $seed
    return [Func[Reversi.Core.PlayerColor, Reversi.Core.Player]]{
        param($color)
        [Reversi.AI.RandomPlayer]::new($color, $generator)
    }.GetNewClosure()
}

function New-GreedyFactory {
    return [Func[Reversi.Core.PlayerColor, Reversi.Core.Player]]{
        param($color)
        [Reversi.AI.GreedyPlayer]::new($color)
    }
}

function New-AlphaBetaFactory([double]$scale, [int]$depth) {
    $heuristic = [Reversi.AI.HeuristicEvaluator]::new($scale)
    return [Func[Reversi.Core.PlayerColor, Reversi.Core.Player]]{
        param($color)
        [Reversi.AI.AlphaBetaPlayer]::new($color, $heuristic, $depth)
    }.GetNewClosure()
}

function Format-Result($result) {
    return [string]$result.Wins + '-' + $result.Draws + '-' + $result.Losses
}

function Invoke-Match($first, $second, [int]$openingsSeed, [int]$games) {
    $runner = [Reversi.AI.MatchRunner]::new($first, $second, (New-Object Random $openingsSeed))
    return $runner.Run($games, [Threading.CancellationToken]::None)
}

try {
    $repositoryRoot = Split-Path -Parent $PSScriptRoot
    $binary = Join-Path $repositoryRoot 'src\Reversi.AI\bin\Release'
    foreach ($name in @('Reversi.History.dll', 'Reversi.Algebra.dll', 'Reversi.Core.dll', 'Reversi.AI.dll')) {
        Import-ReleaseAssembly (Join-Path $binary $name)
    }
    Add-Type -AssemblyName System.Drawing
    Import-ReleaseAssembly (Join-Path $repositoryRoot 'src\Reversi.Rendering\bin\Release\Reversi.Rendering.dll')
    if (-not [IO.Path]::IsPathRooted($OutputDirectory) -or -not (Test-Path -LiteralPath $OutputDirectory -PathType Container)) {
        throw "Output directory was not found: $OutputDirectory. Pass the full path of an existing folder."
    }

    $default = [Reversi.AI.ExperimentConfig]::Default
    $config = [Reversi.AI.ExperimentConfig]::new($Games, $default.AlphaStart, $default.AlphaEnd, $default.EpsilonStart,
        $default.EpsilonEnd, $ControlInterval, $ControlGames, $default.HeuristicScale, $default.Seed)
    $parameters = '-Games ' + $Games + ' -ControlInterval ' + $ControlInterval + ' -ControlGames ' + $ControlGames +
        ' -EvaluationGames ' + $EvaluationGames
    Write-Output ('Pilot training: ' + $parameters)
    Write-Output ('Configuration: ' + $config.ToString())

    $none = [Threading.CancellationToken]::None
    $controlOpeningsSeed = [int]([long]$config.Seed + 1)
    $controlRandomSeed = [int]([long]$config.Seed + 2)
    $trainer = [Reversi.AI.TdTrainer]::new($config, (New-Object Random $config.Seed))
    $progressRows = @('games,training_seconds')
    $curveRows = @('games,random_score,greedy_score')
    $curveGames = New-Object Collections.Generic.List[int]
    $curveRandom = New-Object Collections.Generic.List[double]
    $curveGreedy = New-Object Collections.Generic.List[double]
    $controlLines = @()
    $watch = New-Object Diagnostics.Stopwatch
    $watch.Start()
    for ($game = 1; $game -le $Games; $game++) {
        $trainer.TrainGame($none)
        $isLast = $game -eq $Games
        if ($game % $progressInterval -eq 0 -or $isLast) {
            $seconds = $watch.Elapsed.TotalSeconds
            $progressRows += $game.ToString($culture) + ',' + (Format-Number $seconds '0.000')
            Write-Output ('Games ' + $game + '/' + $Games + ', training ' + (Format-Number $seconds '0.0') + ' s')
        }
        if ($game % $ControlInterval -eq 0 -or $isLast) {
            $watch.Stop()
            $learned = New-LearnedFactory $trainer.Weights $controlDepth
            $againstRandom = Invoke-Match $learned (New-RandomFactory $controlRandomSeed) $controlOpeningsSeed $ControlGames
            $againstGreedy = Invoke-Match $learned (New-GreedyFactory) $controlOpeningsSeed $ControlGames
            $curveGames.Add($game)
            $curveRandom.Add($againstRandom.Score)
            $curveGreedy.Add($againstGreedy.Score)
            $curveRows += $game.ToString($culture) + ',' + (Format-Number $againstRandom.Score 'R') + ',' + (Format-Number $againstGreedy.Score 'R')
            $controlLines += '| ' + $game + ' | ' + (Format-Result $againstRandom) + ' | ' + (Format-Number $againstRandom.Score '0.000') +
                ' | ' + (Format-Result $againstGreedy) + ' | ' + (Format-Number $againstGreedy.Score '0.000') + ' |'
            Write-Output ('Control at ' + $game + ': Random ' + (Format-Number $againstRandom.Score '0.000') + ', Greedy ' +
                (Format-Number $againstGreedy.Score '0.000'))
            $watch.Start()
        }
    }
    $watch.Stop()
    $trainingSeconds = $watch.Elapsed.TotalSeconds
    $perThousand = $trainingSeconds * $progressInterval / $Games
    $forecastSeconds = $trainingSeconds * $forecastGames / $Games
    Write-Output ('Training time: ' + (Format-Number $trainingSeconds '0.0') + ' s, forecast for ' + $forecastGames + ' games ' +
        (Format-Number ($forecastSeconds / 60) '0.0') + ' min')

    $weights = $trainer.Weights
    $weightsPath = Join-Path $OutputDirectory 'pilot-weights.txt'
    [Reversi.AI.WeightsStorage]::Save($weightsPath, $weights, $config.ToString())

    # Final evaluation on seeds apart from training and control.
    $models = @(
        [pscustomobject]@{ Name = 'trained'; Weights = $weights },
        [pscustomobject]@{ Name = 'zero'; Weights = [Reversi.Algebra.SparseVector]::new([Reversi.AI.FeatureExtractor]::Dimension) })
    $evaluationLines = @()
    $matchWatch = New-Object Diagnostics.Stopwatch
    foreach ($model in $models) {
        $opponents = @(
            [pscustomobject]@{ Name = 'RandomPlayer'; Depth = 1; Factory = (New-RandomFactory $evaluationRandomSeed) },
            [pscustomobject]@{ Name = 'GreedyPlayer'; Depth = 1; Factory = (New-GreedyFactory) },
            [pscustomobject]@{ Name = 'AlphaBetaPlayer, HeuristicEvaluator, depth 2'; Depth = 2; Factory = (New-AlphaBetaFactory $config.HeuristicScale 2) })
        foreach ($opponent in $opponents) {
            $matchWatch.Restart()
            $result = Invoke-Match (New-LearnedFactory $model.Weights $opponent.Depth) $opponent.Factory $evaluationOpeningsSeed $EvaluationGames
            $matchWatch.Stop()
            $evaluationLines += '| ' + $opponent.Name + ' | ' + $opponent.Depth + ' | ' + $model.Name + ' | ' + $result.Wins + ' | ' +
                $result.Draws + ' | ' + $result.Losses + ' | ' + (Format-Number $result.Score '0.000') + ' | ' +
                (Format-Number $matchWatch.Elapsed.TotalSeconds '0.0') + ' |'
            Write-Output ('Evaluation ' + $model.Name + ' against ' + $opponent.Name + ': ' + $result.ToString() + ', ' +
                (Format-Number $matchWatch.Elapsed.TotalSeconds '0.0') + ' s')
        }
    }

    $bitmap = New-Object Drawing.Bitmap $chartWidth, $chartHeight
    try {
        $graphics = [Drawing.Graphics]::FromImage($bitmap)
        try {
            [Reversi.Rendering.LearningCurveChart]::Draw($graphics, (New-Object Drawing.Rectangle 0, 0, $chartWidth, $chartHeight),
                $curveGames.ToArray(), $curveRandom.ToArray(), $curveGreedy.ToArray())
        }
        finally {
            $graphics.Dispose()
        }
        $bitmap.Save((Join-Path $OutputDirectory 'pilot-curve.png'), [Drawing.Imaging.ImageFormat]::Png)
    }
    finally {
        $bitmap.Dispose()
    }

    $markdown = @(Get-ReportHeader 'Pilot training' $repositoryRoot $parameters)
    $markdown += @(
        '',
        '## Configuration',
        '',
        ('- Training: ' + $config.ToString() + ' (ExperimentConfig.Default with games, interval and control from the parameters), ' +
            'TdTrainer with new Random(' + $config.Seed + ').'),
        ('- Control: every ' + $ControlInterval + ' games and after the last one; LearnedPlayer of depth ' + $controlDepth + ' plays ' +
            $ControlGames + ' games against RandomPlayer and against GreedyPlayer; openings new Random(' + $controlOpeningsSeed +
            '), Random player new Random(' + $controlRandomSeed + ').'),
        ('- Final evaluation: ' + $EvaluationGames + ' games against each opponent; openings new Random(' + $evaluationOpeningsSeed +
            '), Random player new Random(' + $evaluationRandomSeed + '); the zero model has all weights 0.'),
        '- Score: (W + D/2) / N of LearnedPlayer.')
    if ($Games % $ControlInterval -ne 0) {
        $markdown += '- A control point is also taken after the last game when Games is not a multiple of ControlInterval.'
    }
    $markdown += @(
        '',
        '## Training time',
        '',
        'Training time excludes the control matches.',
        '',
        '| Measure | Value |',
        '| --- | --- |',
        ('| Games | ' + $Games + ' |'),
        ('| Training time, s | ' + (Format-Number $trainingSeconds '0.0') + ' |'),
        ('| Per 1000 games, s | ' + (Format-Number $perThousand '0.00') + ' |'),
        ('| Forecast for ' + $forecastGames + ' games, min | ' + (Format-Number ($forecastSeconds / 60) '0.0') + ' |'))
    if ($forecastSeconds -gt $thresholdMinutes * 60) {
        $markdown += @('', ('Training time exceeds ' + $thresholdMinutes + ' minutes.'))
        Write-Output ('Training time exceeds ' + $thresholdMinutes + ' minutes.')
    }
    $markdown += @(
        '',
        '## Learning curve',
        '',
        'Control matches (pilot-curve.csv, pilot-curve.png); W-D-L of LearnedPlayer.',
        '',
        '| Games | Random W-D-L | Random score | Greedy W-D-L | Greedy score |',
        '| --- | --- | --- | --- | --- |')
    $markdown += $controlLines
    $markdown += @(
        '',
        '## Final evaluation',
        '',
        '| Opponent | Depth | Model | W | D | L | Score | Time, s |',
        '| --- | --- | --- | --- | --- | --- | --- | --- |')
    $markdown += $evaluationLines

    Write-TextFile (Join-Path $OutputDirectory 'pilot-progress.csv') $progressRows
    Write-TextFile (Join-Path $OutputDirectory 'pilot-curve.csv') $curveRows
    Write-TextFile (Join-Path $OutputDirectory 'pilot-training.md') $markdown
    Write-Output ('Written: pilot-weights.txt, pilot-progress.csv, pilot-curve.csv, pilot-curve.png, pilot-training.md in ' + $OutputDirectory)
    exit 0
}
catch {
    [Console]::Error.WriteLine((Get-InnerException $_.Exception).Message)
    exit 1
}
