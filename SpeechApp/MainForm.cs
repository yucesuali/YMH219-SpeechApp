using SpeechApp.Models;
using SpeechApp.Services;
using SpeechApp.UI;

namespace SpeechApp;

/// <summary>
/// Ana pencere: solda Text-to-Speech, sağda Speech-to-Text paneli.
/// Form yalnızca arayüz olaylarını yönetir; asıl iş servis sınıflarındadır.
/// </summary>
public partial class MainForm : Form
{
    private const string SampleText =
        "Merhaba! Bu uygulama yazdığınız metni seçtiğiniz sesle ve hızla okur. " +
        "Sağdaki bölümden ise mikrofona konuşarak sözlerinizi yazıya dönüştürebilirsiniz.";

    private readonly TextFileService _fileService = new();
    private readonly TextToSpeechService _tts;
    private VoiceCatalog? _catalog;

    public MainForm()
    {
        InitializeComponent();

        // Servisler, arayüz senkronizasyon bağlamı kurulduktan sonra oluşturulur
        _tts = new TextToSpeechService();
        _tts.StateChanged += (_, _) => UpdateTtsUi();
        _tts.ErrorOccurred += (_, ex) => ShowError(ex);

        btnSpeak.Click += BtnSpeak_Click;
        btnPause.Click += BtnPause_Click;
        btnStopTts.Click += (_, _) => _tts.Stop();
        btnClearTts.Click += BtnClearTts_Click;
        btnSaveTts.Click += (_, _) => SaveText(rtbTts.Text, "okunan-metin.txt");
        rtbTts.TextChanged += (_, _) => UpdateTtsUi();
        cmbVoice.SelectedIndexChanged += (_, _) => UpdateTtsUi();
        trackRate.ValueChanged += (_, _) => UpdateRateLabel();
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        WindowThemeHelper.ApplyDarkTitleBar(this);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        WindowThemeHelper.ApplyDarkScrollBars(rtbTts);
        WindowThemeHelper.ApplyDarkScrollBars(rtbStt);
        WindowThemeHelper.ApplyDarkComboBox(cmbVoice);

        LoadVoices();
        rtbTts.Text = SampleText;
        UpdateRateLabel();
        UpdateTtsUi();
    }

    // ---------------- Text-to-Speech ----------------

    // Ses listesini doldurur; Microsoft Tolga varsa varsayılan seçilir
    private void LoadVoices()
    {
        try
        {
            _catalog = VoiceCatalog.Load();
        }
        catch (Exception ex)
        {
            _catalog = null;
            ShowError(new SpeechAppException("Sesler yüklenemedi",
                "Bilgisayardaki okuma sesleri listelenemedi.\n\nAyrıntı: " + ex.Message, ex));
            return;
        }

        cmbVoice.Items.Clear();
        foreach (VoiceOption voice in _catalog.Voices)
            cmbVoice.Items.Add(voice);
        if (_catalog.DefaultVoice != null)
            cmbVoice.SelectedItem = _catalog.DefaultVoice;

        if (_catalog.Voices.Count == 0)
            ShowError(new SpeechAppException("Ses bulunamadı", string.Join("\n", _catalog.Warnings)));
    }

    private async void BtnSpeak_Click(object? sender, EventArgs e)
    {
        if (cmbVoice.SelectedItem is not VoiceOption voice)
        {
            ShowError(new SpeechAppException("Ses seçilmedi", "Lütfen listeden bir ses seçin."));
            return;
        }

        try
        {
            await _tts.SpeakAsync(rtbTts.Text, voice, trackRate.Value);
        }
        catch (SpeechAppException ex)
        {
            ShowError(ex);
        }
    }

    private void BtnPause_Click(object? sender, EventArgs e)
    {
        try
        {
            _tts.TogglePause();
        }
        catch (SpeechAppException ex)
        {
            ShowError(ex);
        }
    }

    private void BtnClearTts_Click(object? sender, EventArgs e)
    {
        _tts.Stop();
        rtbTts.Clear();
        rtbTts.Focus();
    }

