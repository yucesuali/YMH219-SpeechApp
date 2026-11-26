using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace SpeechApp.UI;

/// <summary>Mikrofon ses seviyesini (0–100) kırmızıdan mora geçişli çubukla gösterir.</summary>
public class LevelMeter : Control
{
    private int _level;

    public LevelMeter()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Size = new Size(200, 10);
    }

    /// <summary>Gösterilen seviye (0–100).</summary>
    [Category("Behavior")]
    [DefaultValue(0)]
    public int Level
    {
        get => _level;
        set
        {
            int clamped = Math.Clamp(value, 0, 100);
            if (clamped == _level)
                return;
            _level = clamped;
            Invalidate();
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? AppTheme.Card);

        var track = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
        float radius = track.Height / 2;
        using (GraphicsPath trackPath = GraphicsExtensions.CreateRoundedRectangle(track, radius))
        using (var trackBrush = new SolidBrush(AppTheme.Input))
        using (var trackPen = new Pen(AppTheme.CardBorder))
        {
            g.FillPath(trackBrush, trackPath);
            g.DrawPath(trackPen, trackPath);
        }

        if (_level <= 0)
            return;

        float width = Math.Max(track.Height, track.Width * _level / 100f);
        var bar = new RectangleF(track.X, track.Y, width, track.Height);
        using GraphicsPath barPath = GraphicsExtensions.CreateRoundedRectangle(bar, radius);
        using var gradient = new LinearGradientBrush(track, AppTheme.Crimson, AppTheme.Purple, LinearGradientMode.Horizontal);
        g.FillPath(gradient, barPath);
    }
}
