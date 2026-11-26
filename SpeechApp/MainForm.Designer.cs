using SpeechApp.UI;

namespace SpeechApp;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    // Genel düzen
    private TableLayoutPanel rootLayout;
    private Label lblTitle;
    private Label lblSubtitle;
    private TableLayoutPanel contentLayout;
    private Label lblFooter;

    // Text-to-Speech paneli
    private CardPanel cardTts;
    private TableLayoutPanel ttsLayout;
    private StatusBadge badgeTts;
    private ComboBox cmbVoice;
    private TrackBar trackRate;
    private Label lblRate;
    private RichTextBox rtbTts;
    private AccentButton btnSpeak;
    private AccentButton btnPause;
    private AccentButton btnStopTts;
    private AccentButton btnClearTts;
    private AccentButton btnSaveTts;
    private Label lblTtsInfo;

    // Speech-to-Text paneli
    private CardPanel cardStt;
    private TableLayoutPanel sttLayout;
    private StatusBadge badgeStt;
    private Label lblRecognizer;
    private LevelMeter levelMeter;
    private Label lblMic;
    private RichTextBox rtbStt;
    private AccentButton btnListen;
    private AccentButton btnStopListen;
    private AccentButton btnClearStt;
    private AccentButton btnSaveStt;
    private Label lblSttInfo;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        SuspendLayout();

        // ---------- Başlık ve alt bilgi ----------
        lblTitle = new Label
        {
            Text = "Speech App",
            Font = AppTheme.TitleFont,
            ForeColor = AppTheme.Text,
            AutoSize = true,
            Margin = new Padding(2, 0, 0, 0)
        };
        lblSubtitle = new Label
        {
            Text = "Yazdığınız metni sesli okutun, mikrofondan konuşmanızı metne dönüştürün.",
            Font = AppTheme.NormalFont,
            ForeColor = AppTheme.TextMuted,
            AutoSize = true,
            Margin = new Padding(4, 0, 0, 10)
        };
        lblFooter = new Label
        {
            Text = "Aktif işlem: yok",
            Font = AppTheme.SmallFont,
            ForeColor = AppTheme.TextMuted,
            AutoSize = true,
            Margin = new Padding(4, 8, 0, 0)
        };

        // ---------- Text-to-Speech paneli ----------
        badgeTts = new StatusBadge { Text = "Hazır", Size = new Size(170, 30), Anchor = AnchorStyles.Right };
        cmbVoice = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            FlatStyle = FlatStyle.Flat,
            BackColor = AppTheme.Input,
            ForeColor = AppTheme.Text,
            Font = AppTheme.NormalFont,
            Anchor = AnchorStyles.Left | AnchorStyles.Right,
            Margin = new Padding(0, 4, 0, 4)
        };
        trackRate = new TrackBar
        {
            Minimum = -10,
            Maximum = 10,
            Value = 0,
            TickFrequency = 2,
            SmallChange = 1,
            LargeChange = 2,
            AutoSize = false,
            Height = 32,
            BackColor = AppTheme.Card,
            Anchor = AnchorStyles.Left | AnchorStyles.Right,
            Margin = new Padding(0, 2, 0, 0)
        };
        lblRate = new Label
        {
            Text = "0 · Normal",
            Font = AppTheme.NormalFont,
            ForeColor = AppTheme.Text,
            AutoSize = false,
            Width = 96,
            TextAlign = ContentAlignment.MiddleRight,
            Anchor = AnchorStyles.Right
        };
        rtbTts = CreateEditor();
        btnSpeak = CreateButton("Oku", AppTheme.Crimson, 92);
        btnPause = CreateButton("Duraklat", AppTheme.Raspberry, 104);
        btnStopTts = CreateButton("Durdur", AppTheme.Plum, 92);
        btnClearTts = CreateButton("Temizle", AppTheme.Purple, 92);
        btnSaveTts = CreateButton("Kaydet (.txt)", AppTheme.Purple, 116);
        lblTtsInfo = CreateInfoLabel();

        var rateRow = new TableLayoutPanel
        {
            ColumnCount = 2,
            RowCount = 1,
            Dock = DockStyle.Fill,
            Margin = new Padding(0)
        };
        rateRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rateRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rateRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        rateRow.Controls.Add(trackRate, 0, 0);
        rateRow.Controls.Add(lblRate, 1, 0);

        ttsLayout = CreateCardLayout();
        ttsLayout.Controls.Add(CreateHeader("Metinden Sese", "Text-to-Speech", badgeTts), 0, 0);
        ttsLayout.SetColumnSpan(ttsLayout.GetControlFromPosition(0, 0)!, 2);
        ttsLayout.Controls.Add(CreateFieldLabel("Ses"), 0, 1);
        ttsLayout.Controls.Add(cmbVoice, 1, 1);
        ttsLayout.Controls.Add(CreateFieldLabel("Hız"), 0, 2);
        ttsLayout.Controls.Add(rateRow, 1, 2);
        AddSpanning(ttsLayout, CreateEditorHost(rtbTts), 3);
        AddSpanning(ttsLayout, CreateButtonRow(btnSpeak, btnPause, btnStopTts, btnClearTts, btnSaveTts), 4);
        AddSpanning(ttsLayout, lblTtsInfo, 5);

        cardTts = new CardPanel { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 8, 0) };
        cardTts.Controls.Add(ttsLayout);

        // ---------- Speech-to-Text paneli ----------
        badgeStt = new StatusBadge { Text = "Hazır", Size = new Size(170, 30), Anchor = AnchorStyles.Right };
        lblRecognizer = new Label
        {
            Text = "-",
            Font = AppTheme.NormalFont,
            ForeColor = AppTheme.Text,
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Margin = new Padding(0)
        };
        levelMeter = new LevelMeter
        {
            Height = 10,
            Anchor = AnchorStyles.Left | AnchorStyles.Right,
            Margin = new Padding(0, 0, 12, 0)
        };
        lblMic = new Label
        {
            Text = "Kontrol edilmedi",
            Font = AppTheme.SmallFont,
            ForeColor = AppTheme.TextMuted,
            AutoSize = true,
            Anchor = AnchorStyles.Right
        };
        rtbStt = CreateEditor();
        btnListen = CreateButton("Dinlemeyi Başlat", AppTheme.Crimson, 148);
        btnStopListen = CreateButton("Durdur", AppTheme.Plum, 92);
        btnClearStt = CreateButton("Temizle", AppTheme.Purple, 92);
        btnSaveStt = CreateButton("Kaydet (.txt)", AppTheme.Purple, 116);
        lblSttInfo = CreateInfoLabel();

        var micRow = new TableLayoutPanel
        {
            ColumnCount = 2,
            RowCount = 1,
            Dock = DockStyle.Fill,
            Margin = new Padding(0)
        };
        micRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        micRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        micRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        micRow.Controls.Add(levelMeter, 0, 0);
        micRow.Controls.Add(lblMic, 1, 0);

        sttLayout = CreateCardLayout();
        sttLayout.Controls.Add(CreateHeader("Sesten Metne", "Speech-to-Text", badgeStt), 0, 0);
        sttLayout.SetColumnSpan(sttLayout.GetControlFromPosition(0, 0)!, 2);
        sttLayout.Controls.Add(CreateFieldLabel("Tanıyıcı"), 0, 1);
        sttLayout.Controls.Add(lblRecognizer, 1, 1);
        sttLayout.Controls.Add(CreateFieldLabel("Mikrofon"), 0, 2);
        sttLayout.Controls.Add(micRow, 1, 2);
        AddSpanning(sttLayout, CreateEditorHost(rtbStt), 3);
        AddSpanning(sttLayout, CreateButtonRow(btnListen, btnStopListen, btnClearStt, btnSaveStt), 4);
        AddSpanning(sttLayout, lblSttInfo, 5);

        cardStt = new CardPanel { Dock = DockStyle.Fill, Margin = new Padding(8, 0, 0, 0) };
        cardStt.Controls.Add(sttLayout);

        // ---------- Yan yana iki panel ----------
        contentLayout = new TableLayoutPanel
        {
            ColumnCount = 2,
            RowCount = 1,
            Dock = DockStyle.Fill,
            Margin = new Padding(0)
        };
        contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        contentLayout.Controls.Add(cardTts, 0, 0);
        contentLayout.Controls.Add(cardStt, 1, 0);

        rootLayout = new TableLayoutPanel
        {
            ColumnCount = 1,
            RowCount = 4,
            Dock = DockStyle.Fill,
            Padding = new Padding(16, 12, 16, 10),
            BackColor = AppTheme.Background
        };
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        rootLayout.Controls.Add(lblTitle, 0, 0);
        rootLayout.Controls.Add(lblSubtitle, 0, 1);
        rootLayout.Controls.Add(contentLayout, 0, 2);
        rootLayout.Controls.Add(lblFooter, 0, 3);

        // ---------- Form ----------
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = AppTheme.Background;
        ForeColor = AppTheme.Text;
        Font = AppTheme.NormalFont;
        ClientSize = new Size(1240, 680);
        MinimumSize = new Size(1220, 600);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Speech App – Metin ⇄ Ses";
        Controls.Add(rootLayout);
        ResumeLayout(false);
        PerformLayout();
    }

    // Kart içi düzen: solda alan adları, sağda kontroller
    private static TableLayoutPanel CreateCardLayout()
    {
        var layout = new TableLayoutPanel
        {
            ColumnCount = 2,
            RowCount = 6,
            Dock = DockStyle.Fill,
            BackColor = AppTheme.Card,
            Margin = new Padding(0)
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 78F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        // Ayar satırları sabit yükseklikte; iki paneldeki metin alanları aynı hizada başlar
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        return layout;
    }

    // Panel başlığı: büyük başlık + İngilizce alt başlık + sağda durum rozeti
    private static TableLayoutPanel CreateHeader(string title, string subtitle, StatusBadge badge)
    {
        var titles = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            AutoSize = true,
            WrapContents = false,
            Margin = new Padding(0)
        };
        titles.Controls.Add(new Label
        {
            Text = title,
            Font = AppTheme.CardTitleFont,
            ForeColor = AppTheme.Text,
            AutoSize = true,
            Margin = new Padding(0)
        });
        titles.Controls.Add(new Label
        {
            Text = subtitle,
            Font = AppTheme.SmallFont,
            ForeColor = AppTheme.TextMuted,
            AutoSize = true,
            Margin = new Padding(1, 0, 0, 0)
        });

        var header = new TableLayoutPanel
        {
            ColumnCount = 2,
            RowCount = 1,
            Dock = DockStyle.Fill,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 10)
        };
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        header.Controls.Add(titles, 0, 0);
        header.Controls.Add(badge, 1, 0);
        return header;
    }

    private static Label CreateFieldLabel(string text) => new()
    {
        Text = text,
        Font = AppTheme.NormalFont,
        ForeColor = AppTheme.TextMuted,
        AutoSize = true,
        Anchor = AnchorStyles.Left,
        Margin = new Padding(0, 6, 8, 6)
    };

    private static Label CreateInfoLabel() => new()
    {
        Text = string.Empty,
        Font = AppTheme.SmallFont,
        ForeColor = AppTheme.TextMuted,
        AutoSize = true,
        Margin = new Padding(2, 8, 0, 0)
    };

    private static RichTextBox CreateEditor() => new()
    {
        BorderStyle = BorderStyle.None,
        BackColor = AppTheme.Input,
        ForeColor = AppTheme.Text,
        Font = AppTheme.EditorFont,
        Dock = DockStyle.Fill,
        DetectUrls = false,
        ScrollBars = RichTextBoxScrollBars.Vertical
    };

    // Metin alanına iç boşluk vermek için çevreleyen panel
    private static Panel CreateEditorHost(RichTextBox editor)
    {
        var host = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = AppTheme.Input,
            Padding = new Padding(12, 10, 6, 10),
            Margin = new Padding(0, 8, 0, 12)
        };
        host.Controls.Add(editor);
        return host;
    }

    private static AccentButton CreateButton(string text, Color accent, int width) => new()
    {
        Text = text,
        Accent = accent,
        Size = new Size(width, 38),
        Margin = new Padding(0, 0, 8, 0)
    };

    private static FlowLayoutPanel CreateButtonRow(params Control[] buttons)
    {
        var row = new FlowLayoutPanel
        {
            AutoSize = true,
            WrapContents = false,
            Dock = DockStyle.Fill,
            Margin = new Padding(0)
        };
        row.Controls.AddRange(buttons);
        return row;
    }

    private static void AddSpanning(TableLayoutPanel layout, Control control, int row)
    {
        layout.Controls.Add(control, 0, row);
        layout.SetColumnSpan(control, 2);
    }
}
