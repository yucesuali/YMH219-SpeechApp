using System.Globalization;
using System.Speech.Recognition;
using SpeechApp.Models;

namespace SpeechApp.Services;

/// <summary>
/// Mikrofondan gelen konuşmayı System.Speech.Recognition ile metne çevirir.
/// Serbest dikte (DictationGrammar) kullanılır; olaylar arayüz iş parçacığında tetiklenir.
/// </summary>
public sealed class SpeechRecognitionService : IDisposable
{
    /// <summary>Tercih edilen tanıma dili.</summary>
    public const string PreferredCulture = "en-US";

    private readonly SynchronizationContext _uiContext;
    private readonly MicrophoneChecker _microphoneChecker;
    private SpeechRecognitionEngine? _engine;
    private bool _stopRequested;

    // Bu dinlemede mikrofondan belirgin ses geldi mi (sessizlik uyarısını süzmek için)
    private volatile bool _audioHeard;

    // Bu düzeyin üzerindeki ses "mikrofon çalışıyor" kabul edilir
    private const int AudioHeardLevel = 10;

    public SpeechRecognitionService(MicrophoneChecker microphoneChecker)
    {
        _uiContext = SynchronizationContext.Current ?? new SynchronizationContext();
        _microphoneChecker = microphoneChecker;
        Recognizer = FindRecognizer();
    }

    /// <summary>Kullanılacak tanıyıcı; kurulu tanıyıcı yoksa null.</summary>
    public RecognizerInfo? Recognizer { get; }

    /// <summary>Dinleme durumu.</summary>
    public SttState State { get; private set; } = SttState.Idle;

    /// <summary>Durum değiştiğinde tetiklenir.</summary>
    public event EventHandler? StateChanged;

    /// <summary>Bir cümle tanındığında tetiklenir.</summary>
    public event EventHandler<TranscriptLine>? PhraseRecognized;

    /// <summary>Dinleme beklenmedik şekilde hatayla bittiğinde tetiklenir.</summary>
    public event EventHandler<SpeechAppException>? ErrorOccurred;

    /// <summary>Mikrofon ses seviyesi (0–100) değiştiğinde tetiklenir.</summary>
    public event EventHandler<int>? AudioLevelChanged;

    /// <summary>Ses sinyali sorunu (sessiz, çok gürültülü vb.) bildirildiğinde tetiklenir.</summary>
    public event EventHandler<string>? SignalProblem;

    /// <summary>Mikrofonu ve tanıyıcıyı kontrol edip dinlemeye başlar.</summary>
    public async Task StartAsync()
    {
        if (State != SttState.Idle)
            return;

        if (Recognizer == null)
        {
            throw new SpeechAppException("Konuşma tanıyıcı bulunamadı",
                "Bilgisayarda kurulu bir konuşma tanıyıcı (System.Speech) bulunamadı.\n" +
                "Windows Ayarlar > Zaman ve dil > Dil ve bölge bölümünden English (United States) dilini ve " +
                "konuşma tanıma paketini yükleyin.");
        }

        // Dinlemeden önce mikrofon ve izin kontrolü
        MicrophoneStatus status = _microphoneChecker.Check();
        if (status != MicrophoneStatus.Available)
            throw _microphoneChecker.CreateException(status);

        SetState(SttState.Starting);
        try
        {
            // Tanıyıcı ve dikte dilbilgisinin yüklenmesi birkaç saniye sürebilir; arayüz donmasın
            _engine ??= await Task.Run(CreateEngine);
        }
        catch (Exception ex)
        {
            SetState(SttState.Idle);
            throw new SpeechAppException("Konuşma servisine erişilemedi",
                "Konuşma tanıyıcı veya dikte dilbilgisi yüklenemedi.\n\nAyrıntı: " + ex.Message, ex);
        }

        try
        {
            _engine.SetInputToDefaultAudioDevice();
            _stopRequested = false;
            _audioHeard = false;
            _engine.RecognizeAsync(RecognizeMode.Multiple);
            SetState(SttState.Listening);
        }
        catch (InvalidOperationException ex)
        {
            SetState(SttState.Idle);
            throw new SpeechAppException("Mikrofona erişilemedi",
                "Varsayılan kayıt aygıtına (mikrofon) erişilemedi.\n" +
                "Mikrofonun bağlı, etkin ve başka bir uygulama tarafından kilitlenmemiş olduğunu kontrol edin.\n\nAyrıntı: " + ex.Message, ex);
        }
        catch (Exception ex) when (ex is not SpeechAppException)
        {
            SetState(SttState.Idle);
            throw new SpeechAppException("Konuşma servisine erişilemedi",
                "Konuşma tanıma servisi başlatılamadı.\n\nAyrıntı: " + ex.Message, ex);
        }
    }

    /// <summary>Dinlemeyi durdurur.</summary>
    public void Stop()
    {
        if (State != SttState.Listening || _engine == null)
            return;

        _stopRequested = true;
        try
        {
            // RecognizeCompleted olayı gelince durum "Hazır" olur
            _engine.RecognizeAsyncCancel();
        }
        catch (Exception)
        {
            SetState(SttState.Idle);
        }
    }

