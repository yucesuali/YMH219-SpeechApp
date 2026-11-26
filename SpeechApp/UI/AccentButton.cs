using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace SpeechApp.UI;

/// <summary>
/// Kırmızı-mor tonlu, köşeleri yuvarlatılmış buton.
/// Üzerine gelince hafifçe açılır, basılınca koyulaşır.
/// </summary>
public class AccentButton : Button
{
    private const int CornerRadius = 7;

    private bool _hover;
    private bool _pressed;
    private Color _accent = AppTheme.Crimson;

    public AccentButton()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        ForeColor = Color.White;
        Font = AppTheme.ButtonFont;
        Cursor = Cursors.Hand;
    }

    /// <summary>Butonun ana rengi.</summary>
    [Category("Appearance")]
    public Color Accent
    {
        get => _accent;
        set
        {
            _accent = value;
            Invalidate();
        }
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        _hover = true;
        Invalidate();
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _hover = false;
        _pressed = false;
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void OnMouseDown(MouseEventArgs mevent)
    {
        if (mevent.Button == MouseButtons.Left)
        {
            _pressed = true;
            Invalidate();
        }
        base.OnMouseDown(mevent);
    }

    protected override void OnMouseUp(MouseEventArgs mevent)
    {
        _pressed = false;
        Invalidate();
        base.OnMouseUp(mevent);
    }

    protected override void OnEnabledChanged(EventArgs e)
    {
        // Pasif butonda el imleci gösterilmez
        Cursor = Enabled ? Cursors.Hand : Cursors.Default;
        if (!Enabled)
        {
            _hover = false;
            _pressed = false;
        }
        Invalidate();
        base.OnEnabledChanged(e);
    }

    protected override void OnPaint(PaintEventArgs pevent)
    {
        Graphics g = pevent.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? AppTheme.Card);

        Color fill = GetFillColor();
        var bounds = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
        using (GraphicsPath path = GraphicsExtensions.CreateRoundedRectangle(bounds, CornerRadius))
        using (var brush = new SolidBrush(fill))
        using (var pen = new Pen(Enabled ? AppTheme.Lighten(fill, 0.18f) : AppTheme.CardBorder))
        {
            g.FillPath(brush, path);
            g.DrawPath(pen, path);
        }

        // Klavye ile odaklanınca ince bir iç çerçeve
        if (Focused && ShowFocusCues && Enabled)
        {
            var inner = RectangleF.Inflate(bounds, -3, -3);
            using GraphicsPath focusPath = GraphicsExtensions.CreateRoundedRectangle(inner, CornerRadius - 2);
            using var focusPen = new Pen(Color.FromArgb(150, Color.White)) { DashStyle = DashStyle.Dot };
            g.DrawPath(focusPen, focusPath);
        }

        TextRenderer.DrawText(g, Text, Font, ClientRectangle,
            Enabled ? ForeColor : AppTheme.TextDisabled,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
    }

    // Duruma göre (pasif / basılı / üzerinde / normal) dolgu rengi
    private Color GetFillColor()
    {
        if (!Enabled)
            return AppTheme.ButtonDisabled;
        if (_pressed)
            return AppTheme.Darken(_accent, 0.15f);
        if (_hover)
            return AppTheme.Lighten(_accent, 0.15f);
        return _accent;
    }
}
