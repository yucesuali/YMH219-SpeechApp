namespace SpeechApp.Models;

/// <summary>Mikrofondan tanınan tek bir cümle.</summary>
public sealed class RecognizedPhrase
{
    public RecognizedPhrase(string text, float confidence, DateTime time)
    {
        Text = text;
        Confidence = confidence;
        Time = time;
    }

    /// <summary>Tanınan metin.</summary>
    public string Text { get; }

    /// <summary>Tanıyıcının güven skoru (0–1).</summary>
    public float Confidence { get; }

    /// <summary>Tanınma zamanı.</summary>
    public DateTime Time { get; }

    /// <summary>Metin alanına eklenen satır: "[saat] metin".</summary>
    public string ToDisplayLine() => $"[{Time:HH:mm:ss}] {Text}";
}
