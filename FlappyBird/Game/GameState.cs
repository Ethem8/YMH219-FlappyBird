namespace FlappyBird.Game
{
    /// <summary>Oyunun bulunabileceği durumlar.</summary>
    public enum GameState
    {
        /// <summary>Oyun başlamadı, oyuncunun ilk tuşa basması bekleniyor.</summary>
        Ready,

        /// <summary>Oyun akıyor.</summary>
        Playing,

        /// <summary>Oyun duraklatıldı.</summary>
        Paused,

        /// <summary>Kuş çarptı, oyun bitti.</summary>
        GameOver
    }
}
