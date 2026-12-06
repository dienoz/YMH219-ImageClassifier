# YMH 219 - ML.NET ile Görüntü Sınıflandırma (`YMH219-ImageClassifier`)

## 1. Proje Adı ve Kısa Açıklama

**YMH219-ImageClassifier**, **YMH 219 Nesne Tabanlı Programlama** dersi kapsamında **C# (.NET 10 Windows Forms)** ve **Microsoft.ML (ML.NET)** kullanılarak geliştirilmiş bir masaüstü görüntü sınıflandırma uygulamasıdır.

Uygulama, temel geometrik şekil kategorilerinden (`Daire`, `Kare`, `Ucgen`) oluşan yerel bir görüntü veri seti üzerinden ML.NET modelini eğitir (`model.zip`), kaydeder ve kullanıcının seçtiği tekil görüntüleri veya klasördeki tüm görüntüleri sınıflandırarak tahmin edilen kategoriyi ve güven skorlarını arayüzde gösterir.

### Proje Klasör Yapısı

```text
YMH219-ImageClassifier/
  YMH219-ImageClassifier.sln
  .gitignore
  README.md
  screenshots/
  YMH219-ImageClassifier/
    Program.cs
    YMH219-ImageClassifier.csproj
    Forms/
      MainForm.cs
      MainForm.Designer.cs
    Models/
      GoruntuVerisi.cs
      ModelHatasi.cs
      SinifSkoru.cs
      TahminSonucu.cs
      TopluTahminKaydi.cs
    Services/
      GoruntuOzellikCikarici.cs
      GoruntuSiniflandiriciServisi.cs
      OrnekVeriUretici.cs
```

---

## 2. Kullanılan Teknoloji / NuGet Paketleri

- **Programlama Dili ve Çatı:** C# / .NET 10 (`net10.0-windows`) — Windows Forms (`UseWindowsForms: true`)
- **NuGet Paketi:**
  - `Microsoft.ML` (`6.0.0`) — ML.NET veri işleme, çok sınıflı sınıflandırma (`SdcaMaximumEntropy`), model kaydetme/yükleme ve tahmin (`PredictionEngine`)
- **Veri Seti ve Eğitim Ortamı:**
  - **Veri Seti:** Uygulama ilk açılışta `Dataset/` klasörü altında 3 kategori (`Daire`, `Kare`, `Ucgen`) için 25'er adet olmak üzere toplam 75 adet `128x128` piksel sentetik PNG eğitim görüntüsü ve `SampleImages/` klasörü altında 6 adet örnek test görüntüsü oluşturur. (İstenirse farklı kategoriler içeren özel bir klasör seçilerek de model eğitilebilir.)
  - **Özellik Çıkarma:** Görüntüler `32x32` gri tonlamalı piksel yoğunluk vektörüne (`1024` özellik) dönüştürülür.
  - **Eğitim Ortamı:** CPU üzerinde çalışan ML.NET `SdcaMaximumEntropy` çok sınıflı sınıflandırıcı (kategori sayısı: 3).

---

## 3. Kurulum ve Çalıştırma Adımları

### Ön Koşullar
- **İşletim Sistemi:** Windows 10 / Windows 11 (x64)
- **SDK:** .NET 10.0 SDK (veya Visual Studio 2022 / 2026 `.NET Masaüstü Geliştirme` iş yükü)

### Derleme ve Çalıştırma

```powershell
cd YMH219-ImageClassifier
dotnet restore
dotnet build YMH219-ImageClassifier.sln
dotnet run --project .\YMH219-ImageClassifier\YMH219-ImageClassifier.csproj
```

### Kullanım Adımları
1. Uygulama ilk kez açıldığında `Dataset/` ve `SampleImages/` klasörlerini otomatik oluşturur, `model.zip` yoksa modeli eğitip kaydeder; varsa mevcut modeli yükler.
2. **Görüntü Seç** butonuyla bir görsel seçerek `PictureBox` üzerinde görüntüleyebilir, tahmin edilen kategoriyi ve tüm sınıflara ait güven skorlarını inceleyebilirsiniz.
3. **Klasör Toplu Tahmin** butonuyla bir klasördeki tüm görüntüleri toplu şekilde sınıflandırabilir, tablodaki herhangi bir satıra tıklayarak ilgili görüntüyü ekranda açabilirsiniz.
4. **Modeli Eğit** butonuyla alt klasör adları kategori etiketi olan başka bir veri seti klasöründen modeli yeniden eğitebilirsiniz.
5. **Model Yükle (.zip)** butonuyla önceden eğitilmiş bir `.zip` model dosyasını yükleyebilirsiniz.
6. **Sonuçları Kaydet** butonuyla tekil veya toplu tahmin sonuçlarını `.csv` / `.txt` dosyası olarak dışa aktarabilirsiniz.

---

## 4. Uygulamanın Temel Özellikleri

- **ML.NET ile Eğitim ve Tahmin:** `MapValueToKey`, `SdcaMaximumEntropy` ve `MapKeyToValue` adımlarından oluşan ML.NET işlem hattı ile model eğitimi, `model.zip` olarak kaydetme/yükleme ve tahmin alma.
- **Görüntü Önizleme ve Güven Skoru:** Seçilen görüntünün `PictureBox` (`Zoom` modu) ile gösterilmesi, tahmin edilen kategori etiketinin ve tüm sınıfların yüzdelik güven skorlarının (`DataGridView`) listelenmesi.
- **Toplu Tahmin ve Dışa Aktarma:** Klasördeki tüm desteklenen görüntülerin (`.png`, `.jpg`, `.jpeg`, `.bmp`, `.gif`) tek seferde tahmin edilmesi ve sonuçların CSV/TXT olarak kaydedilmesi.
- **Nesne Tabanlı Tasarım ve Hata Yönetimi:** `ModelHatasi` özel istisna sınıfı ile eksik/bozuk görüntü dosyaları, geçersiz model dosyaları ve yetersiz kategori sayısına karşı `try-catch` bloklarıyla kullanıcı dostu Türkçe uyarı mesajları gösterilir.

---

## 5. Ekran Görüntüleri

### Tekil Görüntü Tahmini ve Güven Skorları
![Tekil Görüntü Tahmini](screenshots/tekil-tahmin.png)

### Klasör Toplu Tahmin Görünümü
![Toplu Tahmin Görünümü](screenshots/toplu-tahmin.png)

---

## 6. Bilinen Sınırlamalar / Geliştirme Notları

- Varsayılan eğitim Pipeline'ı `32x32` gri tonlamalı ham piksel vektörleri ve doğrusal `SdcaMaximumEntropy` algoritması kullandığı için karmaşık doğal fotoğraflarda derin öğrenme (CNN) tabanlı modellere göre doğruluğu daha düşüktür.
- Yeni kategori eklemek için `Dataset/` altında yeni bir kategori klasörü oluşturup içine görüntü ekledikten sonra **Modeli Eğit** butonunu kullanmak yeterlidir.

---

## 7. Öğrenci Bilgileri

- **Ad Soyad:** Ozan Diyar Ay
- **Öğrenci Numarası:** 250541062
- **Ders:** YMH 219 Nesne Tabanlı Programlama
