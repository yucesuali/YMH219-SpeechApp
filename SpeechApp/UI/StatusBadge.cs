using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace SpeechApp.UI;

/// <summary>
/// Aktif işlemi gösteren renkli hap şeklinde gösterge (ör. "● Okunuyor…").
/// Pulse açıkken nokta yanıp söner.
/// </summary>
public class StatusBadge : Control
{
    private readonly System.Windows.Forms.Timer _pulseTimer = new() { Interval = 500 };
    private Color _badgeColor = AppTheme.StateIdle;
    private bool _pulse;
    private bool _dotVisible = true;

    public StatusBadge()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Font = AppTheme.BadgeFont;
        Size = new Size(150, 30);
        _pulseTimer.Tick += (_, _) =>
        {
            _dotVisible = !_dotVisible;
            Invalidate();
        };
    }

    /// <summary>Göstergenin rengi.</summary>
    [Category("Appearance")]
    public Color BadgeColor
    {
        get => _badgeColor;
        set
        {
            _badgeColor = value;
            Invalidate();
        }
    }

    /// <summary>Noktanın yanıp sönmesi (aktif işlem varken açılır).</summary>
    [Category("Behavior")]
    [DefaultValue(false)]
    public bool Pulse
    {
        get => _pulse;
        set
        {
            _pulse = value;
            _dotVisible = true;
            _pulseTimer.Enabled = value;
            Invalidate();
        }
    }

    /// <summary>Durumu tek seferde ayarlar.</summary>
    public void SetStatus(string text, Color color, bool pulse)
    {
        Text = text;
        BadgeColor = color;
        Pulse = pulse;
    }

    protected override void OnTextChanged(EventArgs e)
    {
        Invalidate();
        base.OnTextChanged(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? AppTheme.Card);

        // Rengin şeffaf tonuyla zemin, tam tonuyla çerçeve
        var bounds = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
        using (GraphicsPath path = GraphicsExtensions.CreateRoundedRectangle(bounds, bounds.Height / 2))
        using (var fill = new SolidBrush(Color.FromArgb(40, _badgeColor)))
        using (var pen = new Pen(Color.FromArgb(170, _badgeColor)))
        {
            g.FillPath(fill, path);
            g.DrawPath(pen, path);
        }

        const int dotSize = 10;
        int dotX = 12;
        int dotY = (Height - dotSize) / 2;
        if (_dotVisible)
        {
            using var dotBrush = new SolidBrush(_badgeColor);
            g.FillEllipse(dotBrush, dotX, dotY, dotSize, dotSize);
        }
        else
        {
            using var dotPen = new Pen(_badgeColor);
            g.DrawEllipse(dotPen, dotX, dotY, dotSize, dotSize);
        }

        var textRect = new Rectangle(dotX + dotSize + 8, 0, Width - dotX - dotSize - 14, Height);
        TextRenderer.DrawText(g, Text, Font, textRect, AppTheme.Lighten(_badgeColor, 0.35f),
            TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _pulseTimer.Dispose();
        base.Dispose(disposing);
    }
}
