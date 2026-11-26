using SpeechApp.Models;
using Windows.Media.Core;
using Windows.Media.Playback;
using Windows.Media.SpeechSynthesis;
using WinSpeechSynthesizer = Windows.Media.SpeechSynthesis.SpeechSynthesizer;

namespace SpeechApp.Services;

/// <summary>
/// Windows (OneCore) seslerini Windows.Media.SpeechSynthesis ile okuyan motor.
/// Metin önce ses akışına dönüştürülür, sonra MediaPlayer ile çalınır;
/// böylece duraklatma ve devam ettirme desteklenir.
/// </summary>
public sealed class OneCoreTtsEngine : ITextToSpeechEngine
{
    private readonly WinSpeechSynthesizer _synth = new();
    private MediaPlayer? _player;
    private SpeechSynthesisStream? _stream;
    private int _session;

    public SpeechEngineKind Kind => SpeechEngineKind.WindowsOneCore;

    public event EventHandler<SpeakEndedEventArgs>? SpeakEnded;

    /// <summary>Koşula uyan Windows (OneCore) seslerini listeler.</summary>
    public static IReadOnlyList<VoiceOption> GetInstalledVoices(Func<VoiceInformation, bool> filter)
    {
        return WinSpeechSynthesizer.AllVoices
            .Where(filter)
            .Select(v => new VoiceOption(
                v.Id,
                v.DisplayName,
                v.Language,
                v.Gender == VoiceGender.Female ? "Kadın" : "Erkek",
                SpeechEngineKind.WindowsOneCore))
            .ToList();
    }

    public async Task StartAsync(string text, VoiceOption voice, int rate)
    {
        Stop();
        int session = ++_session;

        VoiceInformation info = WinSpeechSynthesizer.AllVoices.FirstOrDefault(v => v.Id == voice.Id)
            ?? throw new SpeechAppException("Ses bulunamadı",
                $"\"{voice.Name}\" sesi bu bilgisayarda bulunamadı.\nListeden başka bir ses seçin.");

        SpeechSynthesisStream stream;
        try
        {
            _synth.Voice = info;
            _synth.Options.SpeakingRate = MapRate(rate);
            stream = await _synth.SynthesizeTextToStreamAsync(text);
        }
        catch (Exception ex)
        {
            throw new SpeechAppException("Ses oluşturulamadı",
                $"\"{voice.Name}\" sesiyle metin sese dönüştürülemedi.\n\nAyrıntı: " + ex.Message, ex);
        }

        // Sentez sürerken Durdur'a basıldıysa akış çalınmaz
        if (session != _session)
        {
            stream.Dispose();
            return;
        }

        try
        {
            var player = new MediaPlayer { AutoPlay = false };
            player.MediaEnded += OnMediaEnded;
            player.MediaFailed += OnMediaFailed;
            player.Source = MediaSource.CreateFromStream(stream, stream.ContentType);
            _stream = stream;
            _player = player;
            player.Play();
        }
        catch (Exception ex)
        {
            Stop();
            stream.Dispose();
            throw new SpeechAppException("Ses aygıtı hatası",
                "Ses çalınamadı. Hoparlör/kulaklığın bağlı ve etkin olduğunu kontrol edin.\n\nAyrıntı: " + ex.Message, ex);
        }
    }

    public void Pause() => _player?.Pause();

    public void Resume() => _player?.Play();

    public void Stop()
    {
        _session++;
        ReleasePlayer();
    }

    private void OnMediaEnded(MediaPlayer sender, object args)
    {
        // Yalnızca o an çalan oynatıcının bildirimi dikkate alınır
        if (!ReferenceEquals(sender, _player))
            return;
        ReleasePlayer();
        SpeakEnded?.Invoke(this, new SpeakEndedEventArgs(null));
    }

    private void OnMediaFailed(MediaPlayer sender, MediaPlayerFailedEventArgs args)
    {
        if (!ReferenceEquals(sender, _player))
            return;
        ReleasePlayer();
        var error = new SpeechAppException("Ses aygıtı hatası",
            "Ses çalınırken hata oluştu. Hoparlör/kulaklığın bağlı ve etkin olduğunu kontrol edin.\n\nAyrıntı: " + args.ErrorMessage);
        SpeakEnded?.Invoke(this, new SpeakEndedEventArgs(error));
    }

    private void ReleasePlayer()
    {
        MediaPlayer? player = _player;
        SpeechSynthesisStream? stream = _stream;
        _player = null;
        _stream = null;

        if (player != null)
        {
            player.MediaEnded -= OnMediaEnded;
            player.MediaFailed -= OnMediaFailed;
            try
            {
                player.Pause();
                player.Dispose();
            }
            catch (Exception)
            {
                // Oynatıcı zaten kapanmış olabilir
            }
        }
        stream?.Dispose();
    }

    /// <summary>
    /// -10…+10 hız değerini OneCore hızına çevirir (0,5 = yarı hız, 1 = normal, 3 = üç kat).
    /// </summary>
    private static double MapRate(int rate)
    {
        rate = Math.Clamp(rate, -10, 10);
        return rate < 0 ? 1.0 + rate * 0.05 : 1.0 + rate * 0.2;
    }

    public void Dispose()
    {
        Stop();
        _synth.Dispose();
    }
}
