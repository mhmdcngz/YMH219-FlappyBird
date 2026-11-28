namespace YMH219_FlappyBird
{
    // Oyunun tamamını yönetir: kuş, borular, skor, hız, durum, çarpışma ve çizim.
    // Form bu sınıfa sadece "güncelle", "çiz", "zıpla", "yeniden başlat" der.
    public class Game
    {
        // Fizik ve zorluk ayarları.
        private const float Gravity = 0.5f;      // Her tick'te hıza eklenen miktar
        private const float StartSpeed = 3f;     // Boruların başlangıç hızı (piksel/tick)
        private const float SpeedStep = 0.5f;    // Her seviyede eklenen hız
        private const float MaxSpeed = 7f;       // Hızın üst sınırı
        private const int PointsPerLevel = 5;    // Kaç puanda bir hızlanacağı

        // Yerleşim ayarları (piksel).
        private const int PipeSpacing = 240;     // Ardışık iki boru arasındaki mesafe
        private const int GroundHeight = 60;
        private const int BirdStartX = 80;
        private const int BirdStartY = 250;

        private readonly int width;              // Oyun alanının genişliği
        private readonly int groundY;            // Zeminin üst kenarı
        private readonly Random random = new Random();
        private readonly Bird bird;
        private readonly List<Pipe> pipes = new List<Pipe>();
        private readonly Font bigFont = new Font("Segoe UI", 32, FontStyle.Bold);
        private readonly Font smallFont = new Font("Segoe UI", 14, FontStyle.Bold);

        // Oyunun durumu ve skorları. Dışarıdan okunur, sadece Game değiştirir.
        public GameState State { get; private set; } = GameState.Ready;
        public int Score { get; private set; }
        public int HighScore { get; private set; }
        public float Speed { get; private set; } = StartSpeed;

        // En yüksek skorun dosyaya kaydedilmesi.
        private readonly HighScoreStore highScoreStore = new HighScoreStore();
        private bool highScoreSaveFailed;        // Kayıt başarısız olduysa ekranda uyarı göstermek için

        public Game(int width, int height)
        {
            this.width = width;
            groundY = height - GroundHeight;

            bird = new Bird(BirdStartX, BirdStartY);

            // Föy en az iki engel istiyor. Borular ekranın sağından başlar.
            pipes.Add(new Pipe(width, 200, groundY));
            pipes.Add(new Pipe(width + PipeSpacing, 300, groundY));

            HighScore = highScoreStore.Load();
        }

        // Yeni oyun: nesneler silinmez, başlangıç değerlerine döndürülür.
        public void Restart()
        {
            bird.Reset(BirdStartY);

            for (int i = 0; i < pipes.Count; i++)
            {
                pipes[i].Reset(width + i * PipeSpacing, RandomGapY());
            }

            Score = 0;
            Speed = StartSpeed;
            highScoreSaveFailed = false;
            State = GameState.Ready;
        }

        // Boşluk için rastgele bir yükseklik: üstte ve altta en az 50 piksel boru kalır.
        private int RandomGapY()
        {
            return random.Next(50, groundY - Pipe.GapHeight - 50);
        }

        // Space'e basıldığında çağrılır.
        public void Flap()
        {
            // Başlangıç ekranındaysak ilk basış oyunu başlatır.
            if (State == GameState.Ready)
            {
                State = GameState.Playing;
            }

            // Game Over'da zıplama yok.
            if (State == GameState.Playing)
            {
                bird.Flap();
            }

        }

        // Bir tick'lik oyun mantığı: hareket, skor, yeniden konumlama, çarpışma.
        public void Update()
        {
            // Oyun oynanmıyorsa (Ready ya da GameOver) hiçbir şey hareket etmez.
            if (State != GameState.Playing)
            {
                return;
            }

            bird.Update(Gravity);

            foreach (Pipe pipe in pipes)
            {
                pipe.Move(Speed);

                // Borunun sağ kenarı kuşun soluna geçtiyse boru geçilmiştir. Passed bayrağı iki kez sayılmasını önler.
                if (!pipe.Passed && pipe.X + Pipe.Width < bird.X)
                {
                    pipe.Passed = true;
                    Score++;
                    // Hız skordan hesaplanır: her PointsPerLevel puanda bir SpeedStep artar, MaxSpeed'i geçmez.
                    Speed = Math.Min(StartSpeed + (Score / PointsPerLevel) * SpeedStep, MaxSpeed);
                }

                // Ekrandan çıkan boru, boru dizisinin en sonuna taşınır. Aralıklar eşit kalır.
                if (pipe.IsOffScreen)
                {
                    float newX = pipe.X + pipes.Count * PipeSpacing;
                    pipe.Reset(newX, RandomGapY());
                }
            }

            if (HasCollision())
            {
                State = GameState.GameOver;
                UpdateHighScore();
            }
        }

        // Rekor kırıldıysa kaydeder. Kayıt başarısız olursa uyarı bayrağını kaldırır.
        private void UpdateHighScore()
        {
            if (Score > HighScore)
            {
                HighScore = Score;
                highScoreSaveFailed = !highScoreStore.Save(HighScore);
            }
        }

        // Kuş zemine, tavana ya da bir boruya değiyor mu?
        private bool HasCollision()
        {
            Rectangle b = bird.Bounds;

            // Zemin ve tavan. Tavan sayılmasaydı kuş boruların üstünden uçabilirdi.
            if (b.Bottom >= groundY || b.Top < 0)
            {
                return true;
            }

            foreach(Pipe pipe in pipes)
            {
                if (pipe.Hits(b))
                {
                    return true;
                }
            }

            return false;
        }

        // Ekranın tamamını çizer. Sonra çizilen öncekinin üstünde görünür.
        public void Draw(Graphics g)
        {
            g.Clear(Color.SkyBlue);

            foreach (Pipe pipe in pipes)
            {
                pipe.Draw(g);
            }

            g.FillRectangle(Brushes.SaddleBrown, 0, groundY, width, GroundHeight);

            bird.Draw(g);

            // Skor üst ortada. MeasureString yazının genişliğini ölçer, böylece ortalanabilir.
            string scoreText = Score.ToString();
            SizeF scoreSize = g.MeasureString(scoreText, bigFont);
            g.DrawString(scoreText, bigFont, Brushes.White, (width - scoreSize.Width) / 2, 20);

            g.DrawString("En iyi: " + HighScore, smallFont, Brushes.White, 10, 10);

            if (State == GameState.Ready)
            {
                string hint = "Başlamak için Space";
                SizeF hintSize = g.MeasureString(hint, smallFont);
                g.DrawString(hint, smallFont, Brushes.White, (width - hintSize.Width) / 2, groundY / 2 + 40);
            }

            if(State == GameState.GameOver)
            {
                string text = "Game Over";

                SizeF size = g.MeasureString(text, bigFont);

                float x = (width - size.Width) / 2;
                float y = (groundY - size.Height) / 2;

                g.DrawString(text, bigFont, Brushes.White, x, y);

                string restartHint = "Yeniden başlamak için R";
                SizeF restartSize = g.MeasureString(restartHint, smallFont);
                g.DrawString(restartHint, smallFont, Brushes.White, (width - restartSize.Width) / 2, y + size.Height + 10);

                if (highScoreSaveFailed)
                {
                    string warning = "En yüksek skor kaydedilemedi";
                    SizeF warningSize = g.MeasureString(warning, smallFont);
                    g.DrawString(warning, smallFont, Brushes.DarkRed, (width - warningSize.Width) / 2, y + size.Height + 40);
                }
            }
        }
    }
}