    private SpeechRecognitionEngine CreateEngine()
    {
        var engine = new SpeechRecognitionEngine(Recognizer!);
        engine.LoadGrammar(new DictationGrammar());
        engine.SpeechRecognized += OnSpeechRecognized;
        engine.RecognizeCompleted += OnRecognizeCompleted;
        engine.AudioLevelUpdated += OnAudioLevelUpdated;
        engine.AudioSignalProblemOccurred += OnAudioSignalProblem;
        return engine;
    }

    // en-US öncelikli, yoksa kurulu ilk tanıyıcı
    private static RecognizerInfo? FindRecognizer()
    {
        try
        {
            var recognizers = SpeechRecognitionEngine.InstalledRecognizers();
            return recognizers.FirstOrDefault(r => r.Culture.Name.Equals(PreferredCulture, StringComparison.OrdinalIgnoreCase))
                   ?? recognizers.FirstOrDefault();
        }
        catch (Exception)
        {
            // Konuşma altyapısı hiç yoksa liste okunamaz
            return null;
        }
    }

    private void OnSpeechRecognized(object? sender, SpeechRecognizedEventArgs e)
    {
        // Eğitimsiz dikte motorunda doğru cümleler bile düşük güvenle gelebildiği için
        // güvene göre eleme yapılmaz; güven skoru satırın yanında gösterilir
        string text = e.Result.Text.Trim();
        if (text.Length == 0)
            return;

        var phrase = new TranscriptLine(text, e.Result.Confidence, DateTime.Now);
        _uiContext.Post(_ => PhraseRecognized?.Invoke(this, phrase), null);
    }

    private void OnRecognizeCompleted(object? sender, RecognizeCompletedEventArgs e)
    {
        bool unexpected = !_stopRequested;
        Exception? error = e.Error;
        _uiContext.Post(_ =>
        {
            SetState(SttState.Idle);
            AudioLevelChanged?.Invoke(this, 0);
            if (error != null)
            {
                ErrorOccurred?.Invoke(this, new SpeechAppException("Dinleme kesildi",
                    "Mikrofon dinlenirken hata oluştu; mikrofon çıkarılmış veya devre dışı bırakılmış olabilir.\n\nAyrıntı: " + error.Message, error));
            }
            else if (unexpected)
            {
                ErrorOccurred?.Invoke(this, new SpeechAppException("Dinleme kesildi",
                    "Mikrofondan ses alınamadığı için dinleme durdu. Mikrofon bağlantısını kontrol edip tekrar deneyin."));
            }
        }, null);
    }

    private void OnAudioLevelUpdated(object? sender, AudioLevelUpdatedEventArgs e)
    {
        int level = e.AudioLevel;
        if (level > AudioHeardLevel)
            _audioHeard = true;
        _uiContext.Post(_ => AudioLevelChanged?.Invoke(this, level), null);
    }

    private void OnAudioSignalProblem(object? sender, AudioSignalProblemOccurredEventArgs e)
    {
        // Cümle aralarındaki sessizlik de NoSignal üretir; ses daha önce geldiyse mikrofon çalışıyordur
        if (e.AudioSignalProblem == AudioSignalProblem.NoSignal && _audioHeard)
            return;

        string message = e.AudioSignalProblem switch
        {
            AudioSignalProblem.NoSignal => "Mikrofondan ses gelmiyor (sessize alınmış olabilir)",
            AudioSignalProblem.TooLoud => "Ses çok yüksek",
            AudioSignalProblem.TooSoft => "Ses çok alçak, biraz daha yüksek konuşun",
            AudioSignalProblem.TooNoisy => "Ortam çok gürültülü",
            AudioSignalProblem.TooFast => "Çok hızlı konuşuluyor",
            AudioSignalProblem.TooSlow => "Çok yavaş konuşuluyor",
            _ => string.Empty
        };
        if (message.Length > 0)
            _uiContext.Post(_ => SignalProblem?.Invoke(this, message), null);
    }

    private void SetState(SttState state)
    {
        if (State == state)
            return;
        State = state;
        StateChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Tanıyıcının arayüzde gösterilecek kısa açıklaması.</summary>
    public string RecognizerDescription => Recognizer == null
        ? "Kurulu tanıyıcı yok"
        : $"{Recognizer.Culture.Name} · {Recognizer.Culture.DisplayName.ToString(CultureInfo.CurrentCulture)}";

    public void Dispose()
    {
        if (_engine == null)
            return;
        _engine.SpeechRecognized -= OnSpeechRecognized;
        _engine.RecognizeCompleted -= OnRecognizeCompleted;
        _engine.AudioLevelUpdated -= OnAudioLevelUpdated;
        _engine.AudioSignalProblemOccurred -= OnAudioSignalProblem;
        try
        {
            _engine.RecognizeAsyncCancel();
        }
        catch (Exception)
        {
            // Kapanışta önemsiz
        }
        _engine.Dispose();
        _engine = null;
    }
}
