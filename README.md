# Çoklu Dil Çeviri Uygulaması

## 📜 Hakkında

CokluDilCeviri uygulaması, kullanıcıdan alınan metni belirlenen kaynak dilden hedef dile çevirmek üzere tasarlanmıştır. Bu proje, harici bir çeviri hizmeti (örneğin Google Translate API, Microsoft Translator API vb.) ile entegrasyonu göstermektedir.

## 🚀 Özellikler

- **Çoklu Dil Desteği**: Türkçe, İngilizce, Almanca, Fransızca, İspanyolca, İtalyanca, Rusça, Japonca, Çince ve Arapça dilleri arasında çeviri yapabilme
- **Kullanıcı Dostu Arayüz**: Windows Forms ile geliştirilmiş modern ve basit kullanıcı arayüzü
- **API Entegrasyonu Hazır**: Google Translate API ve Microsoft Translator API entegrasyonu için hazır kod yapısı

## 📋 Gereksinimler

- .NET 8.0 SDK veya üzeri
- Visual Studio 2022 veya üzeri (Windows Forms geliştirme için)
- Windows işletim sistemi

## 🔧 Kurulum

1. Projeyi klonlayın veya indirin:
   ```bash
   cd CokluDilCeviri
   ```

2. Projeyi Visual Studio'da açın:
   - Visual Studio'yu başlatın
   - `File > Open > Project/Solution` menüsünden `CokluDilCeviri.csproj` dosyasını seçin

3. NuGet paketlerini yükleyin:
   ```bash
   dotnet restore
   ```

4. Projeyi derleyin:
   ```bash
   dotnet build
   ```

5. Uygulamayı çalıştırın:
   ```bash
   dotnet run
   ```
   veya Visual Studio'da `F5` tuşuna basın.

## 🔑 API Entegrasyonu

Uygulama şu anda demo modunda çalışmaktadır. Gerçek çeviri yapabilmek için bir çeviri API'si entegrasyonu gereklidir.

### Google Translate API Entegrasyonu

1. [Google Cloud Console](https://console.cloud.google.com/) üzerinden bir proje oluşturun
2. Cloud Translation API'yi etkinleştirin
3. API anahtarınızı alın
4. `CeviriServisi.cs` dosyasındaki `apiKey` değişkenine anahtarınızı ekleyin
5. `CevirAsync` metodunda `GoogleTranslateAsync` metodunu çağırın

### Microsoft Translator API Entegrasyonu

1. [Azure Portal](https://portal.azure.com/) üzerinden bir Translator kaynağı oluşturun
2. API anahtarınızı ve bölgenizi alın
3. `CeviriServisi.cs` dosyasındaki `apiKey` değişkenine anahtarınızı ekleyin
4. `MicrosoftTranslateAsync` metodundaki bölge bilgisini güncelleyin
5. `CevirAsync` metodunda `MicrosoftTranslateAsync` metodunu çağırın

## 📁 Proje Yapısı

```
CokluDilCeviri/
├── Program.cs                 # Uygulamanın giriş noktası
├── MainForm.cs                # Ana form ve kullanıcı arayüzü
├── CeviriServisi.cs          # Çeviri işlemlerini yöneten servis sınıfı
├── CokluDilCeviri.csproj      # Proje dosyası
└── README.md                  # Bu dosya
```

## 🎯 Kullanım

1. Uygulamayı başlatın
2. Çevrilecek metni "Kaynak Metin" alanına girin
3. Kaynak dili seçin
4. Hedef dili seçin
5. "Çevir" butonuna tıklayın
6. Çeviri sonucu "Çeviri Sonucu" alanında görüntülenecektir

## 🔄 Geliştirme Notları

- Uygulama şu anda simülasyon modunda çalışmaktadır
- Gerçek API entegrasyonu için `CeviriServisi.cs` dosyasındaki ilgili metodları aktif hale getirin
- API anahtarlarını güvenli bir şekilde saklamak için `appsettings.json` veya environment variables kullanabilirsiniz
- Hata yönetimi ve kullanıcı geri bildirimleri mevcuttur

## 📝 Lisans

Bu proje eğitim amaçlı geliştirilmiştir.

## 👨‍💻 Geliştirici

Bu proje Visual Studio ve C# kullanılarak geliştirilmiştir.
