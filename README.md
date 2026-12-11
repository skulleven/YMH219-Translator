# Translator

Translator, MyMemory API kullanarak belirlenen diller arasında metin çevirisi yapan bir Windows Forms masaüstü uygulamasıdır.

## Kullanılan Teknoloji ve NuGet Paketleri

- .NET 10.0 (Windows Forms), `HttpClient` ve `System.Text.Json` kullanılarak geliştirilmiştir; harici NuGet paketi bulunmamaktadır.

## Kurulum ve Çalıştırma Adımları

1. Projeyi bilgisayarınıza indirin veya klonlayın.
2. `Translator.slnx` dosyasını Visual Studio ile açın.
3. Projeyi derleyip çalıştırın (`F5`) veya proje dizininde `dotnet restore` ve ardından `dotnet run` komutlarını kullanın.

## Uygulamanın Temel Özellikleri

- Almanca, Fransızca, İngilizce, İtalyanca, Lehçe ve Türkçe dilleri arasında çeviri desteği
- Kaynak ve hedef dil seçimi ile asenkron metin çevirisi
- Eksik dil seçimi veya boş metin girişlerinde kullanıcı uyarıları
- API bağlantı hatalarında bilgilendirici hata mesajı gösterimi

## Ekran Görüntüleri
<img width="789" height="473" alt="image" src="https://github.com/user-attachments/assets/9edf538f-4326-4365-869e-bd71056ebfa4" />
<img width="792" height="464" alt="image" src="https://github.com/user-attachments/assets/24438bf3-5479-4bfa-84e2-272a5720f4ad" />


## Bilinen Sınırlamalar ve Geliştirme Notları

- Çeviri işlemi için aktif internet bağlantısı ve MyMemory API erişimi gereklidir.
- MyMemory API'nin ücretsiz kullanım limitleri geçerlidir.
- Uygulama yalnızca sabit olarak tanımlanan 6 dil arasında çeviri yapmaktadır.

## Öğrenci Bilgileri

- Adı-Soyadı: Melik Buğra Kara
- Öğrenci Numarası: 250541110

