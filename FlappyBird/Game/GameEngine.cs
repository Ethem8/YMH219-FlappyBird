using System;
using System.Collections.Generic;
using System.Drawing;

namespace FlappyBird.Game
{
    /// <summary>
    /// Oyunun kurallarını yöneten sınıf: kuş, engeller, skor, hız, seviye ve durum.
    /// Form sadece bu sınıfı her timer tikinde günceller ve çizdirir.
    /// </summary>
    public class GameEngine
    {
        private const int PipeCount = 3;
        private const int PipeSpacing = 230;
        private const int GapHeight = 160;
        private const float StartSpeed = 3.0f;
        private const float SpeedStep = 0.5f;
        private const float MaxSpeed = 7.0f;
        private const int PointsPerLevel = 5;

        private readonly Random _random = new Random();
        private readonly List<PipePair> _pipes = new List<PipePair>();
        private readonly HighScoreStore _highScoreStore = new HighScoreStore();

        public int Width { get; private set; }
        public int Height { get; private set; }
        public int GroundHeight { get; private set; }

        public Bird Bird { get; private set; }
        public GameState State { get; private set; }
        public int Score { get; private set; }
        public int HighScore { get; private set; }
        public float Speed { get; private set; }
        public int Level { get; private set; }
        public bool IsNewHighScore { get; private set; }

        /// <summary>Skor değiştiğinde (ör. etiketleri güncellemek için) tetiklenir.</summary>
        public event EventHandler ScoreChanged;

        /// <summary>Oyun durumu değiştiğinde tetiklenir.</summary>
        public event EventHandler StateChanged;

        public GameEngine(int width, int height)
        {
            Width = width;
            Height = height;
            GroundHeight = 70;
            Bird = new Bird(80, height / 2f - 60);
            for (int i = 0; i < PipeCount; i++)
            {
                _pipes.Add(new PipePair(0, GapHeight, _random));
            }
            HighScore = _highScoreStore.Load();
            Reset();
        }

        public int GroundTop
        {
            get { return Height - GroundHeight; }
        }

        public IReadOnlyList<PipePair> Pipes
        {
            get { return _pipes; }
        }

        /// <summary>Oyunu başlangıç durumuna getirir (Yeni Oyun / Yeniden Başlat).</summary>
        public void Reset()
        {
            Bird.Reset();
            Score = 0;
            Level = 1;
            Speed = StartSpeed;
            IsNewHighScore = false;
            for (int i = 0; i < _pipes.Count; i++)
            {
                _pipes[i].Respawn(Width + 120 + i * PipeSpacing, GroundTop);
            }
            SetState(GameState.Ready);
            OnScoreChanged();
        }

        /// <summary>Zıplama tuşuna basıldığında çağrılır.</summary>
        public void Flap()
        {
            if (State == GameState.Ready)
            {
                SetState(GameState.Playing);
            }
            if (State == GameState.Playing)
            {
                Bird.Flap();
            }
        }

        public void TogglePause()
        {
            if (State == GameState.Playing)
            {
                SetState(GameState.Paused);
            }
            else if (State == GameState.Paused)
            {
                SetState(GameState.Playing);
            }
        }

        /// <summary>Bir oyun karesini ilerletir. Timer.Tick içinden çağrılır.</summary>
        public void Update()
        {
            if (State != GameState.Playing)
            {
                return;
            }

            Bird.Update();
            Bird.ClampTop(0);

            float farthestX = 0;
            foreach (var pipe in _pipes)
            {
                if (pipe.X > farthestX) farthestX = pipe.X;
            }

            foreach (var pipe in _pipes)
            {
                pipe.Move(Speed);

                if (pipe.IsOffScreen)
                {
                    // Ekrandan çıkan engel en sağdaki engelin arkasına yeniden yerleştirilir.
                    pipe.Respawn(farthestX + PipeSpacing, GroundTop);
                    farthestX = pipe.X;
                }

                if (!pipe.Passed && pipe.Right < Bird.X)
                {
                    pipe.Passed = true;
                    AddPoint();
                }

                if (pipe.Collides(Bird.Bounds, GroundTop))
                {
                    EndGame();
                    return;
                }
            }

            if (Bird.Bounds.Bottom >= GroundTop)
            {
                EndGame();
            }
        }

