namespace YMH219_FlappyBird
{
    public partial class MainForm : Form
    {
        private readonly Bird bird;
        public MainForm()
        {
            InitializeComponent();

            DoubleBuffered = true;

            bird = new Bird(80, 250);
        }

        private void MainForm_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.Clear(Color.SkyBlue);

            bird.Draw(e.Graphics);
        }
    }
}
