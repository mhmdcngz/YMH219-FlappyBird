namespace YMH219_FlappyBird
{
    // Oyunun bulunabileceği durumlar. Oyun aynı anda sadece birinde olabilir.
    public enum GameState
    {
        Ready,    // Oyun açıldı ya da yeniden başlatıldı, Space bekleniyor
        Playing,  // Oyun devam ediyor
        GameOver  // Kuş çarptı, R ile yeniden başlatma bekleniyor
    }
}
