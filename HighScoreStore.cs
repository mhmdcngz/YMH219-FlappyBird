namespace YMH219_FlappyBird
{
    // En yüksek skoru bir metin dosyasında saklar. Dosya hataları oyunu çökertmez.
    public class HighScoreStore
    {
        // Dosyanın tam yolu: %AppData%\YMH219-FlappyBird\highscore.txt
        public string FilePath { get; }

        public HighScoreStore()
        {
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string folder = Path.Combine(appData, "YMH219-FlappyBird");
            FilePath = Path.Combine(folder, "highscore.txt");
        }

        // Kayıtlı en yüksek skoru okur. Dosya yoksa, bozuksa ya da okunamıyorsa 0 döner.
        public int Load()
        {
            // İlk açılışta dosya yoktur, bu bir hata değil.
            if (!File.Exists(FilePath))
            {
                return 0;
            }

            try
            {
                string text = File.ReadAllText(FilePath);

                // TryParse çevrilemeyen yazıda hata fırlatmaz, false döner. Negatif skor da geçersiz sayılır.
                if (int.TryParse(text.Trim(), out int score) && score >= 0)
                {
                    return score;
                }

                return 0;
            }
            catch (IOException)
            {
                // Dosya kilitli ya da okunamıyor.
                return 0;
            }
            catch (UnauthorizedAccessException)
            {
                // Okuma izni yok.
                return 0;
            }
        }

        // Skoru dosyaya yazar. Başarılıysa true, başarısızsa false döner.
        public bool Save(int score)
        {
            try
            {
                // Klasör yoksa oluşturulur. Varsa CreateDirectory bir şey yapmaz.
                string folder = Path.GetDirectoryName(FilePath)!;
                Directory.CreateDirectory(folder);
                File.WriteAllText(FilePath, score.ToString());
                return true;
            }
            catch (IOException)
            {
                return false;
            }
            catch (UnauthorizedAccessException)
            {
                return false;
            }
        }
    }
}
