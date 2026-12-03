using System.Globalization;
using System.Text.RegularExpressions;

namespace GorselOdev2.Views;

/// <summary>
/// Sayfa 4 - Renk Seçici.
/// R, G, B slider'larından renk oluşturur; sayfa arka planını bu renkle günceller.
/// Renk kodu panoya kopyalanabilir, rastgele renk üretilebilir veya hex kodu elle girilebilir.
/// </summary>
public partial class RenkSeciciSayfasi : ContentPage
{
	// Geçerli hex kodu: # ile başlayan 6 adet onaltılık karakter (ör. #FF8800)
	private static readonly Regex HexDeseni = new("^#?[0-9A-Fa-f]{6}$");

	// XAML yüklenirken slider olayları tetiklenirse (etiketler henüz yokken) işlenmesin
	private bool _hazir;

	public RenkSeciciSayfasi()
	{
		InitializeComponent();
		_hazir = true;

		// Başlangıç rengi: temanın turuncusu
		SliderlariAyarla(249, 115, 22);
	}

	// ---------------------------------------------------------------
	// Olaylar
	// ---------------------------------------------------------------

	/// <summary>Herhangi bir slider değişince rengi yeniden oluşturur.</summary>
	private void OnRenkDegisti(object? sender, ValueChangedEventArgs e)
	{
		if (!_hazir) return;
		RengiGuncelle();
	}

	/// <summary>Kopyala: renk kodunu panoya kopyalar ve kullanıcıya bildirir.</summary>
	private async void OnKopyalaClicked(object? sender, EventArgs e)
	{
		string renkKodu = RenkKoduEtiketi.Text;
		try
		{
			await Clipboard.Default.SetTextAsync(renkKodu);
			await DisplayAlertAsync("Kopyalandı", $"{renkKodu}", "OK");
		}
		catch (Exception ex)
		{
			// Bazı cihazlarda pano erişimi engellenebilir; uygulama çökmesin
			await DisplayAlertAsync("Hata", $"Renk kodu kopyalanamadı: {ex.Message}", "Tamam");
		}
	}

	/// <summary>Rastgele Renk: slider'lara 0–255 arası rastgele değerler atar.</summary>
	private void OnRastgeleClicked(object? sender, EventArgs e)
	{
		SliderlariAyarla(Random.Shared.Next(256), Random.Shared.Next(256), Random.Shared.Next(256));
		HexHata.IsVisible = false;
	}

	/// <summary>Kullanıcı hex kutusuna yazdıkça eski hata mesajını gizler.</summary>
	private void OnHexDegisti(object? sender, TextChangedEventArgs e) => HexHata.IsVisible = false;

	/// <summary>Uygula: girilen hex kodunu doğrular ve slider'lara aktarır.</summary>
	private async void OnUygulaClicked(object? sender, EventArgs e)
	{
		string metin = (HexEntry.Text ?? string.Empty).Trim();

		if (metin.Length == 0)
		{
			HatayiGoster("Lütfen bir renk kodu girin. Örnek: #FF8800");
			return;
		}
		if (!HexDeseni.IsMatch(metin))
		{
			HatayiGoster("Geçersiz kod. #RRGGBB biçiminde 6 haneli (0-9, A-F) olmalıdır.");
			await DisplayAlertAsync("Hatalı renk kodu", $"\"{metin}\" geçerli bir renk kodu değil.\nÖrnek: #FF8800", "Tamam");
			return;
		}

		// "#" işaretini at ve her iki karakteri onaltılık sayıya çevir
		string hex = metin.TrimStart('#');
		int r = int.Parse(hex[..2], NumberStyles.HexNumber);
		int g = int.Parse(hex[2..4], NumberStyles.HexNumber);
		int b = int.Parse(hex[4..6], NumberStyles.HexNumber);

		SliderlariAyarla(r, g, b);
		HexEntry.Text = string.Empty;
	}

	// ---------------------------------------------------------------
	// Yardımcı metotlar
	// ---------------------------------------------------------------

	/// <summary>Üç slider'ı verilen değerlere ayarlar ve rengi günceller.</summary>
	private void SliderlariAyarla(int r, int g, int b)
	{
		KirmiziSlider.Value = r;
		YesilSlider.Value = g;
		MaviSlider.Value = b;
		RengiGuncelle();
	}

	/// <summary>
	/// Slider değerlerinden rengi oluşturur; etiketleri, renk kodunu ve sayfa arka planını günceller.
	/// </summary>
	private void RengiGuncelle()
	{
		// Slider double değer verir; renk bileşenleri 0–255 tam sayı olmalı
		int r = (int)Math.Round(KirmiziSlider.Value);
		int g = (int)Math.Round(YesilSlider.Value);
		int b = (int)Math.Round(MaviSlider.Value);

		// Her slider'ın yanındaki değer etiketleri
		KirmiziEtiketi.Text = r.ToString();
		YesilEtiketi.Text = g.ToString();
		MaviEtiketi.Text = b.ToString();

		// #RRGGBB biçiminde renk kodu (X2 = iki haneli büyük harf onaltılık)
		string renkKodu = $"#{r:X2}{g:X2}{b:X2}";
		RenkKoduEtiketi.Text = renkKodu;
		RgbEtiketi.Text = $"rgb({r}, {g}, {b})";

		// Arka planı ve önizleme kutusunu yeni renge boya
		Color renk = Color.FromRgb(r, g, b);
		BackgroundColor = renk;
		RenkOnizleme.BackgroundColor = renk;
	}

	private void HatayiGoster(string mesaj)
	{
		HexHata.Text = mesaj;
		HexHata.IsVisible = true;
	}
}
