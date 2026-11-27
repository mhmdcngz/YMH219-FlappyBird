namespace YMH219_FlappyBird
{
    public partial class MainForm : Form
    {
        private const float Gravity = 0.5f;
        private readonly Bird bird;
        private readonly List<Pipe> pipes = new List<Pipe>();
        public MainForm()
        {
            InitializeComponent();
            DoubleBuffered = true;
            bird = new Bird(80, 250);
            pipes.Add(new Pipe(250, 200, ClientSize.Height));
            pipes.Add(new Pipe(470, 300, ClientSize.Height));

            gameTimer.Start();
        }

        private void MainForm_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.Clear(Color.SkyBlue);

            foreach (Pipe pipe in pipes)
            {
                pipe.Draw(e.Graphics);
            }

            bird.Draw(e.Graphics);
        }

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            bird.Update(Gravity);

            Invalidate();
        }

        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                bird.Flap();
            }
        }
    }
}
