# 🌐 Pro Translate AI - Çoklu Dil Sözlüğü

Windows Forms ile geliştirilmiş, internet üzerinden gerçek zamanlı çeviri yapabilen modern bir çeviri uygulamasıdır.

## 📋 Özellikler

- **Çoklu Dil Desteği**: Türkçe, İngilizce, Almanca, Fransızca, İspanyolca, İtalyanca, Rusça, Japonca, Çince ve Arapça
- **Gerçek Zamanlı Çeviri**: GTranslate kütüphanesi ile Google/Bing çeviri servisleri
- **Modern Arayüz**: Dark tema, kullanıcı dostu tasarım
- **Dil Değiştirme**: Kaynak ve hedef dilleri tek tıkla yer değiştirebilme
- **Asenkron İşlem**: Arayüz donmadan arka planda çeviri yapabilme

## 🛠️ Teknolojiler

| Teknoloji | Açıklama |
|-----------|----------|
| C# | .NET Windows Forms |
| GTranslate | Online çeviri kütüphanesi |
| Async/Await | Asenkron programlama |

## 🚀 Kurulum

1. Visual Studio'da projeyi açın
2. NuGet üzerinden `GTranslate` paketini yükleyin:
   ```
   Install-Package GTranslate
   ```
3. Projeyi derleyin ve çalıştırın

## 📸 Kullanım

1. Sol taraftan kaynak dili seçin
2. Sağ taraftan hedef dili seçin
3. Çevirmek istediğiniz metni yazın
4. "ÇEVİRİ YAP" butonuna tıklayın
5. Çeviri sonucu sağ panelde görünecektir

## 📁 Proje Yapısı

```
CokluDilSozlugu/
├── Form1.cs          # Ana form ve çeviri mantığı
├── Form1.Designer.cs # Form tasarımcı dosyası
└── Program.cs        # Uygulama giriş noktası
```

## 👨‍💻 Geliştirici

Yazılım Mühendisliği 2. Sınıf - Haftalık Proje
