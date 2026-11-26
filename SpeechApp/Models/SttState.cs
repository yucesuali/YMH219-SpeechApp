namespace SpeechApp.Models;

/// <summary>Konuşma tanıma (Speech-to-Text) durumu.</summary>
public enum SttState
{
    /// <summary>Dinleme yok.</summary>
    Idle,

    /// <summary>Tanıyıcı ve mikrofon hazırlanıyor.</summary>
    Starting,

    /// <summary>Mikrofon dinleniyor.</summary>
    Listening
}
