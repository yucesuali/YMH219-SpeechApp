using System.Runtime.InteropServices;

namespace SpeechApp.UI;

/// <summary>
/// Pencere başlık çubuğunu, kaydırma çubuklarını ve açılır listeleri koyu temaya uyarlar.
/// Desteklenmeyen Windows sürümlerinde sessizce varsayılan görünüm kalır.
/// </summary>
internal static class WindowThemeHelper
{
    private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

    [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
    private static extern int SetWindowTheme(IntPtr hwnd, string subAppName, string? subIdList);

    /// <summary>Başlık çubuğunu koyu yapar (Windows 10 20H1 ve sonrası).</summary>
    public static void ApplyDarkTitleBar(Form form)
    {
        try
        {
            int enabled = 1;
            DwmSetWindowAttribute(form.Handle, DWMWA_USE_IMMERSIVE_DARK_MODE, ref enabled, sizeof(int));
        }
        catch (Exception ex) when (ex is DllNotFoundException or EntryPointNotFoundException)
        {
            // Eski sistemlerde açık başlık çubuğu kalır
        }
    }

    /// <summary>Kontrolün kaydırma çubuklarını koyu yapar.</summary>
    public static void ApplyDarkScrollBars(Control control) => Apply(control, "DarkMode_Explorer");

    /// <summary>Açılır listeyi (ComboBox) koyu yapar.</summary>
    public static void ApplyDarkComboBox(ComboBox comboBox) => Apply(comboBox, "DarkMode_CFD");

    private static void Apply(Control control, string theme)
    {
        try
        {
            SetWindowTheme(control.Handle, theme, null);
        }
        catch (Exception ex) when (ex is DllNotFoundException or EntryPointNotFoundException)
        {
            // Desteklenmiyorsa varsayılan görünüm kalır
        }
    }
}
