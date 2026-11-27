namespace YMH219_FlappyBird
{
    public class Game
    {
        private const float Gravity = 0.5f;
        private const float PipeSpeed = 3f;
        private const int PipeSpacing = 240;
        private const int GroundHeight = 60;

        private readonly int width;
        private readonly int groundY;
        private readonly Random random = new Random();
        private readonly Bird bird;
        private readonly List<Pipe> pipes = new List<Pipe>();
        private readonly Font bigFont = new Font("Segoe UI", 32, FontStyle.Bold);

        public GameState State { get; private set; } = GameState.Playing;
        public int Score { get; private set; }

        public Game(int width, int height)
        {
            this.width = width;
            groundY = height - GroundHeight;

            bird = new Bird(80, 250);

            pipes.Add(new Pipe(width, 200, groundY));
            pipes.Add(new Pipe(width + PipeSpacing, 300, groundY));
        }

        public void Flap()
        {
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
                pipe.Move(PipeSpeed);

                if (!pipe.Passed && pipe.X + Pipe.Width < bird.X)
                {
                    pipe.Passed = true;
                    Score++;
                }

                if (pipe.IsOffScreen)
                {
                    float newX = pipe.X + pipes.Count * PipeSpacing;
                    int newGapY = random.Next(50, groundY - Pipe.GapHeight - 50);
                    pipe.Reset(newX, newGapY);
                }
            }

            if (HasCollision())
            {
                State = GameState.GameOver;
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

            if(State == GameState.GameOver)
            {
                string text = "Game Over";

                SizeF size = g.MeasureString(text, bigFont);

                float x = (width - size.Width) / 2;
                float y = (groundY - size.Height) / 2;

                g.DrawString(text, bigFont, Brushes.White, x, y);
            }
        }
    }
}