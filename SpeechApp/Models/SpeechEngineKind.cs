namespace SpeechApp.Models;

/// <summary>Bir sesi seslendiren konuşma motoru.</summary>
public enum SpeechEngineKind
{
    /// <summary>Klasik SAPI sesleri (System.Speech.Synthesis).</summary>
    SystemSpeech,

    /// <summary>Windows (OneCore) sesleri (Windows.Media.SpeechSynthesis).</summary>
    WindowsOneCore
}
