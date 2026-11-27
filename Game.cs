namespace YMH219_FlappyBird
{
    public class Game
    {
        private const float Gravity = 0.5f;
        private const float StartSpeed = 3f;
        private const float SpeedStep = 0.5f;
        private const float MaxSpeed = 7f;
        private const int PointsPerLevel = 5;
        private const int PipeSpacing = 240;
        private const int GroundHeight = 60;
        private const int BirdStartX = 80;
        private const int BirdStartY = 250;

        private readonly int width;
        private readonly int groundY;
        private readonly Random random = new Random();
        private readonly Bird bird;
        private readonly List<Pipe> pipes = new List<Pipe>();
        private readonly Font bigFont = new Font("Segoe UI", 32, FontStyle.Bold);
        private readonly Font smallFont = new Font("Segoe UI", 14, FontStyle.Bold);

        public GameState State { get; private set; } = GameState.Ready;
        public int Score { get; private set; }
        public int HighScore { get; private set; }
        public float Speed { get; private set; } = StartSpeed;

        private readonly HighScoreStore highScoreStore = new HighScoreStore();
        private bool highScoreSaveFailed;

        public Game(int width, int height)
        {
            this.width = width;
            groundY = height - GroundHeight;

            bird = new Bird(BirdStartX, BirdStartY);

            pipes.Add(new Pipe(width, 200, groundY));
            pipes.Add(new Pipe(width + PipeSpacing, 300, groundY));

            HighScore = highScoreStore.Load();
        }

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

        private int RandomGapY()
        {
            return random.Next(50, groundY - Pipe.GapHeight - 50);
        }

        public void Flap()
        {
            if (State == GameState.Ready)
            {
                State = GameState.Playing;
            }

            if (State == GameState.Playing)
            {
                bird.Flap();
            }
            
        }

        public void Update()
        {
            if (State != GameState.Playing)
            {
                return;
            }

            bird.Update(Gravity);

            foreach (Pipe pipe in pipes)
            {
                pipe.Move(Speed);

                if (!pipe.Passed && pipe.X + Pipe.Width < bird.X)
                {
                    pipe.Passed = true;
                    Score++;
                    Speed = Math.Min(StartSpeed + (Score / PointsPerLevel) * SpeedStep, MaxSpeed);
                }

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

        private void UpdateHighScore()
        {
            if (Score > HighScore)
            {
                HighScore = Score;
                highScoreSaveFailed = !highScoreStore.Save(HighScore);
            }
        }

        private bool HasCollision()
        {
            Rectangle b = bird.Bounds;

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

        public void Draw(Graphics g)
        {
            g.Clear(Color.SkyBlue);

            foreach (Pipe pipe in pipes)
            {
                pipe.Draw(g);
            }

            g.FillRectangle(Brushes.SaddleBrown, 0, groundY, width, GroundHeight);

            bird.Draw(g);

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