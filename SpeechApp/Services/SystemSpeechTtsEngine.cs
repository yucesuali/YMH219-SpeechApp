using System.Speech.Synthesis;
using SpeechApp.Models;

namespace SpeechApp.Services;

/// <summary>Klasik SAPI seslerini System.Speech.Synthesis ile okuyan motor.</summary>
public sealed class SystemSpeechTtsEngine : ITextToSpeechEngine
{
    private readonly SpeechSynthesizer _synth;
    private Prompt? _currentPrompt;
    private bool _paused;

    public SystemSpeechTtsEngine()
    {
        _synth = new SpeechSynthesizer();
        _synth.SpeakCompleted += OnSpeakCompleted;
    }

    public SpeechEngineKind Kind => SpeechEngineKind.SystemSpeech;

    public event EventHandler<SpeakEndedEventArgs>? SpeakEnded;

    /// <summary>Bilgisayarda kurulu ve etkin SAPI seslerini listeler.</summary>
    public static IReadOnlyList<VoiceOption> GetInstalledVoices()
    {
        using var synth = new SpeechSynthesizer();
        return synth.GetInstalledVoices()
            .Where(v => v.Enabled)
            .Select(v => new VoiceOption(
                v.VoiceInfo.Name,
                v.VoiceInfo.Name.Replace(" Desktop", string.Empty),
                v.VoiceInfo.Culture.Name,
                ToTurkish(v.VoiceInfo.Gender),
                SpeechEngineKind.SystemSpeech))
            .ToList();
    }

    public Task StartAsync(string text, VoiceOption voice, int rate)
    {
        Stop();
        try
        {
            _synth.SetOutputToDefaultAudioDevice();
            _synth.SelectVoice(voice.Id);
            _synth.Rate = Math.Clamp(rate, -10, 10);
            _paused = false;
            _currentPrompt = _synth.SpeakAsync(text);
        }
        catch (ArgumentException ex)
        {
            throw new SpeechAppException("Ses bulunamadı",
                $"\"{voice.Name}\" sesi bu bilgisayarda bulunamadı veya devre dışı.\nListeden başka bir ses seçin.", ex);
        }
        catch (Exception ex) when (ex is InvalidOperationException or System.Runtime.InteropServices.COMException)
        {
            throw new SpeechAppException("Ses aygıtı hatası",
                "Ses çıkış aygıtına erişilemedi. Hoparlör/kulaklığın bağlı ve etkin olduğunu kontrol edin.\n\nAyrıntı: " + ex.Message, ex);
        }
        return Task.CompletedTask;
    }

    public void Pause()
    {
        if (_currentPrompt == null || _paused)
            return;
        _synth.Pause();
        _paused = true;
    }

    public void Resume()
    {
        if (!_paused)
            return;
        _synth.Resume();
        _paused = false;
    }

    public void Stop()
    {
        if (_currentPrompt == null)
            return;

        // Duraklatılmış SAPI okuması iptal edilmeden önce devam ettirilmeli, yoksa iptal beklemede kalır
        if (_paused)
        {
            _synth.Resume();
            _paused = false;
        }
        _currentPrompt = null;
        _synth.SpeakAsyncCancelAll();
    }

    private void OnSpeakCompleted(object? sender, SpeakCompletedEventArgs e)
    {
        // Stop ile iptal edilen veya eski okumalara ait bildirimler yok sayılır
        if (e.Prompt != _currentPrompt || e.Cancelled)
            return;

        _currentPrompt = null;
        _paused = false;
        SpeechAppException? error = e.Error == null
            ? null
            : new SpeechAppException("Okuma hatası", "Metin okunurken bir hata oluştu.\n\nAyrıntı: " + e.Error.Message, e.Error);
        SpeakEnded?.Invoke(this, new SpeakEndedEventArgs(error));
    }

    private static string ToTurkish(VoiceGender gender) => gender switch
    {
        VoiceGender.Female => "Kadın",
        VoiceGender.Male => "Erkek",
        _ => "Belirsiz"
    };

    public void Dispose()
    {
        _synth.SpeakCompleted -= OnSpeakCompleted;
        try
        {
            Stop();
        }
        catch (Exception)
        {
            // Kapanışta motor hatası önemsizdir
        }
        _synth.Dispose();
    }
}
