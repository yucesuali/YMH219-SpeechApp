namespace SpeechApp.Models;

/// <summary>Dinlemeye başlamadan önce yapılan mikrofon kontrolünün sonucu.</summary>
public enum MicrophoneStatus
{
    /// <summary>Mikrofon var ve erişim izni açık.</summary>
    Available,

    /// <summary>Bilgisayarda kayıt aygıtı bulunamadı.</summary>
    NoDevice,

    /// <summary>Windows ayarlarında "Mikrofon erişimi" tamamen kapalı.</summary>
    DeniedForDevice,

    /// <summary>"Uygulamaların mikrofonunuza erişmesine izin verin" kapalı.</summary>
    DeniedForApps,

    /// <summary>"Masaüstü uygulamalarının mikrofonunuza erişmesine izin verin" kapalı.</summary>
    DeniedForDesktopApps
}
