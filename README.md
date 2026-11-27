# YMH219 – Speech App (Speech-to-Text ve Text-to-Speech)

Ses ile metin arasında çift yönlü dönüşüm yapan bir Windows Forms uygulamasıdır. Pencere iki panelden oluşur:

- **Solda Text-to-Speech (Metinden Sese):** Kullanıcının yazdığı metin seçilen sesle ve hızla okunur.
  Varsayılan ses Türkçe **Microsoft Tolga**'dır.
- **Sağda Speech-to-Text (Sesten Metne):** Mikrofondan alınan İngilizce (en-US) konuşma metne dönüştürülür ve
  saatiyle birlikte metin alanına eklenir.

Amaç; konuşma API'lerinin kullanımını, olay tabanlı programlamayı, kaynak yönetimini ve hata kontrolünü nesne tabanlı
bir yapı içinde göstermektir.

## Kullanılan Teknolojiler

| Teknoloji | Açıklama |
|---|---|
| C# / .NET 8 | `net8.0-windows10.0.19041.0`, `RollForward=Major` (daha yeni .NET çalışma zamanlarında da açılır) |
| Windows Forms | Form kontrolleri, olaylar, özel çizim (owner-draw) butonlar ve göstergeler |
| **System.Speech** (NuGet, 8.0.0) | `SpeechSynthesizer` ile klasik SAPI sesleri, `SpeechRecognitionEngine` + `DictationGrammar` ile konuşma tanıma |
| Windows.Media.SpeechSynthesis (Windows SDK) | Windows (OneCore) sesleri – Türkçe **Microsoft Tolga** bu API ile okunur |
| Windows.Media.Playback | OneCore sesinden üretilen ses akışını duraklatılabilir şekilde çalan `MediaPlayer` |
| Microsoft.Win32.Registry | Mikrofon gizlilik izinlerinin salt okunur kontrolü |

Tek NuGet paketi **System.Speech**'tir; Windows API'leri .NET SDK'nın Windows hedefiyle gelir.

## Kurulum ve Çalıştırma

Gereksinimler:

