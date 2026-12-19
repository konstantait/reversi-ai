namespace Reversi.GameApp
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
            this.components = new System.ComponentModel.Container();
            this.boardBox = new System.Windows.Forms.PictureBox();
            this.statusLabel = new System.Windows.Forms.Label();
            this.scoreGroup = new System.Windows.Forms.GroupBox();
            this.blackLabel = new System.Windows.Forms.Label();
            this.whiteLabel = new System.Windows.Forms.Label();
            this.moveLabel = new System.Windows.Forms.Label();
            this.gameGroup = new System.Windows.Forms.GroupBox();
            this.undoButton = new System.Windows.Forms.Button();
            this.redoButton = new System.Windows.Forms.Button();
            this.hintButton = new System.Windows.Forms.Button();
            this.analyzeButton = new System.Windows.Forms.Button();
            this.saveButton = new System.Windows.Forms.Button();
            this.settingsGroup = new System.Windows.Forms.GroupBox();
            this.colorLabel = new System.Windows.Forms.Label();
            this.colorCombo = new System.Windows.Forms.ComboBox();
            this.levelLabel = new System.Windows.Forms.Label();
            this.levelCombo = new System.Windows.Forms.ComboBox();
            this.modelLabel = new System.Windows.Forms.Label();
            this.modelButton = new System.Windows.Forms.Button();
            this.newGameButton = new System.Windows.Forms.Button();
            this.loadButton = new System.Windows.Forms.Button();
            this.saveDialog = new System.Windows.Forms.SaveFileDialog();
            this.openDialog = new System.Windows.Forms.OpenFileDialog();
            this.modelDialog = new System.Windows.Forms.OpenFileDialog();
            this.animationTimer = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.boardBox)).BeginInit();
            this.scoreGroup.SuspendLayout();
            this.gameGroup.SuspendLayout();
            this.settingsGroup.SuspendLayout();
            this.SuspendLayout();
            //
            // boardBox
            //
            this.boardBox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.boardBox.Location = new System.Drawing.Point(12, 12);
            this.boardBox.Name = "boardBox";
            this.boardBox.Size = new System.Drawing.Size(600, 600);
            this.boardBox.TabIndex = 0;
            this.boardBox.TabStop = false;
            this.boardBox.Paint += new System.Windows.Forms.PaintEventHandler(this.boardBox_Paint);
            this.boardBox.MouseClick += new System.Windows.Forms.MouseEventHandler(this.boardBox_MouseClick);
            this.boardBox.Resize += new System.EventHandler(this.boardBox_Resize);
            //
            // statusLabel
            //
            this.statusLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.statusLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.statusLabel.Location = new System.Drawing.Point(12, 618);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(600, 32);
            this.statusLabel.TabIndex = 1;
            this.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // scoreGroup
            //
            this.scoreGroup.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.scoreGroup.Controls.Add(this.blackLabel);
            this.scoreGroup.Controls.Add(this.whiteLabel);
            this.scoreGroup.Controls.Add(this.moveLabel);
            this.scoreGroup.Location = new System.Drawing.Point(624, 12);
            this.scoreGroup.Name = "scoreGroup";
            this.scoreGroup.Size = new System.Drawing.Size(200, 94);
            this.scoreGroup.TabIndex = 2;
            this.scoreGroup.TabStop = false;
            this.scoreGroup.Text = "Score";
            //
            // blackLabel
            //
            this.blackLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.blackLabel.Location = new System.Drawing.Point(12, 20);
            this.blackLabel.Name = "blackLabel";
            this.blackLabel.Size = new System.Drawing.Size(176, 20);
            this.blackLabel.TabIndex = 0;
            //
            // whiteLabel
            //
            this.whiteLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.whiteLabel.Location = new System.Drawing.Point(12, 42);
            this.whiteLabel.Name = "whiteLabel";
            this.whiteLabel.Size = new System.Drawing.Size(176, 20);
            this.whiteLabel.TabIndex = 1;
            //
            // moveLabel
            //
            this.moveLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.moveLabel.Location = new System.Drawing.Point(12, 64);
            this.moveLabel.Name = "moveLabel";
            this.moveLabel.Size = new System.Drawing.Size(176, 20);
            this.moveLabel.TabIndex = 2;
            //
            // gameGroup
            //
            this.gameGroup.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.gameGroup.Controls.Add(this.undoButton);
            this.gameGroup.Controls.Add(this.redoButton);
            this.gameGroup.Controls.Add(this.hintButton);
            this.gameGroup.Controls.Add(this.analyzeButton);
            this.gameGroup.Controls.Add(this.saveButton);
            this.gameGroup.Location = new System.Drawing.Point(624, 116);
            this.gameGroup.Name = "gameGroup";
            this.gameGroup.Size = new System.Drawing.Size(200, 124);
            this.gameGroup.TabIndex = 3;
            this.gameGroup.TabStop = false;
            this.gameGroup.Text = "Game";
            //
            // undoButton
            //
            this.undoButton.Location = new System.Drawing.Point(12, 22);
            this.undoButton.Name = "undoButton";
            this.undoButton.Size = new System.Drawing.Size(84, 26);
            this.undoButton.TabIndex = 0;
            this.undoButton.Text = "Undo";
            this.undoButton.UseVisualStyleBackColor = true;
            this.undoButton.Click += new System.EventHandler(this.undoButton_Click);
            //
            // redoButton
            //
            this.redoButton.Location = new System.Drawing.Point(104, 22);
            this.redoButton.Name = "redoButton";
            this.redoButton.Size = new System.Drawing.Size(84, 26);
            this.redoButton.TabIndex = 1;
            this.redoButton.Text = "Redo";
            this.redoButton.UseVisualStyleBackColor = true;
            this.redoButton.Click += new System.EventHandler(this.redoButton_Click);
            //
            // hintButton
            //
            this.hintButton.Location = new System.Drawing.Point(12, 54);
            this.hintButton.Name = "hintButton";
            this.hintButton.Size = new System.Drawing.Size(84, 26);
            this.hintButton.TabIndex = 2;
            this.hintButton.Text = "Hint";
            this.hintButton.UseVisualStyleBackColor = true;
            this.hintButton.Click += new System.EventHandler(this.hintButton_Click);
            //
            // analyzeButton
            //
            this.analyzeButton.Location = new System.Drawing.Point(104, 54);
            this.analyzeButton.Name = "analyzeButton";
            this.analyzeButton.Size = new System.Drawing.Size(84, 26);
            this.analyzeButton.TabIndex = 3;
            this.analyzeButton.Text = "Analyze";
            this.analyzeButton.UseVisualStyleBackColor = true;
            this.analyzeButton.Click += new System.EventHandler(this.analyzeButton_Click);
            //
            // saveButton
            //
            this.saveButton.Location = new System.Drawing.Point(12, 86);
            this.saveButton.Name = "saveButton";
            this.saveButton.Size = new System.Drawing.Size(176, 26);
            this.saveButton.TabIndex = 4;
            this.saveButton.Text = "Save game...";
            this.saveButton.UseVisualStyleBackColor = true;
            this.saveButton.Click += new System.EventHandler(this.saveButton_Click);
            //
            // settingsGroup
            //
            this.settingsGroup.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.settingsGroup.Controls.Add(this.colorLabel);
            this.settingsGroup.Controls.Add(this.colorCombo);
            this.settingsGroup.Controls.Add(this.levelLabel);
            this.settingsGroup.Controls.Add(this.levelCombo);
            this.settingsGroup.Controls.Add(this.modelLabel);
            this.settingsGroup.Controls.Add(this.modelButton);
            this.settingsGroup.Controls.Add(this.newGameButton);
            this.settingsGroup.Controls.Add(this.loadButton);
            this.settingsGroup.Location = new System.Drawing.Point(624, 250);
            this.settingsGroup.Name = "settingsGroup";
            this.settingsGroup.Size = new System.Drawing.Size(200, 252);
            this.settingsGroup.TabIndex = 4;
            this.settingsGroup.TabStop = false;
            this.settingsGroup.Text = "Next game";
            //
            // colorLabel
            //
            this.colorLabel.Location = new System.Drawing.Point(12, 22);
            this.colorLabel.Name = "colorLabel";
            this.colorLabel.Size = new System.Drawing.Size(176, 15);
            this.colorLabel.TabIndex = 0;
            this.colorLabel.Text = "Your color:";
            //
            // colorCombo
            //
            this.colorCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.colorCombo.FormattingEnabled = true;
            this.colorCombo.Location = new System.Drawing.Point(12, 40);
            this.colorCombo.Name = "colorCombo";
            this.colorCombo.Size = new System.Drawing.Size(176, 21);
            this.colorCombo.TabIndex = 1;
            //
            // levelLabel
            //
            this.levelLabel.Location = new System.Drawing.Point(12, 70);
            this.levelLabel.Name = "levelLabel";
            this.levelLabel.Size = new System.Drawing.Size(176, 15);
            this.levelLabel.TabIndex = 2;
            this.levelLabel.Text = "Level:";
            //
            // levelCombo
            //
            this.levelCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.levelCombo.FormattingEnabled = true;
            this.levelCombo.Location = new System.Drawing.Point(12, 88);
            this.levelCombo.Name = "levelCombo";
            this.levelCombo.Size = new System.Drawing.Size(176, 21);
            this.levelCombo.TabIndex = 3;
            //
            // modelLabel
            //
            this.modelLabel.AutoEllipsis = true;
            this.modelLabel.Location = new System.Drawing.Point(12, 118);
            this.modelLabel.Name = "modelLabel";
            this.modelLabel.Size = new System.Drawing.Size(176, 15);
            this.modelLabel.TabIndex = 4;
            this.modelLabel.Text = "Model: none";
            //
            // modelButton
            //
            this.modelButton.Location = new System.Drawing.Point(12, 138);
            this.modelButton.Name = "modelButton";
            this.modelButton.Size = new System.Drawing.Size(176, 26);
            this.modelButton.TabIndex = 5;
            this.modelButton.Text = "Load weights...";
            this.modelButton.UseVisualStyleBackColor = true;
            this.modelButton.Click += new System.EventHandler(this.modelButton_Click);
            //
            // newGameButton
            //
            this.newGameButton.Location = new System.Drawing.Point(12, 182);
            this.newGameButton.Name = "newGameButton";
            this.newGameButton.Size = new System.Drawing.Size(176, 26);
            this.newGameButton.TabIndex = 6;
            this.newGameButton.Text = "New game";
            this.newGameButton.UseVisualStyleBackColor = true;
            this.newGameButton.Click += new System.EventHandler(this.newGameButton_Click);
            //
            // loadButton
            //
            this.loadButton.Location = new System.Drawing.Point(12, 214);
            this.loadButton.Name = "loadButton";
            this.loadButton.Size = new System.Drawing.Size(176, 26);
            this.loadButton.TabIndex = 7;
            this.loadButton.Text = "Load game...";
            this.loadButton.UseVisualStyleBackColor = true;
            this.loadButton.Click += new System.EventHandler(this.loadButton_Click);
            //
            // saveDialog
            //
            this.saveDialog.DefaultExt = "txt";
            this.saveDialog.Filter = "Games (*.txt)|*.txt|All files (*.*)|*.*";
            this.saveDialog.Title = "Save game";
            //
            // openDialog
            //
            this.openDialog.Filter = "Games (*.txt)|*.txt|All files (*.*)|*.*";
            this.openDialog.Title = "Load game";
            //
            // modelDialog
            //
            this.modelDialog.Filter = "Weights (*.txt)|*.txt|All files (*.*)|*.*";
            this.modelDialog.Title = "Load weights";
            //
            // animationTimer
            //
            this.animationTimer.Interval = 30;
            this.animationTimer.Tick += new System.EventHandler(this.animationTimer_Tick);
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(836, 662);
            this.Controls.Add(this.boardBox);
            this.Controls.Add(this.statusLabel);
            this.Controls.Add(this.scoreGroup);
            this.Controls.Add(this.gameGroup);
            this.Controls.Add(this.settingsGroup);
            this.MinimumSize = new System.Drawing.Size(812, 661);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Reversi";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.boardBox)).EndInit();
            this.scoreGroup.ResumeLayout(false);
            this.gameGroup.ResumeLayout(false);
            this.settingsGroup.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox boardBox;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.GroupBox scoreGroup;
        private System.Windows.Forms.Label blackLabel;
        private System.Windows.Forms.Label whiteLabel;
        private System.Windows.Forms.Label moveLabel;
        private System.Windows.Forms.GroupBox gameGroup;
        private System.Windows.Forms.Button undoButton;
        private System.Windows.Forms.Button redoButton;
        private System.Windows.Forms.Button hintButton;
        private System.Windows.Forms.Button analyzeButton;
        private System.Windows.Forms.Button saveButton;
        private System.Windows.Forms.GroupBox settingsGroup;
        private System.Windows.Forms.Label colorLabel;
        private System.Windows.Forms.ComboBox colorCombo;
        private System.Windows.Forms.Label levelLabel;
        private System.Windows.Forms.ComboBox levelCombo;
        private System.Windows.Forms.Label modelLabel;
        private System.Windows.Forms.Button modelButton;
        private System.Windows.Forms.Button newGameButton;
        private System.Windows.Forms.Button loadButton;
        private System.Windows.Forms.SaveFileDialog saveDialog;
        private System.Windows.Forms.OpenFileDialog openDialog;
        private System.Windows.Forms.OpenFileDialog modelDialog;
        private System.Windows.Forms.Timer animationTimer;
    }
}
