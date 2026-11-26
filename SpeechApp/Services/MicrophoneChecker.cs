using System.Runtime.InteropServices;
using Microsoft.Win32;
using SpeechApp.Models;

namespace SpeechApp.Services;

/// <summary>
/// Dinlemeye başlamadan önce mikrofonun varlığını ve Windows gizlilik
/// ayarlarındaki mikrofon izinlerini kontrol eder (yalnızca okur, ayar değiştirmez).
/// </summary>
public class MicrophoneChecker
{
    private const string ConsentKey =
        @"Software\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore\microphone";
    private const string PolicyKey = @"SOFTWARE\Policies\Microsoft\Windows\AppPrivacy";

    [DllImport("winmm.dll")]
    private static extern uint waveInGetNumDevs();

    /// <summary>Mikrofon durumunu döndürür.</summary>
    public MicrophoneStatus Check()
    {
        if (GetInputDeviceCount() == 0)
            return MicrophoneStatus.NoDevice;

        // Ayarlar > Gizlilik ve güvenlik > Mikrofon > "Mikrofon erişimi"
        if (IsDenied(Registry.LocalMachine, ConsentKey))
            return MicrophoneStatus.DeniedForDevice;

        // Grup ilkesiyle uygulamaların mikrofon erişimi engellenmiş olabilir (2 = her zaman reddet)
        if (ReadValue(Registry.LocalMachine, PolicyKey, "LetAppsAccessMicrophone") is int policy && policy == 2)
            return MicrophoneStatus.DeniedForApps;

        // "Uygulamaların mikrofonunuza erişmesine izin verin"
        if (IsDenied(Registry.CurrentUser, ConsentKey))
            return MicrophoneStatus.DeniedForApps;

        // "Masaüstü uygulamalarının mikrofonunuza erişmesine izin verin"
        if (IsDenied(Registry.CurrentUser, ConsentKey + @"\NonPackaged"))
            return MicrophoneStatus.DeniedForDesktopApps;

        return MicrophoneStatus.Available;
    }

    /// <summary>Durum için kullanıcıya gösterilecek hata nesnesini oluşturur.</summary>
    public SpeechAppException CreateException(MicrophoneStatus status) => status switch
    {
        MicrophoneStatus.NoDevice => new SpeechAppException("Mikrofon bulunamadı",
            "Bilgisayarda bağlı bir mikrofon (kayıt aygıtı) bulunamadı.\n" +
            "Mikrofonu takıp Windows Ses ayarlarında etkin olduğunu kontrol edin."),
        MicrophoneStatus.DeniedForDevice => new SpeechAppException("Mikrofon izni kapalı",
            "Windows'ta mikrofon erişimi kapalı.\n" +
            "Ayarlar > Gizlilik ve güvenlik > Mikrofon > \"Mikrofon erişimi\" seçeneğini açın."),
        MicrophoneStatus.DeniedForApps => new SpeechAppException("Mikrofon izni kapalı",
            "Uygulamaların mikrofona erişimi kapalı.\n" +
            "Ayarlar > Gizlilik ve güvenlik > Mikrofon > \"Uygulamaların mikrofonunuza erişmesine izin verin\" seçeneğini açın."),
        MicrophoneStatus.DeniedForDesktopApps => new SpeechAppException("Mikrofon izni kapalı",
            "Masaüstü uygulamalarının mikrofona erişimi kapalı.\n" +
            "Ayarlar > Gizlilik ve güvenlik > Mikrofon > \"Masaüstü uygulamalarının mikrofonunuza erişmesine izin verin\" seçeneğini açın."),
        _ => new SpeechAppException("Mikrofon", "Mikrofon kullanılabilir durumda.")
    };

    private static uint GetInputDeviceCount()
    {
        try
        {
            return waveInGetNumDevs();
        }
        catch (Exception ex) when (ex is DllNotFoundException or EntryPointNotFoundException)
        {
            // Aygıt sayısı okunamıyorsa kontrol tanıyıcıya bırakılır
            return 1;
        }
    }

    private static bool IsDenied(RegistryKey root, string path) =>
        ReadValue(root, path, "Value") is string value &&
        value.Equals("Deny", StringComparison.OrdinalIgnoreCase);

    private static object? ReadValue(RegistryKey root, string path, string name)
    {
        try
        {
            using RegistryKey? key = root.OpenSubKey(path, writable: false);
            return key?.GetValue(name);
        }
        catch (Exception ex) when (ex is System.Security.SecurityException or UnauthorizedAccessException or IOException)
        {
            // Okunamayan anahtar "engel yok" kabul edilir
            return null;
        }
    }
}
