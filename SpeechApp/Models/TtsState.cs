namespace SpeechApp.Models;

/// <summary>Metin okuma (Text-to-Speech) durumu.</summary>
public enum TtsState
{
    /// <summary>Okuma yok.</summary>
    Idle,

    /// <summary>Ses hazırlanıyor (OneCore sesi sentezleniyor).</summary>
    Preparing,

    /// <summary>Metin okunuyor.</summary>
    Speaking,

    /// <summary>Okuma duraklatıldı.</summary>
    Paused
}
