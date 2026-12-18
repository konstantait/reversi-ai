<#
.SYNOPSIS
Measures the move time of the alpha-beta search at depths 2 to 6 on reference positions and the cancellation latency.

.DESCRIPTION
Loads the Release assemblies (run Build.ps1 -Configuration Release first) and writes to OutputDirectory:
alphabeta-positions.txt, alphabeta-timing.csv, alphabeta-cancel.csv and alphabeta-timing.md.
Reference positions: 5 games of RandomPlayer against RandomPlayer with one generator new Random(Seed); the positions
before moves 10, 20, 30 and 40 (Game.MoveNumber). A game that ends earlier or has a pass in one of these positions
is replaced by the next game of the same generator.
Series: AlphaBetaPlayer with HeuristicEvaluator (scale 100) and, with -WeightsPath, LearnedPlayer with the weights
of the file. For every series, depth and position: one warm-up call, then Repeats timed calls of ChooseMove;
the time of a position is the median of the repeats.
Cancellation: the largest allowed depth (8 for AlphaBetaPlayer, 6 for LearnedPlayer) on the positions before move 20,
the token is cancelled after 100 ms; the latency is the time from the cancellation to OperationCanceledException.

.EXAMPLE
powershell -NoProfile -ExecutionPolicy Bypass -File scripts\Measure-AlphaBeta.ps1 -OutputDirectory D:\Measurements -WeightsPath D:\Measurements\pilot-weights.txt
#>
param(
    [Parameter(Mandatory = $true)]
    [string]$OutputDirectory,
    [string]$WeightsPath,
    [int]$Seed = 7,
    [ValidateRange(1, 1000)]
    [int]$Repeats = 3
)
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$culture = [Globalization.CultureInfo]::InvariantCulture
$depths = @(2, 3, 4, 5, 6)
$moveNumbers = @(10, 20, 30, 40)
$gameCount = 5
$maxGames = 1000
$cancelMoveNumber = 20
# The deepest searches the players accept: AlphaBetaPlayer 1 to 8, LearnedPlayer 1 to 6.
$heuristicCancelDepth = 8
$learnedCancelDepth = 6
$cancelDelayMilliseconds = 100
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

