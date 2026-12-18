namespace Reversi.Trainer
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabs = new System.Windows.Forms.TabControl();
            this.trainingPage = new System.Windows.Forms.TabPage();
            this.boardPage = new System.Windows.Forms.TabPage();
            this.matchPage = new System.Windows.Forms.TabPage();
            this.gamesLabel = new System.Windows.Forms.Label();
            this.gamesInput = new System.Windows.Forms.NumericUpDown();
            this.alphaStartLabel = new System.Windows.Forms.Label();
            this.alphaStartInput = new System.Windows.Forms.NumericUpDown();
            this.alphaEndLabel = new System.Windows.Forms.Label();
            this.alphaEndInput = new System.Windows.Forms.NumericUpDown();
            this.epsilonStartLabel = new System.Windows.Forms.Label();
            this.epsilonStartInput = new System.Windows.Forms.NumericUpDown();
            this.epsilonEndLabel = new System.Windows.Forms.Label();
            this.epsilonEndInput = new System.Windows.Forms.NumericUpDown();
            this.intervalLabel = new System.Windows.Forms.Label();
            this.intervalInput = new System.Windows.Forms.NumericUpDown();
            this.controlGamesLabel = new System.Windows.Forms.Label();
            this.controlGamesInput = new System.Windows.Forms.NumericUpDown();
            this.scaleLabel = new System.Windows.Forms.Label();
            this.scaleInput = new System.Windows.Forms.NumericUpDown();
            this.seedLabel = new System.Windows.Forms.Label();
            this.seedInput = new System.Windows.Forms.NumericUpDown();
            this.startButton = new System.Windows.Forms.Button();
            this.pauseButton = new System.Windows.Forms.Button();
            this.resumeButton = new System.Windows.Forms.Button();
            this.stopButton = new System.Windows.Forms.Button();
            this.saveButton = new System.Windows.Forms.Button();
            this.loadButton = new System.Windows.Forms.Button();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.progressLabel = new System.Windows.Forms.Label();
            this.chartPanel = new System.Windows.Forms.Panel();
            this.boardPanel = new System.Windows.Forms.Panel();
            this.toStartButton = new System.Windows.Forms.Button();
            this.backButton = new System.Windows.Forms.Button();
            this.forwardButton = new System.Windows.Forms.Button();
            this.toEndButton = new System.Windows.Forms.Button();
            this.trainingGameButton = new System.Windows.Forms.Button();
            this.matchGameButton = new System.Windows.Forms.Button();
            this.positionLabel = new System.Windows.Forms.Label();
            this.sideLabel = new System.Windows.Forms.Label();
            this.evaluationLabel = new System.Windows.Forms.Label();
            this.firstLabel = new System.Windows.Forms.Label();
            this.firstCombo = new System.Windows.Forms.ComboBox();
            this.secondLabel = new System.Windows.Forms.Label();
            this.secondCombo = new System.Windows.Forms.ComboBox();
            this.depthLabel = new System.Windows.Forms.Label();
            this.depthInput = new System.Windows.Forms.NumericUpDown();
            this.matchGamesLabel = new System.Windows.Forms.Label();
            this.matchGamesInput = new System.Windows.Forms.NumericUpDown();
            this.matchSeedLabel = new System.Windows.Forms.Label();
            this.matchSeedInput = new System.Windows.Forms.NumericUpDown();
            this.matchButton = new System.Windows.Forms.Button();
            this.matchStopButton = new System.Windows.Forms.Button();
            this.matchProgressBar = new System.Windows.Forms.ProgressBar();
            this.matchProgressLabel = new System.Windows.Forms.Label();
            this.resultLabel = new System.Windows.Forms.Label();
            this.saveDialog = new System.Windows.Forms.SaveFileDialog();
            this.openDialog = new System.Windows.Forms.OpenFileDialog();
            this.tabs.SuspendLayout();
            this.trainingPage.SuspendLayout();
            this.boardPage.SuspendLayout();
            this.matchPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gamesInput)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.alphaStartInput)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.alphaEndInput)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.epsilonStartInput)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.epsilonEndInput)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.intervalInput)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.controlGamesInput)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.scaleInput)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.seedInput)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.depthInput)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.matchGamesInput)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.matchSeedInput)).BeginInit();
            this.SuspendLayout();
            // 
            // tabs
            // 
            this.tabs.Controls.Add(this.trainingPage);
            this.tabs.Controls.Add(this.boardPage);
            this.tabs.Controls.Add(this.matchPage);
            this.tabs.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.tabs.Location = new System.Drawing.Point(12, 12);
            this.tabs.Name = "tabs";
            this.tabs.SelectedIndex = 0;
            this.tabs.Size = new System.Drawing.Size(876, 576);
            this.tabs.TabIndex = 0;
            // 
            // trainingPage
            // 
            this.trainingPage.Controls.Add(this.gamesLabel);
            this.trainingPage.Controls.Add(this.gamesInput);
            this.trainingPage.Controls.Add(this.alphaStartLabel);
            this.trainingPage.Controls.Add(this.alphaStartInput);
            this.trainingPage.Controls.Add(this.alphaEndLabel);
            this.trainingPage.Controls.Add(this.alphaEndInput);
            this.trainingPage.Controls.Add(this.epsilonStartLabel);
            this.trainingPage.Controls.Add(this.epsilonStartInput);
            this.trainingPage.Controls.Add(this.epsilonEndLabel);
            this.trainingPage.Controls.Add(this.epsilonEndInput);
            this.trainingPage.Controls.Add(this.intervalLabel);
            this.trainingPage.Controls.Add(this.intervalInput);
            this.trainingPage.Controls.Add(this.controlGamesLabel);
            this.trainingPage.Controls.Add(this.controlGamesInput);
            this.trainingPage.Controls.Add(this.scaleLabel);
            this.trainingPage.Controls.Add(this.scaleInput);
            this.trainingPage.Controls.Add(this.seedLabel);
            this.trainingPage.Controls.Add(this.seedInput);
            this.trainingPage.Controls.Add(this.startButton);
            this.trainingPage.Controls.Add(this.pauseButton);
            this.trainingPage.Controls.Add(this.resumeButton);
            this.trainingPage.Controls.Add(this.stopButton);
            this.trainingPage.Controls.Add(this.saveButton);
            this.trainingPage.Controls.Add(this.loadButton);
            this.trainingPage.Controls.Add(this.progressBar);
            this.trainingPage.Controls.Add(this.progressLabel);
            this.trainingPage.Controls.Add(this.chartPanel);
            this.trainingPage.Location = new System.Drawing.Point(4, 22);
            this.trainingPage.Name = "trainingPage";
            this.trainingPage.Padding = new System.Windows.Forms.Padding(3);
            this.trainingPage.Size = new System.Drawing.Size(868, 550);
            this.trainingPage.TabIndex = 0;
            this.trainingPage.Text = "Training";
            this.trainingPage.UseVisualStyleBackColor = true;
            // 
            // gamesLabel
            // 
            this.gamesLabel.AutoSize = true;
            this.gamesLabel.Location = new System.Drawing.Point(15, 18);
            this.gamesLabel.Name = "gamesLabel";
            this.gamesLabel.Size = new System.Drawing.Size(35, 13);
            this.gamesLabel.TabIndex = 0;
            this.gamesLabel.Text = "Games";
            // 
            // gamesInput
            // 
            this.gamesInput.Increment = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.gamesInput.Location = new System.Drawing.Point(130, 15);
            this.gamesInput.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.gamesInput.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.gamesInput.Name = "gamesInput";
            this.gamesInput.Size = new System.Drawing.Size(120, 20);
            this.gamesInput.TabIndex = 1;
            this.gamesInput.Value = new decimal(new int[] {
            50000,
            0,
            0,
            0});
            // 
            // alphaStartLabel
            // 
            this.alphaStartLabel.AutoSize = true;
            this.alphaStartLabel.Location = new System.Drawing.Point(15, 48);
            this.alphaStartLabel.Name = "alphaStartLabel";
            this.alphaStartLabel.Size = new System.Drawing.Size(77, 13);
            this.alphaStartLabel.TabIndex = 2;
            this.alphaStartLabel.Text = "Alpha start";
            // 
            // alphaStartInput
            // 
            this.alphaStartInput.DecimalPlaces = 4;
            this.alphaStartInput.Increment = new decimal(new int[] {
            1,
            0,
            0,
            196608});
            this.alphaStartInput.Location = new System.Drawing.Point(130, 45);
            this.alphaStartInput.Maximum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.alphaStartInput.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            262144});
            this.alphaStartInput.Name = "alphaStartInput";
            this.alphaStartInput.Size = new System.Drawing.Size(120, 20);
            this.alphaStartInput.TabIndex = 3;
            this.alphaStartInput.Value = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            // 
            // alphaEndLabel
            // 
            this.alphaEndLabel.AutoSize = true;
            this.alphaEndLabel.Location = new System.Drawing.Point(15, 78);
            this.alphaEndLabel.Name = "alphaEndLabel";
            this.alphaEndLabel.Size = new System.Drawing.Size(63, 13);
            this.alphaEndLabel.TabIndex = 4;
            this.alphaEndLabel.Text = "Alpha end";
            // 
            // alphaEndInput
            // 
            this.alphaEndInput.DecimalPlaces = 4;
            this.alphaEndInput.Increment = new decimal(new int[] {
            1,
            0,
            0,
            196608});
            this.alphaEndInput.Location = new System.Drawing.Point(130, 75);
            this.alphaEndInput.Maximum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.alphaEndInput.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            262144});
            this.alphaEndInput.Name = "alphaEndInput";
            this.alphaEndInput.Size = new System.Drawing.Size(120, 20);
            this.alphaEndInput.TabIndex = 5;
            this.alphaEndInput.Value = new decimal(new int[] {
            1,
            0,
            0,
            196608});
            // 
            // epsilonStartLabel
            // 
            this.epsilonStartLabel.AutoSize = true;
            this.epsilonStartLabel.Location = new System.Drawing.Point(15, 108);
            this.epsilonStartLabel.Name = "epsilonStartLabel";
            this.epsilonStartLabel.Size = new System.Drawing.Size(91, 13);
            this.epsilonStartLabel.TabIndex = 6;
            this.epsilonStartLabel.Text = "Epsilon start";
            // 
            // epsilonStartInput
            // 
            this.epsilonStartInput.DecimalPlaces = 3;
            this.epsilonStartInput.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.epsilonStartInput.Location = new System.Drawing.Point(130, 105);
            this.epsilonStartInput.Maximum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.epsilonStartInput.Name = "epsilonStartInput";
            this.epsilonStartInput.Size = new System.Drawing.Size(120, 20);
            this.epsilonStartInput.TabIndex = 7;
            this.epsilonStartInput.Value = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            // 
            // epsilonEndLabel
            // 
            this.epsilonEndLabel.AutoSize = true;
            this.epsilonEndLabel.Location = new System.Drawing.Point(15, 138);
            this.epsilonEndLabel.Name = "epsilonEndLabel";
            this.epsilonEndLabel.Size = new System.Drawing.Size(77, 13);
            this.epsilonEndLabel.TabIndex = 8;
            this.epsilonEndLabel.Text = "Epsilon end";
            // 
            // epsilonEndInput
            // 
            this.epsilonEndInput.DecimalPlaces = 3;
            this.epsilonEndInput.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.epsilonEndInput.Location = new System.Drawing.Point(130, 135);
            this.epsilonEndInput.Maximum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.epsilonEndInput.Name = "epsilonEndInput";
            this.epsilonEndInput.Size = new System.Drawing.Size(120, 20);
            this.epsilonEndInput.TabIndex = 9;
            this.epsilonEndInput.Value = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            // 
            // intervalLabel
            // 
            this.intervalLabel.AutoSize = true;
            this.intervalLabel.Location = new System.Drawing.Point(15, 168);
            this.intervalLabel.Name = "intervalLabel";
            this.intervalLabel.Size = new System.Drawing.Size(112, 13);
            this.intervalLabel.TabIndex = 10;
            this.intervalLabel.Text = "Control interval";
            // 
            // intervalInput
            // 
            this.intervalInput.Increment = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.intervalInput.Location = new System.Drawing.Point(130, 165);
            this.intervalInput.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.intervalInput.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.intervalInput.Name = "intervalInput";
            this.intervalInput.Size = new System.Drawing.Size(120, 20);
            this.intervalInput.TabIndex = 11;
            this.intervalInput.Value = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            // 
            // controlGamesLabel
            // 
            this.controlGamesLabel.AutoSize = true;
            this.controlGamesLabel.Location = new System.Drawing.Point(15, 198);
            this.controlGamesLabel.Name = "controlGamesLabel";
            this.controlGamesLabel.Size = new System.Drawing.Size(91, 13);
            this.controlGamesLabel.TabIndex = 12;
            this.controlGamesLabel.Text = "Control games";
            // 
            // controlGamesInput
            // 
            this.controlGamesInput.Increment = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.controlGamesInput.Location = new System.Drawing.Point(130, 195);
            this.controlGamesInput.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.controlGamesInput.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.controlGamesInput.Name = "controlGamesInput";
            this.controlGamesInput.Size = new System.Drawing.Size(120, 20);
            this.controlGamesInput.TabIndex = 13;
            this.controlGamesInput.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // scaleLabel
            // 
            this.scaleLabel.AutoSize = true;
            this.scaleLabel.Location = new System.Drawing.Point(15, 228);
            this.scaleLabel.Name = "scaleLabel";
            this.scaleLabel.Size = new System.Drawing.Size(105, 13);
            this.scaleLabel.TabIndex = 14;
            this.scaleLabel.Text = "Heuristic scale";
            // 
            // scaleInput
            // 
            this.scaleInput.DecimalPlaces = 1;
            this.scaleInput.Location = new System.Drawing.Point(130, 225);
            this.scaleInput.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.scaleInput.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.scaleInput.Name = "scaleInput";
            this.scaleInput.Size = new System.Drawing.Size(120, 20);
            this.scaleInput.TabIndex = 15;
            this.scaleInput.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // seedLabel
            // 
            this.seedLabel.AutoSize = true;
            this.seedLabel.Location = new System.Drawing.Point(15, 258);
            this.seedLabel.Name = "seedLabel";
            this.seedLabel.Size = new System.Drawing.Size(28, 13);
            this.seedLabel.TabIndex = 16;
            this.seedLabel.Text = "Seed";
            // 
            // seedInput
            // 
            this.seedInput.Location = new System.Drawing.Point(130, 255);
            this.seedInput.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.seedInput.Name = "seedInput";
            this.seedInput.Size = new System.Drawing.Size(120, 20);
            this.seedInput.TabIndex = 17;
            this.seedInput.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // startButton
            // 
            this.startButton.Location = new System.Drawing.Point(15, 295);
            this.startButton.Name = "startButton";
            this.startButton.Size = new System.Drawing.Size(90, 28);
            this.startButton.TabIndex = 18;
            this.startButton.Text = "Start";
            this.startButton.UseVisualStyleBackColor = true;
            this.startButton.Click += new System.EventHandler(this.startButton_Click);
            // 
            // pauseButton
            // 
            this.pauseButton.Location = new System.Drawing.Point(110, 295);
            this.pauseButton.Name = "pauseButton";
            this.pauseButton.Size = new System.Drawing.Size(90, 28);
            this.pauseButton.TabIndex = 19;
            this.pauseButton.Text = "Pause";
            this.pauseButton.UseVisualStyleBackColor = true;
            this.pauseButton.Click += new System.EventHandler(this.pauseButton_Click);
            // 
            // resumeButton
            // 
            this.resumeButton.Location = new System.Drawing.Point(205, 295);
            this.resumeButton.Name = "resumeButton";
            this.resumeButton.Size = new System.Drawing.Size(90, 28);
            this.resumeButton.TabIndex = 20;
            this.resumeButton.Text = "Resume";
            this.resumeButton.UseVisualStyleBackColor = true;
            this.resumeButton.Click += new System.EventHandler(this.resumeButton_Click);
            // 
            // stopButton
            // 
            this.stopButton.Location = new System.Drawing.Point(15, 330);
            this.stopButton.Name = "stopButton";
            this.stopButton.Size = new System.Drawing.Size(90, 28);
            this.stopButton.TabIndex = 21;
            this.stopButton.Text = "Stop";
            this.stopButton.UseVisualStyleBackColor = true;
            this.stopButton.Click += new System.EventHandler(this.stopButton_Click);
            // 
            // saveButton
            // 
            this.saveButton.Location = new System.Drawing.Point(110, 330);
            this.saveButton.Name = "saveButton";
            this.saveButton.Size = new System.Drawing.Size(90, 28);
            this.saveButton.TabIndex = 22;
            this.saveButton.Text = "Save weights...";
            this.saveButton.UseVisualStyleBackColor = true;
            this.saveButton.Click += new System.EventHandler(this.saveButton_Click);
            // 
            // loadButton
            // 
            this.loadButton.Location = new System.Drawing.Point(205, 330);
            this.loadButton.Name = "loadButton";
            this.loadButton.Size = new System.Drawing.Size(90, 28);
            this.loadButton.TabIndex = 23;
            this.loadButton.Text = "Load weights...";
            this.loadButton.UseVisualStyleBackColor = true;
            this.loadButton.Click += new System.EventHandler(this.loadButton_Click);
            // 
            // progressBar
            // 
            this.progressBar.Location = new System.Drawing.Point(15, 375);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(280, 23);
            this.progressBar.TabIndex = 24;
            // 
            // progressLabel
            // 
            this.progressLabel.AutoSize = true;
            this.progressLabel.Location = new System.Drawing.Point(15, 405);
            this.progressLabel.Name = "progressLabel";
            this.progressLabel.Size = new System.Drawing.Size(84, 13);
            this.progressLabel.TabIndex = 25;
            this.progressLabel.Text = "Games: 0 / 0";
            // 
            // chartPanel
            // 
            this.chartPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.chartPanel.BackColor = System.Drawing.Color.White;
            this.chartPanel.Location = new System.Drawing.Point(320, 15);
            this.chartPanel.Name = "chartPanel";
            this.chartPanel.Size = new System.Drawing.Size(530, 515);
            this.chartPanel.TabIndex = 26;
            this.chartPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.chartPanel_Paint);
            // 
            // boardPage
            // 
            this.boardPage.Controls.Add(this.boardPanel);
            this.boardPage.Controls.Add(this.toStartButton);
            this.boardPage.Controls.Add(this.backButton);
            this.boardPage.Controls.Add(this.forwardButton);
            this.boardPage.Controls.Add(this.toEndButton);
            this.boardPage.Controls.Add(this.positionLabel);
            this.boardPage.Controls.Add(this.sideLabel);
            this.boardPage.Controls.Add(this.evaluationLabel);
            this.boardPage.Controls.Add(this.trainingGameButton);
            this.boardPage.Controls.Add(this.matchGameButton);
            this.boardPage.Location = new System.Drawing.Point(4, 22);
            this.boardPage.Name = "boardPage";
            this.boardPage.Padding = new System.Windows.Forms.Padding(3);
            this.boardPage.Size = new System.Drawing.Size(868, 550);
            this.boardPage.TabIndex = 1;
            this.boardPage.Text = "Board";
            this.boardPage.UseVisualStyleBackColor = true;
            // 
            // boardPanel
            // 
            this.boardPanel.Location = new System.Drawing.Point(15, 15);
            this.boardPanel.Name = "boardPanel";
            this.boardPanel.Size = new System.Drawing.Size(480, 480);
            this.boardPanel.TabIndex = 0;
            this.boardPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.boardPanel_Paint);
            // 
            // toStartButton
            // 
            this.toStartButton.Location = new System.Drawing.Point(15, 505);
            this.toStartButton.Name = "toStartButton";
            this.toStartButton.Size = new System.Drawing.Size(55, 28);
            this.toStartButton.TabIndex = 1;
            this.toStartButton.Text = "|<";
            this.toStartButton.UseVisualStyleBackColor = true;
            this.toStartButton.Click += new System.EventHandler(this.toStartButton_Click);
            // 
            // backButton
            // 
            this.backButton.Location = new System.Drawing.Point(75, 505);
            this.backButton.Name = "backButton";
            this.backButton.Size = new System.Drawing.Size(55, 28);
            this.backButton.TabIndex = 2;
            this.backButton.Text = "<";
            this.backButton.UseVisualStyleBackColor = true;
            this.backButton.Click += new System.EventHandler(this.backButton_Click);
            // 
            // forwardButton
            // 
            this.forwardButton.Location = new System.Drawing.Point(135, 505);
            this.forwardButton.Name = "forwardButton";
            this.forwardButton.Size = new System.Drawing.Size(55, 28);
            this.forwardButton.TabIndex = 3;
            this.forwardButton.Text = ">";
            this.forwardButton.UseVisualStyleBackColor = true;
            this.forwardButton.Click += new System.EventHandler(this.forwardButton_Click);
            // 
            // toEndButton
            // 
            this.toEndButton.Location = new System.Drawing.Point(195, 505);
            this.toEndButton.Name = "toEndButton";
            this.toEndButton.Size = new System.Drawing.Size(55, 28);
            this.toEndButton.TabIndex = 4;
            this.toEndButton.Text = ">|";
            this.toEndButton.UseVisualStyleBackColor = true;
            this.toEndButton.Click += new System.EventHandler(this.toEndButton_Click);
            // 
            // positionLabel
            // 
            this.positionLabel.AutoSize = true;
            this.positionLabel.Location = new System.Drawing.Point(520, 18);
            this.positionLabel.Name = "positionLabel";
            this.positionLabel.Size = new System.Drawing.Size(98, 13);
            this.positionLabel.TabIndex = 5;
            this.positionLabel.Text = "Position 1 / 1";
            // 
            // sideLabel
            // 
            this.sideLabel.AutoSize = true;
            this.sideLabel.Location = new System.Drawing.Point(520, 45);
            this.sideLabel.Name = "sideLabel";
            this.sideLabel.Size = new System.Drawing.Size(91, 13);
            this.sideLabel.TabIndex = 6;
            this.sideLabel.Text = "Black to move";
            // 
            // evaluationLabel
            // 
            this.evaluationLabel.AutoSize = true;
            this.evaluationLabel.Location = new System.Drawing.Point(520, 72);
            this.evaluationLabel.Name = "evaluationLabel";
            this.evaluationLabel.Size = new System.Drawing.Size(105, 13);
            this.evaluationLabel.TabIndex = 7;
            this.evaluationLabel.Text = "Evaluation: n/a";
            // 
            // trainingGameButton
            // 
            this.trainingGameButton.Location = new System.Drawing.Point(520, 110);
            this.trainingGameButton.Name = "trainingGameButton";
            this.trainingGameButton.Size = new System.Drawing.Size(160, 28);
            this.trainingGameButton.TabIndex = 8;
            this.trainingGameButton.Text = "Last training game";
            this.trainingGameButton.UseVisualStyleBackColor = true;
            this.trainingGameButton.Click += new System.EventHandler(this.trainingGameButton_Click);
            // 
            // matchGameButton
            // 
            this.matchGameButton.Location = new System.Drawing.Point(520, 145);
            this.matchGameButton.Name = "matchGameButton";
            this.matchGameButton.Size = new System.Drawing.Size(160, 28);
            this.matchGameButton.TabIndex = 9;
            this.matchGameButton.Text = "Last match game";
            this.matchGameButton.UseVisualStyleBackColor = true;
            this.matchGameButton.Click += new System.EventHandler(this.matchGameButton_Click);
            // 
            // matchPage
            // 
            this.matchPage.Controls.Add(this.firstLabel);
            this.matchPage.Controls.Add(this.firstCombo);
            this.matchPage.Controls.Add(this.secondLabel);
            this.matchPage.Controls.Add(this.secondCombo);
            this.matchPage.Controls.Add(this.depthLabel);
            this.matchPage.Controls.Add(this.depthInput);
            this.matchPage.Controls.Add(this.matchGamesLabel);
            this.matchPage.Controls.Add(this.matchGamesInput);
            this.matchPage.Controls.Add(this.matchSeedLabel);
            this.matchPage.Controls.Add(this.matchSeedInput);
            this.matchPage.Controls.Add(this.matchButton);
            this.matchPage.Controls.Add(this.matchStopButton);
            this.matchPage.Controls.Add(this.matchProgressBar);
            this.matchPage.Controls.Add(this.matchProgressLabel);
            this.matchPage.Controls.Add(this.resultLabel);
            this.matchPage.Location = new System.Drawing.Point(4, 22);
            this.matchPage.Name = "matchPage";
            this.matchPage.Padding = new System.Windows.Forms.Padding(3);
            this.matchPage.Size = new System.Drawing.Size(868, 550);
            this.matchPage.TabIndex = 2;
            this.matchPage.Text = "Match";
            this.matchPage.UseVisualStyleBackColor = true;
            // 
            // firstLabel
            // 
            this.firstLabel.AutoSize = true;
            this.firstLabel.Location = new System.Drawing.Point(15, 18);
            this.firstLabel.Name = "firstLabel";
            this.firstLabel.Size = new System.Drawing.Size(84, 13);
            this.firstLabel.TabIndex = 0;
            this.firstLabel.Text = "First player";
            // 
            // firstCombo
            // 
            this.firstCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.firstCombo.FormattingEnabled = true;
            this.firstCombo.Location = new System.Drawing.Point(130, 15);
            this.firstCombo.Name = "firstCombo";
            this.firstCombo.Size = new System.Drawing.Size(150, 21);
            this.firstCombo.TabIndex = 1;
            // 
            // secondLabel
            // 
            this.secondLabel.AutoSize = true;
            this.secondLabel.Location = new System.Drawing.Point(15, 48);
            this.secondLabel.Name = "secondLabel";
            this.secondLabel.Size = new System.Drawing.Size(91, 13);
            this.secondLabel.TabIndex = 2;
            this.secondLabel.Text = "Second player";
            // 
            // secondCombo
            // 
            this.secondCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.secondCombo.FormattingEnabled = true;
            this.secondCombo.Location = new System.Drawing.Point(130, 45);
            this.secondCombo.Name = "secondCombo";
            this.secondCombo.Size = new System.Drawing.Size(150, 21);
            this.secondCombo.TabIndex = 3;
            // 
            // depthLabel
            // 
            this.depthLabel.AutoSize = true;
            this.depthLabel.Location = new System.Drawing.Point(15, 78);
            this.depthLabel.Name = "depthLabel";
            this.depthLabel.Size = new System.Drawing.Size(35, 13);
            this.depthLabel.TabIndex = 4;
            this.depthLabel.Text = "Depth";
            // 
            // depthInput
            // 
            this.depthInput.Location = new System.Drawing.Point(130, 75);
            this.depthInput.Maximum = new decimal(new int[] {
            6,
            0,
            0,
            0});
            this.depthInput.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.depthInput.Name = "depthInput";
            this.depthInput.Size = new System.Drawing.Size(120, 20);
            this.depthInput.TabIndex = 5;
            this.depthInput.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // matchGamesLabel
            // 
            this.matchGamesLabel.AutoSize = true;
            this.matchGamesLabel.Location = new System.Drawing.Point(15, 108);
            this.matchGamesLabel.Name = "matchGamesLabel";
            this.matchGamesLabel.Size = new System.Drawing.Size(35, 13);
            this.matchGamesLabel.TabIndex = 6;
            this.matchGamesLabel.Text = "Games";
            // 
            // matchGamesInput
            // 
            this.matchGamesInput.Increment = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.matchGamesInput.Location = new System.Drawing.Point(130, 105);
            this.matchGamesInput.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.matchGamesInput.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.matchGamesInput.Name = "matchGamesInput";
            this.matchGamesInput.Size = new System.Drawing.Size(120, 20);
            this.matchGamesInput.TabIndex = 7;
            this.matchGamesInput.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // matchSeedLabel
            // 
            this.matchSeedLabel.AutoSize = true;
            this.matchSeedLabel.Location = new System.Drawing.Point(15, 138);
            this.matchSeedLabel.Name = "matchSeedLabel";
            this.matchSeedLabel.Size = new System.Drawing.Size(28, 13);
            this.matchSeedLabel.TabIndex = 8;
            this.matchSeedLabel.Text = "Seed";
            // 
            // matchSeedInput
            // 
            this.matchSeedInput.Location = new System.Drawing.Point(130, 135);
            this.matchSeedInput.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.matchSeedInput.Name = "matchSeedInput";
            this.matchSeedInput.Size = new System.Drawing.Size(120, 20);
            this.matchSeedInput.TabIndex = 9;
            this.matchSeedInput.Value = new decimal(new int[] {
            101,
            0,
            0,
            0});
            // 
            // matchButton
            // 
            this.matchButton.Location = new System.Drawing.Point(15, 175);
            this.matchButton.Name = "matchButton";
            this.matchButton.Size = new System.Drawing.Size(110, 28);
            this.matchButton.TabIndex = 10;
            this.matchButton.Text = "Start match";
            this.matchButton.UseVisualStyleBackColor = true;
            this.matchButton.Click += new System.EventHandler(this.matchButton_Click);
            // 
            // matchStopButton
            // 
            this.matchStopButton.Location = new System.Drawing.Point(135, 175);
            this.matchStopButton.Name = "matchStopButton";
            this.matchStopButton.Size = new System.Drawing.Size(110, 28);
            this.matchStopButton.TabIndex = 11;
            this.matchStopButton.Text = "Stop match";
            this.matchStopButton.UseVisualStyleBackColor = true;
            this.matchStopButton.Click += new System.EventHandler(this.matchStopButton_Click);
            // 
            // matchProgressBar
            // 
            this.matchProgressBar.Location = new System.Drawing.Point(15, 220);
            this.matchProgressBar.Name = "matchProgressBar";
            this.matchProgressBar.Size = new System.Drawing.Size(400, 23);
            this.matchProgressBar.TabIndex = 12;
            // 
            // matchProgressLabel
            // 
            this.matchProgressLabel.AutoSize = true;
            this.matchProgressLabel.Location = new System.Drawing.Point(15, 250);
            this.matchProgressLabel.Name = "matchProgressLabel";
            this.matchProgressLabel.Size = new System.Drawing.Size(84, 13);
            this.matchProgressLabel.TabIndex = 13;
            this.matchProgressLabel.Text = "Games: 0 / 0";
            // 
            // resultLabel
            // 
            this.resultLabel.AutoSize = true;
            this.resultLabel.Location = new System.Drawing.Point(15, 275);
            this.resultLabel.Name = "resultLabel";
            this.resultLabel.Size = new System.Drawing.Size(63, 13);
            this.resultLabel.TabIndex = 14;
            this.resultLabel.Text = "No result";
            // 
            // saveDialog
            // 
            this.saveDialog.DefaultExt = "txt";
            this.saveDialog.Filter = "Weights (*.txt)|*.txt|All files (*.*)|*.*";
            // 
            // openDialog
            // 
            this.openDialog.DefaultExt = "txt";
            this.openDialog.Filter = "Weights (*.txt)|*.txt|All files (*.*)|*.*";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.tabs);
            this.MinimumSize = new System.Drawing.Size(916, 639);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Reversi Trainer";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.tabs.ResumeLayout(false);
            this.trainingPage.ResumeLayout(false);
            this.trainingPage.PerformLayout();
            this.boardPage.ResumeLayout(false);
            this.boardPage.PerformLayout();
            this.matchPage.ResumeLayout(false);
            this.matchPage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gamesInput)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.alphaStartInput)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.alphaEndInput)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.epsilonStartInput)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.epsilonEndInput)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.intervalInput)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.controlGamesInput)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.scaleInput)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.seedInput)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.depthInput)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.matchGamesInput)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.matchSeedInput)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabs;
        private System.Windows.Forms.TabPage trainingPage;
        private System.Windows.Forms.TabPage boardPage;
        private System.Windows.Forms.TabPage matchPage;
        private System.Windows.Forms.Label gamesLabel;
        private System.Windows.Forms.NumericUpDown gamesInput;
        private System.Windows.Forms.Label alphaStartLabel;
        private System.Windows.Forms.NumericUpDown alphaStartInput;
        private System.Windows.Forms.Label alphaEndLabel;
        private System.Windows.Forms.NumericUpDown alphaEndInput;
        private System.Windows.Forms.Label epsilonStartLabel;
        private System.Windows.Forms.NumericUpDown epsilonStartInput;
        private System.Windows.Forms.Label epsilonEndLabel;
        private System.Windows.Forms.NumericUpDown epsilonEndInput;
        private System.Windows.Forms.Label intervalLabel;
        private System.Windows.Forms.NumericUpDown intervalInput;
        private System.Windows.Forms.Label controlGamesLabel;
        private System.Windows.Forms.NumericUpDown controlGamesInput;
        private System.Windows.Forms.Label scaleLabel;
        private System.Windows.Forms.NumericUpDown scaleInput;
        private System.Windows.Forms.Label seedLabel;
        private System.Windows.Forms.NumericUpDown seedInput;
        private System.Windows.Forms.Button startButton;
        private System.Windows.Forms.Button pauseButton;
        private System.Windows.Forms.Button resumeButton;
        private System.Windows.Forms.Button stopButton;
        private System.Windows.Forms.Button saveButton;
        private System.Windows.Forms.Button loadButton;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Label progressLabel;
        private System.Windows.Forms.Panel chartPanel;
        private System.Windows.Forms.Panel boardPanel;
        private System.Windows.Forms.Button toStartButton;
        private System.Windows.Forms.Button backButton;
        private System.Windows.Forms.Button forwardButton;
        private System.Windows.Forms.Button toEndButton;
        private System.Windows.Forms.Button trainingGameButton;
        private System.Windows.Forms.Button matchGameButton;
        private System.Windows.Forms.Label positionLabel;
        private System.Windows.Forms.Label sideLabel;
        private System.Windows.Forms.Label evaluationLabel;
        private System.Windows.Forms.Label firstLabel;
        private System.Windows.Forms.ComboBox firstCombo;
        private System.Windows.Forms.Label secondLabel;
        private System.Windows.Forms.ComboBox secondCombo;
        private System.Windows.Forms.Label depthLabel;
        private System.Windows.Forms.NumericUpDown depthInput;
        private System.Windows.Forms.Label matchGamesLabel;
        private System.Windows.Forms.NumericUpDown matchGamesInput;
        private System.Windows.Forms.Label matchSeedLabel;
        private System.Windows.Forms.NumericUpDown matchSeedInput;
        private System.Windows.Forms.Button matchButton;
        private System.Windows.Forms.Button matchStopButton;
        private System.Windows.Forms.ProgressBar matchProgressBar;
        private System.Windows.Forms.Label matchProgressLabel;
        private System.Windows.Forms.Label resultLabel;
        private System.Windows.Forms.SaveFileDialog saveDialog;
        private System.Windows.Forms.OpenFileDialog openDialog;
    }
}
