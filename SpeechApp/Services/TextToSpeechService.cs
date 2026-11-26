using SpeechApp.Models;

namespace SpeechApp.Services;

/// <summary>
/// Metin okuma işlemlerini yönetir: seçilen sese göre uygun motoru (System.Speech
/// veya Windows OneCore) kullanır, Oku / Duraklat / Devam / Durdur durumlarını tutar.
/// Olaylar her zaman arayüz iş parçacığında tetiklenir.
/// </summary>
public sealed class TextToSpeechService : IDisposable
{
    private readonly SynchronizationContext _uiContext;
    private readonly Dictionary<SpeechEngineKind, ITextToSpeechEngine> _engines = new();
    private ITextToSpeechEngine? _activeEngine;
    private int _session;

    public TextToSpeechService()
    {
        _uiContext = SynchronizationContext.Current ?? new SynchronizationContext();
    }

    /// <summary>Okumanın şu anki durumu.</summary>
    public TtsState State { get; private set; } = TtsState.Idle;

    /// <summary>Okumada kullanılan ses.</summary>
    public VoiceOption? CurrentVoice { get; private set; }

    /// <summary>Durum değiştiğinde tetiklenir.</summary>
    public event EventHandler? StateChanged;

    /// <summary>Okuma sırasında (arka planda) hata oluştuğunda tetiklenir.</summary>
    public event EventHandler<SpeechAppException>? ErrorOccurred;

    /// <summary>Metni seçilen ses ve hızla okumaya başlar.</summary>
    public async Task SpeakAsync(string text, VoiceOption voice, int rate)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new SpeechAppException("Metin yok", "Okunacak bir metin yazın veya yapıştırın.");

        Stop();
        ITextToSpeechEngine engine = GetEngine(voice.Engine);
        int session = ++_session;
        _activeEngine = engine;
        CurrentVoice = voice;

        // OneCore sesinde önce ses akışı hazırlanır
        SetState(voice.Engine == SpeechEngineKind.WindowsOneCore ? TtsState.Preparing : TtsState.Speaking);
        try
        {
            await engine.StartAsync(text, voice, rate);
        }
        catch
        {
            if (session == _session)
            {
                _activeEngine = null;
                SetState(TtsState.Idle);
            }
            throw;
        }

        if (session == _session && State == TtsState.Preparing)
            SetState(TtsState.Speaking);
    }

    /// <summary>Okunuyorsa duraklatır, duraklatılmışsa devam ettirir.</summary>
    public void TogglePause()
    {
        if (_activeEngine == null)
            return;

        try
        {
            if (State == TtsState.Speaking)
            {
                _activeEngine.Pause();
                SetState(TtsState.Paused);
            }
            else if (State == TtsState.Paused)
            {
                _activeEngine.Resume();
                SetState(TtsState.Speaking);
            }
        }
        catch (Exception ex) when (ex is not SpeechAppException)
        {
            throw new SpeechAppException("Okuma hatası", "Okuma duraklatılamadı/devam ettirilemedi.\n\nAyrıntı: " + ex.Message, ex);
        }
    }

    /// <summary>Okumayı durdurur.</summary>
    public void Stop()
    {
        _session++;
        ITextToSpeechEngine? engine = _activeEngine;
        _activeEngine = null;
        try
        {
            engine?.Stop();
        }
        catch (Exception)
        {
            // Durdurma sırasında motor hatası kullanıcıyı etkilemez
        }
        SetState(TtsState.Idle);
    }

    // Motorlar ilk kullanımda oluşturulur ve tekrar kullanılır
    private ITextToSpeechEngine GetEngine(SpeechEngineKind kind)
    {
        if (_engines.TryGetValue(kind, out ITextToSpeechEngine? engine))
            return engine;

        try
        {
            engine = kind == SpeechEngineKind.WindowsOneCore
                ? new OneCoreTtsEngine()
                : new SystemSpeechTtsEngine();
        }
        catch (Exception ex)
        {
            throw new SpeechAppException("Konuşma motoru başlatılamadı",
                "Seçilen sesin konuşma motoru başlatılamadı. Başka bir ses deneyin.\n\nAyrıntı: " + ex.Message, ex);
        }

        engine.SpeakEnded += OnEngineSpeakEnded;
        _engines[kind] = engine;
        return engine;
    }

    // Motor bildirimi arka plan iş parçacığından gelebilir; arayüz iş parçacığına aktarılır
    private void OnEngineSpeakEnded(object? sender, SpeakEndedEventArgs e)
    {
        _uiContext.Post(_ =>
        {
            if (!ReferenceEquals(sender, _activeEngine))
                return;
            _activeEngine = null;
            SetState(TtsState.Idle);
            if (e.Error != null)
                ErrorOccurred?.Invoke(this, e.Error);
        }, null);
    }

    private void SetState(TtsState state)
    {
        if (State == state)
            return;
        State = state;
        StateChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Dispose()
    {
        foreach (ITextToSpeechEngine engine in _engines.Values)
        {
            engine.SpeakEnded -= OnEngineSpeakEnded;
            engine.Dispose();
        }
        _engines.Clear();
    }
}
