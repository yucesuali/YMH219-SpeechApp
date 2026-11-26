using SpeechApp.Models;

namespace SpeechApp.Services;

/// <summary>
/// Ses seçim listesini hazırlar: Türkçe Windows (OneCore) sesleri (ör. Microsoft Tolga)
/// Windows.Media.SpeechSynthesis'ten, diğer sesler System.Speech'ten alınır.
/// </summary>
public sealed class VoiceCatalog
{
    /// <summary>Varsayılan olarak seçilecek ses.</summary>
    public const string PreferredVoiceName = "Microsoft Tolga";

    private VoiceCatalog(IReadOnlyList<VoiceOption> voices, IReadOnlyList<string> warnings)
    {
        Voices = voices;
        Warnings = warnings;
        DefaultVoice = voices.FirstOrDefault(v => v.Name.Equals(PreferredVoiceName, StringComparison.OrdinalIgnoreCase))
                       ?? voices.FirstOrDefault();
    }

    /// <summary>Listede gösterilecek tüm sesler.</summary>
    public IReadOnlyList<VoiceOption> Voices { get; }

    /// <summary>Varsayılan ses (Tolga yoksa ilk ses, hiç ses yoksa null).</summary>
    public VoiceOption? DefaultVoice { get; }

    /// <summary>Yükleme sırasında oluşan, kullanıcıya bildirilecek uyarılar.</summary>
    public IReadOnlyList<string> Warnings { get; }

    /// <summary>Her iki motordan sesleri okur; bir motor hata verirse diğeriyle devam edilir.</summary>
    public static VoiceCatalog Load()
    {
        var voices = new List<VoiceOption>();
        var warnings = new List<string>();

        try
        {
            voices.AddRange(OneCoreTtsEngine.GetInstalledVoices(
                v => v.Language.StartsWith("tr", StringComparison.OrdinalIgnoreCase)));
        }
        catch (Exception ex)
        {
            warnings.Add("Windows (OneCore) sesleri okunamadı: " + ex.Message);
        }

        try
        {
            voices.AddRange(SystemSpeechTtsEngine.GetInstalledVoices());
        }
        catch (Exception ex)
        {
            warnings.Add("System.Speech sesleri okunamadı: " + ex.Message);
        }

        if (voices.Count == 0)
            warnings.Add("Bilgisayarda kullanılabilir bir okuma sesi bulunamadı. Windows Ayarlar > Zaman ve dil > Konuşma bölümünden ses ekleyebilirsiniz.");
        else if (!voices.Any(v => v.Name.Equals(PreferredVoiceName, StringComparison.OrdinalIgnoreCase)))
            warnings.Add("Türkçe \"Microsoft Tolga\" sesi bulunamadı; listedeki ilk ses kullanılacak.");

        return new VoiceCatalog(voices, warnings);
    }
}
