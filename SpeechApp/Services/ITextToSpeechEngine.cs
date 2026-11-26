using SpeechApp.Models;

namespace SpeechApp.Services;

/// <summary>Okuma bittiğinde (normal, iptal veya hata) motorun verdiği bilgi.</summary>
public sealed class SpeakEndedEventArgs : EventArgs
{
    public SpeakEndedEventArgs(SpeechAppException? error)
    {
        Error = error;
    }

    /// <summary>Okuma hatayla bittiyse hata; normal bittiyse null.</summary>
    public SpeechAppException? Error { get; }
}

/// <summary>
/// Metin okuyan bir konuşma motoru. System.Speech ve Windows (OneCore)
/// motorları bu arayüzü uygular; servis seçilen sese göre motoru seçer.
/// </summary>
public interface ITextToSpeechEngine : IDisposable
{
    /// <summary>Motorun türü.</summary>
    SpeechEngineKind Kind { get; }

    /// <summary>Okuma kendiliğinden bittiğinde veya hata oluştuğunda tetiklenir (Stop ile durdurmada tetiklenmez).</summary>
    event EventHandler<SpeakEndedEventArgs>? SpeakEnded;

    /// <summary>Metni okumaya başlar; ses çalmaya başladığında görev tamamlanır.</summary>
    Task StartAsync(string text, VoiceOption voice, int rate);

    /// <summary>Okumayı duraklatır.</summary>
    void Pause();

    /// <summary>Duraklatılmış okumayı devam ettirir.</summary>
    void Resume();

    /// <summary>Okumayı tamamen durdurur.</summary>
    void Stop();
}
