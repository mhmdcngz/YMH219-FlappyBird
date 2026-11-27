namespace YMH219_FlappyBird
{
    public class Game
    {
        private const float Gravity = 0.5f;
        private const float PipeSpeed = 3f;
        private const int PipeSpacing = 240;

        private readonly int height;
        private readonly Random random = new Random();
        private readonly Bird bird;
        private readonly List<Pipe> pipes = new List<Pipe>();

        public Game(int width, int height)
        {
            this.height = height;

            bird = new Bird(80, 250);

            pipes.Add(new Pipe(width, 200, height));
            pipes.Add(new Pipe(width + PipeSpacing, 300, height));
        }

        public void Flap()
        {
            bird.Flap();
        }

        public void Update()
        {
            bird.Update(Gravity);

            foreach (Pipe pipe in pipes)
            {
                pipe.Move(PipeSpeed);

                if (pipe.IsOffScreen)
                {
                    float newX = pipe.X + pipes.Count * PipeSpacing;
                    int newGapY = random.Next(50, height - Pipe.GapHeight - 50);
                    pipe.Reset(newX, newGapY);
                }
            }
        }

        public void Draw(Graphics g)
        {
            g.Clear(Color.SkyBlue);

            foreach (Pipe pipe in pipes)
            {
                pipe.Draw(g);
            }

            bird.Draw(g);
        }
    }
}