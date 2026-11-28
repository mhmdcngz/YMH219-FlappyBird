namespace YMH219_FlappyBird
{
    // Ana pencere. Oyun mantığı Game sınıfında; form sadece Timer, çizim ve klavye olaylarını Game'e iletir.
    public partial class MainForm : Form
    {
        private readonly Game game;

        public MainForm()
        {
            InitializeComponent();

            // Çizimi önce bellekte yapıp ekrana tek seferde basar, titremeyi önler.
            DoubleBuffered = true;

            game = new Game(ClientSize.Width, ClientSize.Height);

            // Oyun döngüsünü başlatır: Designer'da Interval = 20 ms.
            gameTimer.Start();
        }

        // Form yeniden çizilmesi gerektiğinde çalışır (Invalidate ile tetiklenir).
        private void MainForm_Paint(object sender, PaintEventArgs e)
        {
            game.Draw(e.Graphics);
        }

        // Oyun döngüsü: her tick'te önce mantık güncellenir, sonra yeniden çizim istenir.
        private void gameTimer_Tick(object sender, EventArgs e)
        {
            game.Update();
            Invalidate();
        }

        // Space: başlat / zıpla. R: yeni oyun.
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
