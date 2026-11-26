namespace SpeechApp;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(1180, 640);
        MinimumSize = new Size(980, 560);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Speech App – Metin ⇄ Ses";
        ResumeLayout(false);
    }
}
