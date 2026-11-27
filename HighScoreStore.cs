namespace YMH219_FlappyBird
{
    public class HighScoreStore
    {
        public string FilePath { get; }

        public HighScoreStore()
        {
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string folder = Path.Combine(appData, "YMH219-FlappyBird");
            FilePath = Path.Combine(folder, "highscore.txt");
        }

        public int Load()
        {
            if (!File.Exists(FilePath))
            {
                return 0;
            }

            try
            {
                string text = File.ReadAllText(FilePath);

                if (int.TryParse(text.Trim(), out int score) && score >= 0)
                {
                    return score;
                }

                return 0;
            }
            catch (IOException)
            {
                return 0;
            }
            catch (UnauthorizedAccessException)
            {
                return 0;
            }
        }

        public bool Save(int score)
        {
            try
            {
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
