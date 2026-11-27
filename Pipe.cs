namespace YMH219_FlappyBird
{
    public class Pipe
    {
        public const int Width = 60;
        public const int GapHeight = 150;
        private readonly int groundY;
        public float X { get; private set; }
        public int GapY { get; private set; }
        public bool Passed { get; set; }

        public Rectangle TopRect => new Rectangle((int)X, 0, Width, GapY);
        public Rectangle BottomRect => new Rectangle((int)X, GapY + GapHeight, Width, groundY - (GapY + GapHeight));
        public bool IsOffScreen => X + Width < 0;

        public bool Hits(Rectangle r)
        {
            return TopRect.IntersectsWith(r) || BottomRect.IntersectsWith(r);
        }

        public Pipe(float x, int gapY, int groundY)
        {
            X = x;
            GapY = gapY;
            this.groundY = groundY;
        }

        public void Move(float speed)
        {
            X -= speed;
        }

        public void Reset(float x, int gapY)
        {
            X = x;
            GapY = gapY;
            Passed = false;
        }

        public void Draw(Graphics g)
        {
            g.FillRectangle(Brushes.ForestGreen, TopRect);
            g.FillRectangle(Brushes.ForestGreen, BottomRect);
        }
    }
}