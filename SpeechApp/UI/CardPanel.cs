using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace SpeechApp.UI;

/// <summary>
/// Köşeleri yuvarlatılmış kart paneli. İlgili bölümde işlem aktifken
/// çerçeve durum rengini alır; böylece hangi panelin çalıştığı uzaktan da görülür.
/// </summary>
public class CardPanel : Panel
{
    private const int CornerRadius = 12;
    private Color _borderColor = AppTheme.CardBorder;

    public CardPanel()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = AppTheme.Card;
        Padding = new Padding(18, 14, 18, 16);
    }

    /// <summary>Çerçeve rengi.</summary>
    [Category("Appearance")]
    public Color BorderColor
    {
        get => _borderColor;
        set
        {
            _borderColor = value;
            Invalidate();
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? AppTheme.Background);

        var bounds = new RectangleF(1f, 1f, Width - 3f, Height - 3f);
        using GraphicsPath path = GraphicsExtensions.CreateRoundedRectangle(bounds, CornerRadius);
        using var brush = new SolidBrush(BackColor);
        using var pen = new Pen(_borderColor, 2f);
        g.FillPath(brush, path);
        g.DrawPath(pen, path);
    }
}
