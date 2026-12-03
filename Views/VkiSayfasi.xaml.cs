using System.Globalization;
using GorselOdev2.Services;

namespace GorselOdev2.Views;

/// <summary>
/// Sayfa 3 - Vücut Kitle İndeksi.
/// Kilo ve boy Slider ile seçilir (istenirse kutuya elle de yazılabilir);
/// her değişiklikte VKİ anlık olarak yeniden hesaplanır.
/// </summary>
public partial class VkiSayfasi : ContentPage
{
	private static readonly CultureInfo Turkce = new("tr-TR");

	// Slider ile Entry birbirini güncellerken sonsuz döngüye girmemek için bayrak.
	// Başlangıçta true: XAML yüklenirken slider olayları tetiklenirse (diğer kontroller
	// henüz oluşmamışken) işlenmesin.
	private bool _guncelleniyor = true;

	public VkiSayfasi()
	{
		InitializeComponent();
		_guncelleniyor = false;

		// Başlangıç değerlerini kutulara ve etiketlere yaz, ilk VKİ'yi hesapla
		EntryyeYaz(KiloEntry, KiloSlider.Value, "0.0");
		EntryyeYaz(BoyEntry, BoySlider.Value, "0");
		VkiGuncelle();
	}

	// ---------------------------------------------------------------
	// Slider olayları
	// ---------------------------------------------------------------

	/// <summary>Kilo slider'ı değişti: 0,1 kg hassasiyete yuvarla, kutuyu güncelle, VKİ'yi hesapla.</summary>
	private void OnKiloSliderDegisti(object? sender, ValueChangedEventArgs e)
	{
		if (_guncelleniyor) return;
		HatayiGizle(KiloHata);
		EntryyeYaz(KiloEntry, Math.Round(e.NewValue, 1), "0.0");
		VkiGuncelle();
	}

	/// <summary>Boy slider'ı değişti: tam cm'ye yuvarla, kutuyu güncelle, VKİ'yi hesapla.</summary>
	private void OnBoySliderDegisti(object? sender, ValueChangedEventArgs e)
	{
		if (_guncelleniyor) return;
		HatayiGizle(BoyHata);
		EntryyeYaz(BoyEntry, Math.Round(e.NewValue), "0");
		VkiGuncelle();
	}

	// ---------------------------------------------------------------
	// Entry olayları (elle giriş + validasyon)
	// ---------------------------------------------------------------

	private void OnKiloEntryDegisti(object? sender, TextChangedEventArgs e) =>
		ElleGirisiUygula(KiloEntry, KiloSlider, KiloHata, "Kilo", "kg");

	private void OnBoyEntryDegisti(object? sender, TextChangedEventArgs e) =>
		ElleGirisiUygula(BoyEntry, BoySlider, BoyHata, "Boy", "cm");

	/// <summary>
	/// Kutuya yazılan değeri doğrular. Geçerliyse slider'ı o değere taşır ve VKİ'yi hesaplar;
	/// geçersizse alanın altında hata mesajı gösterir ve slider'a dokunmaz.
	/// </summary>
	private void ElleGirisiUygula(Entry kutu, Slider slider, Label hataEtiketi, string alanAdi, string birim)
	{
		if (_guncelleniyor) return;   // değişiklik slider'dan geldiyse tekrar işleme

		string aralik = $"{slider.Minimum:0} – {slider.Maximum:0} {birim}";

		if (string.IsNullOrWhiteSpace(kutu.Text))
		{
			HatayiGoster(hataEtiketi, $"{alanAdi} boş bırakılamaz.");
			return;
		}
		if (!SayiAyristirici.TryParse(kutu.Text, out double deger))
		{
			HatayiGoster(hataEtiketi, $"{alanAdi} geçerli bir sayı olmalıdır.");
			return;
		}
		if (deger < slider.Minimum || deger > slider.Maximum)
		{
			HatayiGoster(hataEtiketi, $"{alanAdi} {aralik} arasında olmalıdır.");
			return;
		}

		// Geçerli değer: slider'ı güncelle (bayrak sayesinde kutu yeniden yazılmaz)
		HatayiGizle(hataEtiketi);
		_guncelleniyor = true;
		slider.Value = deger;
		_guncelleniyor = false;
		VkiGuncelle();
	}

	// ---------------------------------------------------------------
	// Hesaplama ve gösterim
	// ---------------------------------------------------------------

	/// <summary>Slider değerlerinden VKİ'yi hesaplar ve sonucu ekranda gösterir.</summary>
	private void VkiGuncelle()
	{
		double kilo = Math.Round(KiloSlider.Value, 1);
		double boy = Math.Round(BoySlider.Value);

		// Seçilen değerleri etiketlerde göster
		KiloEtiketi.Text = $"Seçilen kilo: {kilo.ToString("0.0", Turkce)} kg";
		BoyEtiketi.Text = $"Seçilen boy: {boy.ToString("0", Turkce)} cm ({(boy / 100).ToString("0.00", Turkce)} m)";

		VkiSonucu sonuc = VkiHesaplayici.Hesapla(kilo, boy);

		VkiDegerEtiketi.Text = sonuc.Deger.ToString("0.00", Turkce);
		KategoriEtiketi.Text = sonuc.Kategori;
		KategoriRozeti.BackgroundColor = sonuc.Renk;

		// Ölçek çubuğu: 10–45 aralığını 0–1'e dönüştür
		VkiOlcek.Progress = Math.Clamp((sonuc.Deger - 10) / 35.0, 0, 1);
		VkiOlcek.ProgressColor = sonuc.Renk;
	}

	/// <summary>Slider'dan gelen değeri kutuya yazar (TextChanged'ın tekrar işlemesini engeller).</summary>
	private void EntryyeYaz(Entry kutu, double deger, string bicim)
	{
		_guncelleniyor = true;
		kutu.Text = deger.ToString(bicim, Turkce);
		_guncelleniyor = false;
	}

	private static void HatayiGoster(Label etiket, string mesaj)
	{
		etiket.Text = mesaj;
		etiket.IsVisible = true;
	}

	private static void HatayiGizle(Label etiket) => etiket.IsVisible = false;
}
