namespace YMH219_FlappyBird
{
    // Oyuncunun kontrol ettiği kuş: konumunu, hızını tutar ve kendini çizer.
    public class Bird
    {
        // Kuşun piksel cinsinden boyutu.
        public const int Width = 34;
        public const int Height = 24;

        // Zıplama anında verilen hız. Negatif değer yukarı demek (Y yukarı doğru azalır).
        private const float FlapStrength = -8f;

        // Sol üst köşenin konumu. Dışarıdan okunur, sadece Bird değiştirir (kapsülleme).
        public float X { get; private set; }
        public float Y { get; private set; }

        // Dikey hız: pozitifse kuş düşer, negatifse yükselir.
        public float Velocity { get; private set; }

        // Çizim ve çarpışma kontrolünde kullanılan dikdörtgen. Her okunduğunda X ve Y'den hesaplanır.
        public Rectangle Bounds => new Rectangle((int)X, (int)Y, Width, Height);

        public Bird(float x, float y)
        {
            X = x;
            Y = y;
            Velocity = 0;
        }

        // Yeni oyunda kuşu başlangıç yüksekliğine alır ve durdurur.
        public void Reset(float y)
        {
            Y = y;
            Velocity = 0;
        }

        // Zıplama: hız artırılmaz, sabit değere eşitlenir. Böylece her zıplama aynı güçte olur.
        public void Flap()
        {
            Velocity = FlapStrength;
        }

        // Kuşu sarı bir elips olarak çizer.
        public void Draw(Graphics g)
        {
            g.FillEllipse(Brushes.Gold, Bounds);
            g.DrawEllipse(Pens.DarkOrange, Bounds);
        }

        // Her tick'te çağrılır: yer çekimi hızı artırır, hız da konumu değiştirir.
        public void Update(float gravity)
        {
            Velocity += gravity;

            Y += Velocity;
        }
    }
}
