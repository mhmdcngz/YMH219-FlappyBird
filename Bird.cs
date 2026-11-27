namespace YMH219_FlappyBird
{
    public class Bird
    {
        public const int Width = 34;
        public const int Height = 24;
        private const float FlapStrength = -8f;

        public float X { get; private set; }
        public float Y { get; private set; }

        public float Velocity { get; private set; }

        public Rectangle Bounds => new Rectangle((int)X, (int)Y, Width, Height);

        public Bird(float x, float y)
        {
            X = x;
            Y = y;
            Velocity = 0;
        }

        public void Reset(float y)
        {
            Y = y;
            Velocity = 0;
        }

        public void Flap()
        {
            Velocity = FlapStrength;
        }

        public void Draw(Graphics g)
        {
            g.FillEllipse(Brushes.Gold, Bounds);
            g.DrawEllipse(Pens.DarkOrange, Bounds);
        }

        public void Update(float gravity)
        {
            Velocity += gravity;

            Y += Velocity;
        }
    }
}