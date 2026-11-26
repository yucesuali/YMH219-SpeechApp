namespace SpeechApp.Models;

/// <summary>Ses seçim listesindeki tek bir ses.</summary>
public sealed class VoiceOption
{
    public VoiceOption(string id, string name, string culture, string gender, SpeechEngineKind engine)
    {
        Id = id;
        Name = name;
        Culture = culture;
        Gender = gender;
        Engine = engine;
    }

    /// <summary>Motorun sesi bulmak için kullandığı kimlik (SAPI'de ad, OneCore'da token kimliği).</summary>
    public string Id { get; }

    /// <summary>Sesin görünen adı (ör. "Microsoft Tolga").</summary>
    public string Name { get; }

    /// <summary>Dil kodu (ör. "tr-TR").</summary>
    public string Culture { get; }

    /// <summary>Cinsiyet bilgisi (Kadın / Erkek).</summary>
    public string Gender { get; }

    /// <summary>Bu sesi seslendirecek motor.</summary>
    public SpeechEngineKind Engine { get; }

    /// <summary>Listede görünen motor etiketi.</summary>
    public string EngineLabel => Engine == SpeechEngineKind.WindowsOneCore ? "Windows" : "System.Speech";

    // ComboBox bu metni gösterir
    public override string ToString() => $"{Name} ({Culture}, {Gender}) · {EngineLabel}";
}
