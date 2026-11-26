namespace SpeechApp;

internal static class Program
{
    /// <summary>Uygulamanın giriş noktası.</summary>
    [STAThread]
    private static void Main()
    {
        // Beklenmeyen hatalar uygulamayı kapatmak yerine kullanıcıya gösterilir
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => ShowError(e.Exception);
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
        {
            if (e.ExceptionObject is Exception ex)
                ShowError(ex);
        };

        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }

    private static void ShowError(Exception ex)
    {
        MessageBox.Show(
            "Beklenmeyen bir hata oluştu, ancak uygulama çalışmaya devam ediyor.\n\nAyrıntı: " + ex.Message,
            "Speech App – Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
