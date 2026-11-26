namespace FlappyBird
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.gamePanel = new FlappyBird.GamePanel();
            this.gameTimer = new System.Windows.Forms.Timer(this.components);
            this.topPanel = new System.Windows.Forms.Panel();
            this.btnNewGame = new System.Windows.Forms.Button();
            this.btnPause = new System.Windows.Forms.Button();
            this.lblHelp = new System.Windows.Forms.Label();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblScore = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblHighScore = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblLevel = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblState = new System.Windows.Forms.ToolStripStatusLabel();
            this.topPanel.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            //
            // topPanel
            //
            this.topPanel.Controls.Add(this.lblHelp);
            this.topPanel.Controls.Add(this.btnPause);
            this.topPanel.Controls.Add(this.btnNewGame);
            this.topPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.topPanel.Location = new System.Drawing.Point(0, 0);
            this.topPanel.Size = new System.Drawing.Size(400, 40);
            this.topPanel.Name = "topPanel";
            //
            // btnNewGame
            //
            this.btnNewGame.Location = new System.Drawing.Point(8, 7);
            this.btnNewGame.Name = "btnNewGame";
            this.btnNewGame.Size = new System.Drawing.Size(95, 27);
            this.btnNewGame.TabStop = false;
            this.btnNewGame.Text = "Yeni Oyun";
            this.btnNewGame.UseVisualStyleBackColor = true;
            this.btnNewGame.Click += new System.EventHandler(this.btnNewGame_Click);
            //
            // btnPause
            //
            this.btnPause.Location = new System.Drawing.Point(109, 7);
            this.btnPause.Name = "btnPause";
            this.btnPause.Size = new System.Drawing.Size(95, 27);
            this.btnPause.TabStop = false;
            this.btnPause.Text = "Duraklat";
            this.btnPause.UseVisualStyleBackColor = true;
            this.btnPause.Click += new System.EventHandler(this.btnPause_Click);
            //
            // lblHelp
            //
            this.lblHelp.AutoSize = true;
            this.lblHelp.ForeColor = System.Drawing.Color.DimGray;
            this.lblHelp.Location = new System.Drawing.Point(212, 13);
            this.lblHelp.Name = "lblHelp";
            this.lblHelp.Text = "Boşluk: zıpla · P: duraklat";
            //
            // gamePanel
            //
            this.gamePanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gamePanel.Name = "gamePanel";
            this.gamePanel.Paint += new System.Windows.Forms.PaintEventHandler(this.gamePanel_Paint);
            //
            // gameTimer
            //
            this.gameTimer.Interval = 16;
            this.gameTimer.Tick += new System.EventHandler(this.gameTimer_Tick);
            //
            // statusStrip
            //
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.lblScore,
                this.lblHighScore,
                this.lblLevel,
                this.lblState});
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.SizingGrip = false;
            //
            // lblScore
            //
            this.lblScore.Name = "lblScore";
            this.lblScore.Text = "Skor: 0";
            //
            // lblHighScore
            //
            this.lblHighScore.Name = "lblHighScore";
            this.lblHighScore.Text = "Rekor: 0";
            //
            // lblLevel
            //
            this.lblLevel.Name = "lblLevel";
            this.lblLevel.Text = "Seviye: 1";
            //
            // lblState
            //
            this.lblState.Name = "lblState";
            this.lblState.Spring = true;
            this.lblState.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblState.Text = "Hazır";
            //
            // MainForm
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(400, 662);
            this.Controls.Add(this.gamePanel);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.topPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "YMH219 - Flappy Bird";
            this.topPanel.ResumeLayout(false);
            this.topPanel.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private FlappyBird.GamePanel gamePanel;
        private System.Windows.Forms.Timer gameTimer;
        private System.Windows.Forms.Panel topPanel;
        private System.Windows.Forms.Button btnNewGame;
        private System.Windows.Forms.Button btnPause;
        private System.Windows.Forms.Label lblHelp;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblScore;
        private System.Windows.Forms.ToolStripStatusLabel lblHighScore;
        private System.Windows.Forms.ToolStripStatusLabel lblLevel;
        private System.Windows.Forms.ToolStripStatusLabel lblState;
    }
}
