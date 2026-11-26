using System.Drawing;

namespace FlappyBird.Game
{
    /// <summary>
    /// Oyuncunun kontrol ettiği kuş. Konumunu, dikey hızını ve
    /// yer çekimi etkisini kendi içinde yönetir.
    /// </summary>
    public class Bird
    {
        public const int Size = 34;

        private readonly float _startX;
        private readonly float _startY;

        public float X { get; private set; }
        public float Y { get; private set; }
        public float VelocityY { get; private set; }

        /// <summary>Her karede hıza eklenen yer çekimi ivmesi.</summary>
        public float Gravity { get; set; }

        /// <summary>Zıplama anında verilen yukarı yönlü hız (negatif = yukarı).</summary>
        public float FlapStrength { get; set; }

        /// <summary>Düşüş hızının üst sınırı.</summary>
        public float MaxFallSpeed { get; set; }

        public Bird(float startX, float startY)
        {
            _startX = startX;
            _startY = startY;
            Gravity = 0.55f;
            FlapStrength = -8.5f;
            MaxFallSpeed = 11f;
            Reset();
        }

        public RectangleF Bounds
        {
            get { return new RectangleF(X, Y, Size, Size); }
        }

        public void Reset()
        {
            X = _startX;
            Y = _startY;
            VelocityY = 0;
        }

        public void Flap()
        {
            VelocityY = FlapStrength;
        }

        /// <summary>Bir oyun karesi ilerletir: yer çekimini uygular ve konumu günceller.</summary>
        public void Update()
        {
            VelocityY += Gravity;
            if (VelocityY > MaxFallSpeed)
            {
                VelocityY = MaxFallSpeed;
            }
            Y += VelocityY;
        }

        /// <summary>Kuşu tavanın dışına çıkmaması için sınırlar.</summary>
        public void ClampTop(float top)
        {
            if (Y < top)
            {
                Y = top;
                VelocityY = 0;
            }
        }

        public void Draw(Graphics g)
        {
            // Hıza göre hafif eğim: yükselirken yukarı, düşerken aşağı bakar.
            float angle = VelocityY * 3f;
            if (angle > 60) angle = 60;
            if (angle < -30) angle = -30;

            var state = g.Save();
            g.TranslateTransform(X + Size / 2f, Y + Size / 2f);
            g.RotateTransform(angle);

            var body = new RectangleF(-Size / 2f, -Size / 2f, Size, Size);
            using (var bodyBrush = new SolidBrush(Color.Gold))
            using (var outline = new Pen(Color.DarkOrange, 2))
            using (var eyeBrush = new SolidBrush(Color.White))
            using (var pupilBrush = new SolidBrush(Color.Black))
            using (var beakBrush = new SolidBrush(Color.OrangeRed))
            using (var wingBrush = new SolidBrush(Color.Khaki))
            {
                g.FillEllipse(bodyBrush, body);
                g.DrawEllipse(outline, body);
                g.FillEllipse(wingBrush, -Size / 2f + 3, -2, 16, 10);
                g.FillEllipse(eyeBrush, 4, -12, 11, 11);
                g.FillEllipse(pupilBrush, 9, -9, 5, 5);
                g.FillPolygon(beakBrush, new[]
                {
                    new PointF(Size / 2f - 4, -2),
                    new PointF(Size / 2f + 9, 3),
                    new PointF(Size / 2f - 4, 8)
                });
            }

            g.Restore(state);
        }
    }
}
