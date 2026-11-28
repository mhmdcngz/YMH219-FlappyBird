namespace YMH219_FlappyBird
{
    internal static class Program
    {
        // Uygulamanın giriş noktası.
        [STAThread]
        static void Main()
        {
            // Yüksek DPI, varsayılan yazı tipi gibi uygulama ayarlarını yapar.
            ApplicationConfiguration.Initialize();

            // Ana pencereyi açar; pencere kapanınca uygulama sonlanır.
            Application.Run(new MainForm());
        }
    }
}
