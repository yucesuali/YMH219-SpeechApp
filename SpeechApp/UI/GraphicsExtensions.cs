using System.Drawing.Drawing2D;

namespace SpeechApp.UI;

/// <summary>Özel çizim kontrollerinin ortak çizim yardımcıları.</summary>
internal static class GraphicsExtensions
{
    /// <summary>Köşeleri yuvarlatılmış dikdörtgen yolu oluşturur.</summary>
    public static GraphicsPath CreateRoundedRectangle(RectangleF r, float radius)
    {
        float d = Math.Min(radius * 2, Math.Min(r.Width, r.Height));
        var path = new GraphicsPath();
        if (d <= 0)
        {
            path.AddRectangle(r);
            return path;
        }
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}
