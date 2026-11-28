namespace YMH219_FlappyBird
{
    // Bir boru çifti: üst ve alt boru aynı X'te birlikte hareket eder, aralarında kuşun geçeceği boşluk vardır.
    public class Pipe
    {
        // Borunun genişliği ve boşluğun yüksekliği (piksel).
        public const int Width = 60;
        public const int GapHeight = 150;

        // Alt borunun bittiği yer (zeminin üst kenarı).
        private readonly int groundY;

        // Borunun sol kenarı. Her tick'te azalır (sola kayar).
        public float X { get; private set; }

        // Boşluğun üst kenarı. Üst borunun boyu bu değere eşittir.
        public int GapY { get; private set; }

        // Kuş bu boruyu geçti mi? Skorun her boru için bir kez artması için.
        public bool Passed { get; set; }

        // Üst boru: ekranın tepesinden boşluğun başına kadar.
        public Rectangle TopRect => new Rectangle((int)X, 0, Width, GapY);

        // Alt boru: boşluğun bitişinden zemine kadar.
        public Rectangle BottomRect => new Rectangle((int)X, GapY + GapHeight, Width, groundY - (GapY + GapHeight));

        // Borunun sağ kenarı ekranın solundan çıktıysa boru ekran dışındadır.
        public bool IsOffScreen => X + Width < 0;

        // Verilen dikdörtgen (kuş) üst ya da alt boruyla kesişiyor mu?
        public bool Hits(Rectangle r)
        {
            return TopRect.IntersectsWith(r) || BottomRect.IntersectsWith(r);
        }

        public Pipe(float x, int gapY, int groundY)
        {
            X = x;
            GapY = gapY;
            // this.groundY alanı, groundY ise parametre. Adları aynı olduğu için "this." ile ayrılır.
            this.groundY = groundY;
        }

        // Boruyu "speed" piksel sola kaydırır.
        public void Move(float speed)
        {
            X -= speed;
        }

        // Ekrandan çıkan boruyu yeni konuma ve yeni boşluk yüksekliğine taşır (yeniden kullanım).
        public void Reset(float x, int gapY)
        {
            X = x;
            GapY = gapY;
            Passed = false;
        }

        // İki boruyu yeşil dikdörtgen olarak çizer.
        public void Draw(Graphics g)
        {
            g.FillRectangle(Brushes.ForestGreen, TopRect);
            g.FillRectangle(Brushes.ForestGreen, BottomRect);
        }
    }
}
