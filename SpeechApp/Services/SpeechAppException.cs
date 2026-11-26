namespace SpeechApp.Services;

/// <summary>
/// Kullanıcıya doğrudan gösterilebilecek, anlaşılır mesajlı hata.
/// Servisler teknik hataları bu türe çevirerek arayüze iletir.
/// </summary>
public class SpeechAppException : Exception
{
    public SpeechAppException(string title, string message, Exception? inner = null)
        : base(message, inner)
    {
        Title = title;
    }

    /// <summary>Mesaj kutusu başlığı (ör. "Mikrofon bulunamadı").</summary>
    public string Title { get; }
}
