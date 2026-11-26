using System;
using System.Drawing;

namespace FlappyBird.Game
{
    /// <summary>
    /// Üst ve alt borudan oluşan engel çifti. Sağdan sola hareket eder,
    /// ekrandan çıkınca yeniden sağa konumlandırılır.
    /// </summary>
    public class PipePair
    {
        public const int Width = 70;

        private readonly Random _random;

        public float X { get; private set; }

        /// <summary>Geçiş boşluğunun üst kenarının Y değeri.</summary>
        public float GapTop { get; private set; }

        public int GapHeight { get; private set; }

        /// <summary>Kuş bu engeli geçtiğinde skor bir kez artırılsın diye tutulur.</summary>
        public bool Passed { get; set; }

        public PipePair(float x, int gapHeight, Random random)
        {
            _random = random;
            GapHeight = gapHeight;
            Respawn(x, 0);
        }

        public float Right
        {
            get { return X + Width; }
        }

        public void Move(float speed)
        {
            X -= speed;
        }

        public bool IsOffScreen
        {
            get { return Right < 0; }
        }

        /// <summary>Engeli verilen X konumuna taşır ve rastgele yeni bir boşluk yüksekliği seçer.</summary>
        public void Respawn(float x, int groundTop)
        {
            X = x;
            Passed = false;
            int playHeight = groundTop > 0 ? groundTop : 480;
            int margin = 50;
            int maxTop = Math.Max(margin + 1, playHeight - GapHeight - margin);
            GapTop = _random.Next(margin, maxTop);
        }

        public RectangleF TopRect
        {
            get { return new RectangleF(X, 0, Width, GapTop); }
        }

        public RectangleF BottomRect(int groundTop)
        {
            float top = GapTop + GapHeight;
            return new RectangleF(X, top, Width, Math.Max(0, groundTop - top));
        }

        public bool Collides(RectangleF bird, int groundTop)
        {
            // Kuşun çarpışma kutusu biraz küçültülür; böylece köşelerden haksız ölüm olmaz.
            var hitBox = RectangleF.Inflate(bird, -4, -4);
            return hitBox.IntersectsWith(TopRect) || hitBox.IntersectsWith(BottomRect(groundTop));
        }

        public void Draw(Graphics g, int groundTop)
        {
            using (var pipeBrush = new SolidBrush(Color.FromArgb(76, 175, 80)))
            using (var capBrush = new SolidBrush(Color.FromArgb(56, 142, 60)))
            using (var outline = new Pen(Color.FromArgb(27, 94, 32), 2))
            {
                var top = TopRect;
                var bottom = BottomRect(groundTop);

                g.FillRectangle(pipeBrush, top);
                g.DrawRectangle(outline, top.X, top.Y, top.Width, top.Height);
                var topCap = new RectangleF(X - 5, GapTop - 22, Width + 10, 22);
                g.FillRectangle(capBrush, topCap);
                g.DrawRectangle(outline, topCap.X, topCap.Y, topCap.Width, topCap.Height);

                g.FillRectangle(pipeBrush, bottom);
                g.DrawRectangle(outline, bottom.X, bottom.Y, bottom.Width, bottom.Height);
                var bottomCap = new RectangleF(X - 5, bottom.Y, Width + 10, 22);
                g.FillRectangle(capBrush, bottomCap);
                g.DrawRectangle(outline, bottomCap.X, bottomCap.Y, bottomCap.Width, bottomCap.Height);
            }
        }
    }
}