function Get-Median([double[]]$values) {
    $sorted = @($values | Sort-Object)
    $middle = [int][Math]::Floor($sorted.Count / 2)
    if ($sorted.Count % 2 -eq 1) {
        return [double]$sorted[$middle]
    }
    return ([double]$sorted[$middle - 1] + [double]$sorted[$middle]) / 2.0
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

try {
    $repositoryRoot = Split-Path -Parent $PSScriptRoot
    $binary = Join-Path $repositoryRoot 'src\Reversi.AI\bin\Release'
    foreach ($name in @('Reversi.History.dll', 'Reversi.Algebra.dll', 'Reversi.Core.dll', 'Reversi.AI.dll')) {
        Import-ReleaseAssembly (Join-Path $binary $name)
    }
    if (-not [IO.Path]::IsPathRooted($OutputDirectory) -or -not (Test-Path -LiteralPath $OutputDirectory -PathType Container)) {
        throw "Output directory was not found: $OutputDirectory. Pass the full path of an existing folder."
    }
    if ($WeightsPath -and -not (Test-Path -LiteralPath $WeightsPath -PathType Leaf)) {
        throw "Weights file was not found: $WeightsPath."
    }

    $none = [Threading.CancellationToken]::None
    $black = [Reversi.Core.PlayerColor]::Black
    $parameters = '-Seed ' + $Seed.ToString($culture) + ' -Repeats ' + $Repeats.ToString($culture)
    if ($WeightsPath) {
        # Only the file name: the folder of the weights is not part of the report.
        $parameters += ' -WeightsPath ' + [IO.Path]::GetFileName($WeightsPath)
    }
    Write-Output ('Alpha-beta timing: ' + $parameters)

    # Reference positions.
    $random = New-Object Random $Seed
    $positions = New-Object Collections.Generic.List[object]
    $gamesPlayed = 0
    $gamesUsed = 0
    while ($gamesUsed -lt $gameCount) {
        $gamesPlayed++
        if ($gamesPlayed -gt $maxGames) {
            throw "No $gameCount suitable games were found in $maxGames games."
        }
        $players = @{
            Black = [Reversi.AI.RandomPlayer]::new([Reversi.Core.PlayerColor]::Black, $random)
            White = [Reversi.AI.RandomPlayer]::new([Reversi.Core.PlayerColor]::White, $random)
        }
        $game = [Reversi.Core.Game]::new()
        $found = @()
        foreach ($target in $moveNumbers) {
            while (-not $game.IsOver -and $game.MoveNumber -lt $target) {
                if ($game.MustPass) {
                    $game.Pass()
                }
                else {
                    $player = $players[$game.SideToMove.ToString()]
                    $game.MakeMove($player.ChooseMove($game.Board, $none))
                }
            }
            if ($game.IsOver -or $game.MustPass) {
                $found = $null
                break
            }
            $found += [pscustomobject]@{ MoveNumber = $target; Side = $game.SideToMove; Board = $game.Board }
        }
        if ($null -eq $found) {
            continue
        }
        $gamesUsed++
        foreach ($item in $found) {
            $positions.Add([pscustomobject]@{
                Number = $positions.Count + 1
                Game = $gamesPlayed
                MoveNumber = $item.MoveNumber
                Side = $item.Side
                Board = $item.Board
            })
        }
    }
    $replaced = $gamesPlayed - $gamesUsed
    Write-Output ('Reference positions: ' + $positions.Count + ' from ' + $gamesPlayed + ' games (' + $replaced + ' replaced).')

    $positionLines = @(
        ('Reference positions: seed ' + $Seed.ToString($culture) + ', games played ' + $gamesPlayed + ', replaced ' + $replaced +
            '. B - black, W - white, . - empty; row 1 at the top.'),
        '')
    foreach ($position in $positions) {
        $positionLines += 'Position ' + $position.Number + ' (game ' + $position.Game + ')'
        $positionLines += 'Move number: ' + $position.MoveNumber
        $positionLines += 'Side to move: ' + $position.Side
        $positionLines += @($position.Board.ToString() -split "`r?`n")
        $positionLines += ''
    }
    Write-TextFile (Join-Path $OutputDirectory 'alphabeta-positions.txt') $positionLines

    # Series.
    $heuristic = [Reversi.AI.HeuristicEvaluator]::new(100.0)
    $series = @([pscustomobject]@{
        Name = 'heuristic'
        Title = 'AlphaBetaPlayer, HeuristicEvaluator (scale 100)'
        Evaluator = $heuristic
        Learned = $false
        CancelDepth = $heuristicCancelDepth
    })
    if ($WeightsPath) {
        $config = $null
        $weights = [Reversi.AI.WeightsStorage]::Load($WeightsPath, [ref]$config)
        $series += [pscustomobject]@{
            Name = 'learned'
            Title = 'LearnedPlayer, weights ' + [IO.Path]::GetFileName($WeightsPath) + ' (' + $config + ')'
            Evaluator = [Reversi.AI.LinearEvaluator]::new($weights)
            Learned = $true
            CancelDepth = $learnedCancelDepth
        }
    }

    $timingRows = @('series,depth,position,move,median_ms')
    $cancelRows = @('series,position,latency_ms,status')
    $markdown = @(Get-ReportHeader 'Alpha-beta move time' $repositoryRoot $parameters)
    $markdown += @(
        '',
        '## Method',
        '',
        ('- Reference positions: ' + $positions.Count + ' positions before moves ' + ($moveNumbers -join ', ') + ' of ' + $gameCount +
            ' games of RandomPlayer against RandomPlayer, one generator new Random(' + $Seed.ToString($culture) + '); ' +
            $replaced + ' games replaced (alphabeta-positions.txt).'),
        ('- Each position and depth: one warm-up call of ChooseMove, then ' + $Repeats + ' timed calls; the time of the position ' +
            'is the median of the timed calls (alphabeta-timing.csv, move - the chosen move).'),
        '- Each depth: mean, median and maximum of the position times as written to alphabeta-timing.csv (0.1 ms), ms.',
        ('- Cancellation: the largest allowed depth of the series (AlphaBetaPlayer ' + $heuristicCancelDepth + ', LearnedPlayer ' +
            $learnedCancelDepth + ') on the positions before move ' + $cancelMoveNumber + ', CancelAfter(' +
            $cancelDelayMilliseconds + '); latency - from the cancellation callback to OperationCanceledException in the script ' +
            '(alphabeta-cancel.csv). A search that ends before the cancellation is marked completed.'))

    $watch = New-Object Diagnostics.Stopwatch
    foreach ($item in $series) {
        $markdown += @('', "## $($item.Title)", '', '| Depth | Mean, ms | Median, ms | Max, ms |', '| --- | --- | --- | --- |')
        foreach ($depth in $depths) {
            $times = New-Object Collections.Generic.List[double]
            foreach ($position in $positions) {
                if ($item.Learned) {
                    $player = [Reversi.AI.LearnedPlayer]::new($position.Side, $item.Evaluator, $depth)
                }
                else {
                    $player = [Reversi.AI.AlphaBetaPlayer]::new($position.Side, $item.Evaluator, $depth)
                }
                $null = $player.ChooseMove([Reversi.Core.Board]::new($position.Board), $none)
                $repeatTimes = New-Object Collections.Generic.List[double]
                $move = $null
                for ($repeat = 0; $repeat -lt $Repeats; $repeat++) {
                    $board = [Reversi.Core.Board]::new($position.Board)
                    $watch.Restart()
                    $move = $player.ChooseMove($board, $none)
                    $watch.Stop()
                    $repeatTimes.Add($watch.Elapsed.TotalMilliseconds)
                }
                # The summary is computed from the values as written to the CSV (0.1 ms).
                $median = [double]::Parse((Format-Number (Get-Median $repeatTimes.ToArray()) '0.0'), $culture)
                $times.Add($median)
                $timingRows += $item.Name + ',' + $depth + ',' + $position.Number + ',' + $move.ToString() + ',' + (Format-Number $median '0.0')
            }
            $values = $times.ToArray()
            $mean = ($values | Measure-Object -Average).Average
            $maximum = ($values | Measure-Object -Maximum).Maximum
            $median = Get-Median $values
            $markdown += '| ' + $depth + ' | ' + (Format-Number $mean '0.0') + ' | ' + (Format-Number $median '0.0') + ' | ' + (Format-Number $maximum '0.0') + ' |'
            Write-Output ($item.Name + ' depth ' + $depth + ': mean ' + (Format-Number $mean '0.0') + ' ms, median ' +
                (Format-Number $median '0.0') + ' ms, max ' + (Format-Number $maximum '0.0') + ' ms')
        }

        $latencies = New-Object Collections.Generic.List[double]
        $completed = 0
        foreach ($position in @($positions | Where-Object { $_.MoveNumber -eq $cancelMoveNumber })) {
            if ($item.Learned) {
                $player = [Reversi.AI.LearnedPlayer]::new($position.Side, $item.Evaluator, $item.CancelDepth)
            }
            else {
                $player = [Reversi.AI.AlphaBetaPlayer]::new($position.Side, $item.Evaluator, $item.CancelDepth)
            }
            $latency = New-Object Diagnostics.Stopwatch
            $source = New-Object Threading.CancellationTokenSource
            # The callback runs on the timer thread, so it is a plain .NET delegate: Stopwatch.Start of the latency watch.
            $registration = $source.Token.Register([Delegate]::CreateDelegate([Action], $latency, 'Start'))
            $status = 'completed'
            $value = ''
            try {
                $source.CancelAfter($cancelDelayMilliseconds)
                $null = $player.ChooseMove([Reversi.Core.Board]::new($position.Board), $source.Token)
            }
            catch {
                $latency.Stop()
                $inner = Get-InnerException $_.Exception
                if (-not ($inner -is [OperationCanceledException])) {
                    throw
                }
                $status = 'cancelled'
                $milliseconds = $latency.Elapsed.TotalMilliseconds
                $latencies.Add($milliseconds)
                $value = Format-Number $milliseconds '0.0'
            }
            finally {
                $registration.Dispose()
                $source.Dispose()
            }
            if ($status -eq 'completed') {
                $completed++
            }
            $cancelRows += $item.Name + ',' + $position.Number + ',' + $value + ',' + $status
        }
        if ($latencies.Count -gt 0) {
            $maximumLatency = Format-Number (($latencies.ToArray() | Measure-Object -Maximum).Maximum) '0.0'
        }
        else {
            $maximumLatency = 'n/a'
        }
        $markdown += @('', ('Cancellation latency: max ' + $maximumLatency + ' ms (depth ' + $item.CancelDepth + ', ' + $latencies.Count +
            ' cancelled, ' + $completed + ' completed before the cancellation).'))
        Write-Output ($item.Name + ' cancellation latency: max ' + $maximumLatency + ' ms, completed ' + $completed)
    }

    Write-TextFile (Join-Path $OutputDirectory 'alphabeta-timing.csv') $timingRows
    Write-TextFile (Join-Path $OutputDirectory 'alphabeta-cancel.csv') $cancelRows
    Write-TextFile (Join-Path $OutputDirectory 'alphabeta-timing.md') $markdown
    Write-Output ('Written: alphabeta-positions.txt, alphabeta-timing.csv, alphabeta-cancel.csv, alphabeta-timing.md in ' + $OutputDirectory)
    exit 0
}
catch {
    [Console]::Error.WriteLine((Get-InnerException $_.Exception).Message)
    exit 1
}
