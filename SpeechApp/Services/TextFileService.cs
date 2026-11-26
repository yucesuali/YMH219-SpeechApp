using System.Text;

namespace SpeechApp.Services;

/// <summary>Metin alanlarının içeriğini .txt dosyasına kaydeder.</summary>
public class TextFileService
{
    /// <summary>Metni UTF-8 olarak verilen yola yazar; hataları anlaşılır mesaja çevirir.</summary>
    public void Save(string path, string text)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw new SpeechAppException("Dosya hatası", "Kaydedilecek dosya yolu seçilmedi.");

        try
        {
            // Windows Not Defteri ile uyumlu olması için satır sonları CRLF yapılır
            string content = text.Replace("\r\n", "\n").Replace("\n", Environment.NewLine);
            File.WriteAllText(path, content, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        }
        catch (UnauthorizedAccessException ex)
        {
            throw new SpeechAppException("Dosya kaydedilemedi",
                "Bu konuma yazma izniniz yok veya dosya salt okunur.\nLütfen farklı bir klasör seçin.", ex);
        }
        catch (DirectoryNotFoundException ex)
        {
            throw new SpeechAppException("Dosya kaydedilemedi",
                "Seçilen klasör bulunamadı. Klasör silinmiş veya taşınmış olabilir.", ex);
        }
        catch (PathTooLongException ex)
        {
            throw new SpeechAppException("Dosya kaydedilemedi",
                "Dosya yolu çok uzun. Daha kısa bir klasör veya dosya adı seçin.", ex);
        }
        catch (IOException ex)
        {
            throw new SpeechAppException("Dosya kaydedilemedi",
                "Dosya başka bir program tarafından kullanılıyor olabilir veya disk dolu.\n\nAyrıntı: " + ex.Message, ex);
        }
    }
}