    private void UpdateRateLabel()
    {
        int rate = trackRate.Value;
        lblRate.Text = rate switch
        {
            0 => "0 · Normal",
            > 0 => $"+{rate} · Hızlı",
            _ => $"{rate} · Yavaş"
        };
    }

    // Okuma durumuna göre rozet, çerçeve ve butonlar güncellenir
    private void UpdateTtsUi()
    {
        TtsState state = _tts.State;
        switch (state)
        {
            case TtsState.Preparing:
                badgeTts.SetStatus("Hazırlanıyor…", AppTheme.StateWaiting, pulse: true);
                cardTts.BorderColor = AppTheme.StateWaiting;
                break;
            case TtsState.Speaking:
                badgeTts.SetStatus("Okunuyor…", AppTheme.StateSpeaking, pulse: true);
                cardTts.BorderColor = AppTheme.StateSpeaking;
                break;
            case TtsState.Paused:
                badgeTts.SetStatus("Duraklatıldı", AppTheme.StateWaiting, pulse: false);
                cardTts.BorderColor = AppTheme.StateWaiting;
                break;
            default:
                badgeTts.SetStatus("Hazır", AppTheme.StateIdle, pulse: false);
                cardTts.BorderColor = AppTheme.CardBorder;
                break;
        }

        bool idle = state == TtsState.Idle;
        bool hasText = rtbTts.TextLength > 0;
        btnSpeak.Enabled = idle && cmbVoice.Items.Count > 0;
        btnPause.Enabled = state is TtsState.Speaking or TtsState.Paused;
        btnPause.Text = state == TtsState.Paused ? "Devam Et" : "Duraklat";
        btnStopTts.Enabled = !idle;
        btnClearTts.Enabled = hasText;
        btnSaveTts.Enabled = hasText;
        // Ses ve hız bir sonraki okumada uygulanır; okuma sırasında kilitlenir
        cmbVoice.Enabled = idle;
        trackRate.Enabled = idle;

        UpdateTtsInfo();
        UpdateFooter();
    }

    private void UpdateTtsInfo()
    {
        var parts = new List<string>();
        if (cmbVoice.SelectedItem is VoiceOption voice)
        {
            string engine = voice.Engine == SpeechEngineKind.WindowsOneCore
                ? "Windows.Media.SpeechSynthesis"
                : "System.Speech";
            parts.Add($"Motor: {engine}");
        }
        parts.Add($"{rtbTts.TextLength} karakter");
        if (_catalog != null && _catalog.Voices.Count > 0)
            parts.AddRange(_catalog.Warnings);
        lblTtsInfo.Text = string.Join("   ·   ", parts);
    }

    // ---------------- Ortak ----------------

    // Alt bilgi çubuğunda aktif işlemler özetlenir
    private void UpdateFooter()
    {
        string ttsText = _tts.State switch
        {
            TtsState.Preparing => "Ses hazırlanıyor",
            TtsState.Speaking => $"Okunuyor ({_tts.CurrentVoice?.Name})",
            TtsState.Paused => $"Okuma duraklatıldı ({_tts.CurrentVoice?.Name})",
            _ => "Okuma yok"
        };
        lblFooter.Text = $"Aktif işlem:  {ttsText}";
    }

    private void SaveText(string text, string defaultFileName)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            MessageBox.Show("Kaydedilecek metin yok.", "Kaydet", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Metni .txt olarak kaydet",
            Filter = "Metin dosyası (*.txt)|*.txt",
            DefaultExt = "txt",
            FileName = defaultFileName,
            OverwritePrompt = true
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            _fileService.Save(dialog.FileName, text);
            MessageBox.Show("Metin kaydedildi:\n" + dialog.FileName, "Kaydet",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (SpeechAppException ex)
        {
            ShowError(ex);
        }
    }

    private void ShowError(SpeechAppException ex)
    {
        MessageBox.Show(this, ex.Message, ex.Title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        try
        {
            _tts.Stop();
            _tts.Dispose();
        }
        catch (Exception)
        {
            // Kapanışta motor hataları yok sayılır
        }
        base.OnFormClosed(e);
    }
}