- Windows 10 (1809 ve sonrası) veya Windows 11
- [.NET 8 SDK](https://dotnet.microsoft.com/download) (veya daha yeni bir SDK)
- Okuma için en az bir yüklü ses (Türkçe okuma için *Microsoft Tolga*: Ayarlar > Zaman ve dil > Konuşma > Ses ekle)
- Konuşma tanıma için mikrofon ve **English (United States)** konuşma tanıyıcı

```bash
git clone https://github.com/yucesuali/YMH219-SpeechApp.git
cd YMH219-SpeechApp
dotnet run --project SpeechApp
```

Visual Studio ile: `SpeechApp.sln` dosyasını açın ve **F5** ile çalıştırın.

## Uygulamanın Temel Özellikleri

### Text-to-Speech (sol panel)

- **RichTextBox** içindeki metin okunur; açılışta örnek bir Türkçe metin bulunur.
- **Oku / Duraklat–Devam Et / Durdur / Temizle** butonları. Butonlar duruma göre aktif/pasif olur
  (ör. okuma yokken *Duraklat* ve *Durdur* pasif, metin boşken *Temizle* ve *Kaydet* pasif).
- **Ses seçimi:** Türkçe *Microsoft Tolga* Windows.Media.SpeechSynthesis ile listeye eklenir ve varsayılan seçilir;
  diğer sesler (*Microsoft Zira*, *Microsoft David*) System.Speech'ten gelir. Listede her sesin dili, cinsiyeti ve
  motoru görünür; **seçilen sese göre ilgili motor kullanılır**.
- **Hız ayarı:** −10…+10 arası kaydırıcı (System.Speech `Rate`, OneCore'da 0,5×…3× `SpeakingRate`).
- **Kaydet (.txt):** Metin UTF-8 `.txt` dosyasına kaydedilir.

### Speech-to-Text (sağ panel)

- **Dinlemeyi Başlat / Durdur / Temizle** (ve *Kaydet (.txt)*) butonları.
- Dinlemeye başlamadan önce **mikrofon kontrolü** yapılır: kayıt aygıtı var mı, Windows gizlilik ayarlarında
  *Mikrofon erişimi*, *Uygulamaların mikrofona erişmesi* ve *Masaüstü uygulamalarının mikrofona erişmesi* açık mı
  (ayarlar yalnızca okunur, değiştirilmez).
- Tanınan her cümle `[saat] metin  (güven %xx)` biçiminde metin alanına eklenir. Güven skoru düşük olsa da
  sonuç yazılır; kullanıcı skora bakarak sonucun ne kadar güvenilir olduğunu görür.
- Mikrofon **ses seviyesi çubuğu** ve "mikrofondan ses gelmiyor", "ortam çok gürültülü" gibi sinyal uyarıları.

### Aktif işlem göstergesi

- Her panelin sağ üstünde renkli rozet: gri **Hazır**, yeşil ve yanıp sönen **Okunuyor…**, sarı **Duraklatıldı** /
  **Hazırlanıyor…**, kırmızı ve yanıp sönen **Dinleniyor…**.
- İşlem süren panelin çerçevesi aynı renge döner; alt bilgi çubuğunda iki işlemin özeti yazar
  (ör. `Aktif işlem: Okunuyor (Microsoft Tolga) | Dinleme kapalı`).

### Hata yönetimi

Servisler teknik hataları anlaşılır mesajlı `SpeechAppException` türüne çevirir; form bu mesajları gösterir,
uygulama çökmez. Ayrıca `Program.cs` içinde beklenmeyen hatalar için genel yakalayıcı vardır.

| Durum | Kullanıcıya gösterilen |
|---|---|
| Mikrofon takılı değil | "Mikrofon bulunamadı" + mikrofonu takıp etkinleştirme önerisi |
| Mikrofon izni kapalı | "Mikrofon izni kapalı" + Ayarlar'da açılması gereken seçeneğin tam adı |
| Konuşma tanıyıcı yok | "Konuşma tanıyıcı bulunamadı" + en-US konuşma paketinin kurulma yolu |
| Dinleme sırasında mikrofon çıkarıldı | "Dinleme kesildi" |
| Ses çıkış aygıtı hatası | "Ses aygıtı hatası" + hoparlör/kulaklık kontrol önerisi |
| Okunacak metin yok | "Metin yok" |
| Dosya kilitli / salt okunur / klasör yok | "Dosya kaydedilemedi" + nedeni |

### Proje Yapısı

```
YMH219-SpeechApp/
├── SpeechApp.sln
├── SpeechApp/
│   ├── Program.cs                     # Giriş noktası, genel hata yakalama
│   ├── MainForm.cs                    # Arayüz olayları (iş mantığı servislerde)
│   ├── MainForm.Designer.cs           # İki panelli form düzeni
│   ├── Models/
│   │   ├── VoiceOption.cs             # Listedeki ses (ad, dil, cinsiyet, motor)
│   │   ├── SpeechEngineKind.cs        # System.Speech / Windows (OneCore)
│   │   ├── TtsState.cs                # Hazır / Hazırlanıyor / Okunuyor / Duraklatıldı
│   │   ├── SttState.cs                # Hazır / Başlatılıyor / Dinleniyor
│   │   ├── TranscriptLine.cs          # Tanınan cümle + güven + saat
│   │   └── MicrophoneStatus.cs        # Mikrofon kontrol sonucu
│   ├── Services/
│   │   ├── ITextToSpeechEngine.cs     # Okuma motoru arayüzü
│   │   ├── SystemSpeechTtsEngine.cs   # SAPI sesleri (System.Speech)
│   │   ├── OneCoreTtsEngine.cs        # Windows sesleri (Windows.Media.SpeechSynthesis + MediaPlayer)
│   │   ├── VoiceCatalog.cs            # Ses listesi, Tolga varsayılan
│   │   ├── TextToSpeechService.cs     # Motor seçimi ve okuma durum yönetimi
│   │   ├── SpeechRecognitionService.cs # Mikrofon dinleme ve dikte
│   │   ├── MicrophoneChecker.cs       # Aygıt + gizlilik izni kontrolü (salt okunur)
│   │   ├── TextFileService.cs         # .txt kaydetme
│   │   └── SpeechAppException.cs      # Anlaşılır mesajlı hata türü
│   └── UI/
│       ├── AppTheme.cs                # Koyu tema, kırmızı-mor renkler
│       ├── AccentButton.cs            # Hover'da açılan yuvarlak buton
│       ├── StatusBadge.cs             # Yanıp sönen durum rozeti
│       ├── LevelMeter.cs              # Mikrofon seviye çubuğu
│       ├── CardPanel.cs               # Durum rengine bürünen kart paneli
│       ├── GraphicsExtensions.cs      # Yuvarlak köşe çizimi
│       └── WindowThemeHelper.cs       # Koyu başlık çubuğu / kaydırma çubuğu
└── screenshots/
```

### Nasıl Çalışır?

`TextToSpeechService`, seçilen `VoiceOption`'ın motor türüne bakarak `ITextToSpeechEngine` arayüzünü uygulayan iki
motordan birini kullanır:

- **SystemSpeechTtsEngine:** `SpeechSynthesizer.SpeakAsync` ile okur; `Pause`/`Resume` ve `SpeakAsyncCancelAll`
  ile duraklatma ve durdurma yapılır.
- **OneCoreTtsEngine:** `Windows.Media.SpeechSynthesis.SpeechSynthesizer.SynthesizeTextToStreamAsync` ile metni ses
  akışına çevirir ve `MediaPlayer` ile çalar; duraklatma/devam `MediaPlayer.Pause`/`Play` ile yapılır.

Motorlar okuma bittiğinde `SpeakEnded` olayını tetikler; servis bu olayı arayüz iş parçacığına aktarıp durumu
günceller, form da `StateChanged` olayıyla rozeti ve butonları yeniler.

`SpeechRecognitionService`, önce `MicrophoneChecker` ile aygıt ve izinleri kontrol eder; ardından en-US tanıyıcı ile
`SpeechRecognitionEngine` oluşturup `DictationGrammar` yükler ve `RecognizeAsync(RecognizeMode.Multiple)` ile sürekli
dinler. `SpeechRecognized` olayında gelen her sonuç `TranscriptLine` nesnesine dönüştürülüp forma iletilir.

## Ekran Görüntüleri

**1. Microsoft Tolga ile Türkçe metin okunurken – "Okunuyor…" göstergesi**

![Tolga ile okuma](screenshots/screenshot1.png)

**2. Mikrofondan konuşma metne dönüştürüldükten sonra – Speech-to-Text sonucu**

![Konuşma tanıma sonucu](screenshots/screenshot2.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- System.Speech'te Türkçe konuşma tanıyıcı bulunmadığı için Speech-to-Text **yalnızca İngilizce (en-US)** çalışır.
- Microsoft Tolga bir Windows (OneCore) sesidir; System.Speech bu sesi listelemediği için Windows.Media.SpeechSynthesis
  ile ayrıca eklenir. Tolga yüklü değilse listedeki ilk ses kullanılır ve kullanıcı bilgilendirilir.
- OneCore sesinde metin önce tamamen sese dönüştürüldüğü için çok uzun metinlerde okuma kısa bir "Hazırlanıyor…"
  aşamasından sonra başlar.
- Okuma sırasında ses ve hız değiştirilemez; yeni ayarlar bir sonraki okumada uygulanır.
- System.Speech'in serbest dikte motoru eğitim yapılmadan (Denetim Masası > Konuşma Tanıma > "Bilgisayarı sesinizi
  daha iyi anlaması için eğitin") özellikle anadili İngilizce olmayan konuşmacılarda düşük doğrulukla ve düşük güven
  skoruyla çalışır. Doğruluk; mikrofon kalitesine, giriş düzeyine (kırpılma) ve ortam gürültüsüne de bağlıdır.
- Windows'un yeni tanıyıcısı (Windows.Media.SpeechRecognition) denendi; paketlenmemiş masaüstü uygulamasında
  konuşmayı algıladığı halde sonuç döndürmediği için System.Speech kullanıldı.
- Mikrofon izni Windows gizlilik ayarlarından okunur; kurum ilkeleri gibi farklı kısıtlamalar dinleme başlatılırken
  ayrıca hata mesajıyla bildirilir.
- Uygulama yalnızca Windows'ta çalışır.

## Öğrenci

**Muhammed Ali Yücesu – 250541065**

Nesne Tabanlı Programlama (YMH 219) – Ek Uygulama Ödevi 6
