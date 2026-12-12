# YMH219-Translator

Nesne Tabanlı Programlama (YMH219) dersi kapsamında geliştirilen, web API'si üzerinden çok dilli metin çevirisi yapan Windows Forms uygulaması.

## Kullanılan Teknolojiler
- C# / .NET 10
- Windows Forms
- HttpClient, async/await, System.Text.Json
- Visual Studio 2026

## Kullanılan API
- MyMemory Translation API (https://api.mymemory.translated.net)
- Ücretsiz ve API anahtarı gerektirmez, bu yüzden depoda gizli bilgi yoktur.
- Sınırlar: tek istekte en fazla 500 karakter, anonim kullanımda günlük kullanım sınırı vardır.

## Kurulum ve Çalıştırma
1. `git clone https://github.com/Aylin-akagndz/YMH219-Translator.git`
2. `YMH219-Translator.slnx` dosyasını Visual Studio ile açın.
3. İnternet bağlantısı olduğundan emin olup yeşil ▶ düğmesi ile çalıştırın.
4. Kaynak ve hedef dili seçin, metni yazıp **Çevir**'e basın.

## Temel Özellikler
- Kaynak ve hedef dil seçimi (8 dil), dilleri tek tuşla değiştirme
- API'ye asenkron istek, çeviri sürerken arayüz donmaz
- Çeviri sonucu arayüzde gösterilir
- Çeviri geçmişi listelenir ve `%AppData%\YMH219-Translator\history.txt` dosyasına kaydedilir
- Ağ kesintisi, zaman aşımı, servis hatası ve bozuk cevapta uygulama kapanmadan anlaşılır mesaj verilir
- Çeviri işi ayrı `TranslationService` sınıfında kapsüllenmiştir

## Sınıf Yapısı
- `TranslationService`: HttpClient ile API çağrısı, JSON çözümleme, hata yönetimi
- `Language`: dil adı ve kodu
- `Form1`: arayüz ve olaylar

## Ekran Görüntüleri
![Çeviri](screenshots/ceviri1.png)
![Ağ hatası](screenshots/ceviri2.png)

## Bilinen Sınırlamalar
- İnternet bağlantısı gerekir.
- Tek seferde en fazla 500 karakter çevrilir, ücretsiz API'nin günlük sınırı dolabilir.
- Çeviri kalitesi servise bağlıdır, otomatik dil algılama yoktur.

## Öğrenci
Aylin Akagündüz — 250541011