namespace SpeechApp.UI;

/// <summary>Uygulamanın koyu, kırmızı-mor tonlu renkleri ve yazı tipleri.</summary>
internal static class AppTheme
{
    // Zemin ve paneller
    public static readonly Color Background = Color.FromArgb(23, 19, 28);
    public static readonly Color Card = Color.FromArgb(34, 27, 42);
    public static readonly Color CardBorder = Color.FromArgb(58, 46, 71);
    public static readonly Color Input = Color.FromArgb(26, 21, 32);

    // Yazı renkleri
    public static readonly Color Text = Color.FromArgb(236, 230, 242);
    public static readonly Color TextMuted = Color.FromArgb(169, 155, 184);
    public static readonly Color TextDisabled = Color.FromArgb(110, 99, 120);

    // Buton tonları: kırmızıdan mora
    public static readonly Color Crimson = Color.FromArgb(198, 40, 68);
    public static readonly Color Raspberry = Color.FromArgb(168, 35, 110);
    public static readonly Color Plum = Color.FromArgb(126, 44, 143);
    public static readonly Color Purple = Color.FromArgb(91, 58, 158);
    public static readonly Color ButtonDisabled = Color.FromArgb(48, 40, 56);

    // Durum göstergesi renkleri
    public static readonly Color StateIdle = Color.FromArgb(138, 127, 150);
    public static readonly Color StateSpeaking = Color.FromArgb(61, 220, 132);
    public static readonly Color StateWaiting = Color.FromArgb(245, 184, 65);
    public static readonly Color StateListening = Color.FromArgb(255, 77, 109);

    // Yazı tipleri
    public static readonly Font TitleFont = new("Segoe UI Semibold", 15F);
    public static readonly Font CardTitleFont = new("Segoe UI Semibold", 12.5F);
    public static readonly Font NormalFont = new("Segoe UI", 9.75F);
    public static readonly Font SmallFont = new("Segoe UI", 9F);
    public static readonly Font ButtonFont = new("Segoe UI Semibold", 9.75F);
    public static readonly Font BadgeFont = new("Segoe UI Semibold", 9.5F);
    public static readonly Font EditorFont = new("Segoe UI", 11.5F);

    /// <summary>Rengi verilen oranda beyaza yaklaştırır (üzerine gelme efekti için).</summary>
    public static Color Lighten(Color color, float amount) => Color.FromArgb(
        color.A,
        (int)(color.R + (255 - color.R) * amount),
        (int)(color.G + (255 - color.G) * amount),
        (int)(color.B + (255 - color.B) * amount));

    /// <summary>Rengi verilen oranda koyulaştırır (basılı efekti için).</summary>
    public static Color Darken(Color color, float amount) => Color.FromArgb(
        color.A,
        (int)(color.R * (1 - amount)),
        (int)(color.G * (1 - amount)),
        (int)(color.B * (1 - amount)));
}
