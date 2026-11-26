using System;
using System.Windows.Forms;
using FlappyBird.Game;

namespace FlappyBird
{
    public partial class MainForm : Form
    {
        // Oyun alanının sabit boyutu (piksel). Form bu alana göre ayarlanır.
        private const int GameWidth = 400;
        private const int GameHeight = 600;

        private readonly GameEngine _engine;

        public MainForm()
        {
            InitializeComponent();

            _engine = new GameEngine(GameWidth, GameHeight);
            _engine.ScoreChanged += Engine_ScoreChanged;
            _engine.StateChanged += Engine_StateChanged;

            UpdateLabels();
            gameTimer.Start();
        }

        /// <summary>
        /// Tuşları form düzeyinde yakalar. Böylece butonlar odakta olsa bile
        /// Boşluk tuşu butona tıklamak yerine kuşu zıplatır.
        /// </summary>
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Space:
                case Keys.Up:
                case Keys.W:
                    _engine.Flap();
                    return true;
                case Keys.P:
                case Keys.Escape:
                    _engine.TogglePause();
                    return true;
                case Keys.R:
                case Keys.Enter:
                    if (_engine.State == GameState.GameOver || keyData == Keys.R)
                    {
                        _engine.Reset();
                    }
                    return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            _engine.Update();
            gamePanel.Invalidate();
        }

        private void gamePanel_Paint(object sender, PaintEventArgs e)
        {
            _engine.Draw(e.Graphics);
        }

        private void btnNewGame_Click(object sender, EventArgs e)
        {
            _engine.Reset();
            gamePanel.Focus();
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            _engine.TogglePause();
            gamePanel.Focus();
        }

        private void Engine_ScoreChanged(object sender, EventArgs e)
        {
            UpdateLabels();
        }

        private void Engine_StateChanged(object sender, EventArgs e)
        {
            UpdateLabels();
        }

        private void UpdateLabels()
        {
            lblScore.Text = "Skor: " + _engine.Score;
            lblHighScore.Text = "Rekor: " + _engine.HighScore;
            lblLevel.Text = "Seviye: " + _engine.Level + " (hız " + _engine.Speed.ToString("0.0") + ")";

            switch (_engine.State)
            {
                case GameState.Ready:
                    lblState.Text = "Hazır";
                    break;
                case GameState.Playing:
                    lblState.Text = "Oynanıyor";
                    break;
                case GameState.Paused:
                    lblState.Text = "Duraklatıldı";
                    break;
                case GameState.GameOver:
                    lblState.Text = "Oyun bitti";
                    break;
            }

            btnPause.Text = _engine.State == GameState.Paused ? "Devam" : "Duraklat";
            btnPause.Enabled = _engine.State == GameState.Playing || _engine.State == GameState.Paused;
        }
    }
}
