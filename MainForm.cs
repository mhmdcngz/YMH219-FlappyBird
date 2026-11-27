namespace YMH219_FlappyBird
{
    public partial class MainForm : Form
    {
        private readonly Game game;

        public MainForm()
        {
            InitializeComponent();
            DoubleBuffered = true;

            game = new Game(ClientSize.Width, ClientSize.Height);
            
            gameTimer.Start();
        }

        private void MainForm_Paint(object sender, PaintEventArgs e)
        {
            game.Draw(e.Graphics);
        }

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            game.Update();
            Invalidate();
        }

        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                game.Flap();
            }
            else if (e.KeyCode == Keys.R)
            {
                game.Restart();
            }
        }
    }
}
