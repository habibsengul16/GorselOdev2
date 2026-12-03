# BSM352 Görsel Programlama – Ödev 2

**Öğrenci:** Habib Seyhan Şengül
**Platform:** .NET 10 MAUI (Android / Windows)

## 🎥 Video Anlatım

▶️ **https://youtu.be/x9tJjG3zkpM**

Soldaki açılır menü (Flyout) ile geçilen 4 sayfalı bir uygulama.

| Sayfa | İçerik | Kullanılan kontroller |
|---|---|---|
| Ana Sayfa | Ad soyad, profil fotoğrafı, kısayollar | `Label`, `Image`, `Button` |
| Kredi Hesaplama | Kredi türü, tutar, faiz, vade → taksit / toplam ödeme / toplam faiz | `Picker`, `Entry`, `RadioButton`, `Slider`, `Button`, `Label` |
| Vücut Kitle İndeksi | Kilo ve boy → anlık VKİ ve kategori | `Slider`, `Entry`, `Label`, `ProgressBar` |
| Renk Seçici | R/G/B → `#RRGGBB`, kopyala, rastgele renk, arka plan rengi | `Slider`, `Label`, `Button`, `Entry` |

## Proje yapısı

```
GorselOdev2/
├── AppShell.xaml              # Flyout menü ve sayfa rotaları
├── Views/                     # 4 sayfa (XAML + code-behind)
├── Services/
│   ├── KrediHesaplayici.cs    # Kredi formülü, KKDF/BSMV oranları
│   ├── VkiHesaplayici.cs      # VKİ formülü ve kategoriler
│   └── SayiAyristirici.cs     # "10.000,50" / "1,39" gibi girişleri sayıya çevirir
└── Resources/Styles/AppStyles.xaml  # Turuncu–siyah tema
```

## Hata yönetimi (validasyon)

- **Kredi:** Tür seçilmemişse, tutar/faiz boşsa, sayı değilse, negatifse veya sınır dışındaysa ilgili alanın altında kırmızı mesaj + uyarı penceresi gösterilir.
- **VKİ:** Kutuya elle yazılan kilo/boy boşsa, sayı değilse veya aralık dışındaysa mesaj gösterilir, slider değişmez.
- **Renk:** Hex kodu `#RRGGBB` biçiminde değilse mesaj gösterilir; pano hatası `try/catch` ile yakalanır.

## Çalıştırma

Visual Studio 2026'da `GorselOdev2.slnx` dosyasını açın, hedef olarak Windows Machine veya bir Android emülatörü seçip çalıştırın.

> Not: Android derleme aracı, klasör yolunda Türkçe karakter (ö, ü, ş…) olduğunda `APT2265` hatası verir.
> Android'de çalıştırmak için projeyi `C:\Projeler\GorselOdev2` gibi Türkçe karakter içermeyen bir klasöre koyun.