        private void AddPoint()
        {
            Score++;
            // Her 5 puanda bir seviye atlanır ve oyun hızlanır.
            int newLevel = Score / PointsPerLevel + 1;
            if (newLevel != Level)
            {
                Level = newLevel;
                Speed = Math.Min(MaxSpeed, StartSpeed + (Level - 1) * SpeedStep);
            }
            OnScoreChanged();
        }

        private void EndGame()
        {
            if (Score > HighScore)
            {
                HighScore = Score;
                IsNewHighScore = true;
                _highScoreStore.Save(HighScore);
            }
            SetState(GameState.GameOver);
            OnScoreChanged();
        }

        private void SetState(GameState state)
        {
            if (State == state)
            {
                return;
            }
            State = state;
            var handler = StateChanged;
            if (handler != null) handler(this, EventArgs.Empty);
        }

        private void OnScoreChanged()
        {
            var handler = ScoreChanged;
            if (handler != null) handler(this, EventArgs.Empty);
        }

        /// <summary>Oyun sahnesinin tamamını çizer.</summary>
        public void Draw(Graphics g)
        {
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            using (var sky = new System.Drawing.Drawing2D.LinearGradientBrush(
                new Rectangle(0, 0, Width, GroundTop), Color.FromArgb(112, 197, 206), Color.FromArgb(200, 236, 240), 90f))
            {
                g.FillRectangle(sky, 0, 0, Width, GroundTop);
            }

            foreach (var pipe in _pipes)
            {
                pipe.Draw(g, GroundTop);
            }

            using (var ground = new SolidBrush(Color.FromArgb(222, 216, 149)))
            using (var grass = new SolidBrush(Color.FromArgb(115, 191, 46)))
            {
                g.FillRectangle(ground, 0, GroundTop, Width, GroundHeight);
                g.FillRectangle(grass, 0, GroundTop, Width, 12);
            }

            Bird.Draw(g);

            DrawScore(g);
            DrawOverlay(g);
        }

        private void DrawScore(Graphics g)
        {
            using (var font = new Font("Segoe UI", 34, FontStyle.Bold))
            using (var shadow = new SolidBrush(Color.FromArgb(120, 0, 0, 0)))
            using (var fore = new SolidBrush(Color.White))
            {
                string text = Score.ToString();
                var size = g.MeasureString(text, font);
                float x = (Width - size.Width) / 2f;
                g.DrawString(text, font, shadow, x + 2, 22);
                g.DrawString(text, font, fore, x, 20);
            }
        }

        private void DrawOverlay(Graphics g)
        {
            string title = null;
            string detail = null;

            switch (State)
            {
                case GameState.Ready:
                    title = "Hazır mısın?";
                    detail = "Başlamak ve zıplamak için Boşluk / Yukarı ok";
                    break;
                case GameState.Paused:
                    title = "Duraklatıldı";
                    detail = "Devam etmek için P";
                    break;
                case GameState.GameOver:
                    title = "Game Over";
                    detail = "Skor: " + Score + "   En yüksek: " + HighScore +
                             (IsNewHighScore ? "\nYeni rekor!" : "") +
                             "\nYeniden başlamak için Enter veya R";
                    break;
            }

            if (title == null)
            {
                return;
            }

            var box = new RectangleF(30, GroundTop / 2f - 90, Width - 60, 170);
            using (var back = new SolidBrush(Color.FromArgb(190, 30, 30, 30)))
            using (var titleFont = new Font("Segoe UI", 26, FontStyle.Bold))
            using (var detailFont = new Font("Segoe UI", 11))
            using (var titleBrush = new SolidBrush(State == GameState.GameOver ? Color.Tomato : Color.White))
            using (var detailBrush = new SolidBrush(Color.WhiteSmoke))
            using (var format = new StringFormat { Alignment = StringAlignment.Center })
            {
                g.FillRectangle(back, box);
                g.DrawString(title, titleFont, titleBrush, new RectangleF(box.X, box.Y + 15, box.Width, 50), format);
                g.DrawString(detail, detailFont, detailBrush, new RectangleF(box.X + 10, box.Y + 75, box.Width - 20, 90), format);
            }
        }
    }
}
