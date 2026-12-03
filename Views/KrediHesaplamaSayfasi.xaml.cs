using System.Globalization;
using GorselOdev2.Services;

namespace GorselOdev2.Views;

/// <summary>
/// Sayfa 2 - Kredi Hesaplama.
/// Kullanıcıdan kredi türü, tutar, faiz oranı ve vadeyi alır; doğrular ve taksiti hesaplar.
/// </summary>
public partial class KrediHesaplamaSayfasi : ContentPage
{
	// Sınır değerler (validasyon için)
	private const double EnAzTutar = 1_000;
	private const double EnFazlaTutar = 100_000_000;
	private const double EnFazlaAylikOran = 20;      // aylık %20 üstü gerçekçi değil

	// Para birimini Türkçe biçimde göstermek için (ör. 1.098,03 ₺)
	private static readonly CultureInfo Turkce = new("tr-TR");

	public KrediHesaplamaSayfasi()
	{
		InitializeComponent();

		// Picker'ı kredi türleriyle doldur (ToString() -> görünen ad)
		KrediTuruPicker.ItemsSource = KrediHesaplayici.KrediTurleri.ToList();
	}

	// ---------------------------------------------------------------
	// Olaylar
	// ---------------------------------------------------------------

	/// <summary>Kredi türü değişince vergi oranlarını bilgi olarak gösterir.</summary>
	private void OnKrediTuruDegisti(object? sender, EventArgs e)
	{
		if (KrediTuruPicker.SelectedItem is KrediTuru tur)
		{
			VergiBilgiEtiketi.Text = $"KKDF: %{tur.Kkdf * 100:0} · BSMV: %{tur.Bsmv * 100:0}";
			VergiBilgiEtiketi.IsVisible = true;
			HatayiGizle(KrediTuruHata);
		}
	}

	/// <summary>Slider'ı tam sayıya yuvarlar ve seçilen vadeyi etikette gösterir.</summary>
	private void OnVadeDegisti(object? sender, ValueChangedEventArgs e)
	{
		// XAML yüklenirken tetiklenirse etiket henüz oluşmamış olabilir
		if (VadeEtiketi is null) return;

		int vade = (int)Math.Round(e.NewValue);
		VadeEtiketi.Text = $"{vade} ay";
	}

	/// <summary>Kullanıcı yazmaya başlayınca o alandaki hata mesajını kaldırır.</summary>
	private void OnGirisDegisti(object? sender, TextChangedEventArgs e)
	{
		if (sender == TutarEntry) HatayiGizle(TutarHata);
		if (sender == FaizEntry) HatayiGizle(FaizHata);
	}

	/// <summary>Hesapla butonu: önce doğrular, sonra hesaplayıp sonucu gösterir.</summary>
	private async void OnHesaplaClicked(object? sender, EventArgs e)
	{
		try
		{
			// 1) Validasyon: hatalı alanların altına mesaj yazılır
			List<string> hatalar = GirisleriDogrula(out KrediTuru? tur, out double tutar, out double aylikOran);

			if (hatalar.Count > 0 || tur is null)
			{
				SonuclariSifirla("Lütfen hatalı alanları düzeltin.");
				await DisplayAlertAsync("Eksik veya hatalı giriş",
					string.Join(Environment.NewLine, hatalar.Select(h => "• " + h)), "Tamam");
				return;
			}

			// 2) Hesaplama
			int vade = (int)Math.Round(VadeSlider.Value);
			KrediSonucu sonuc = KrediHesaplayici.Hesapla(tutar, aylikOran, vade, tur);

			// 3) Sonucu göster
			TaksitEtiketi.Text = ParaBicimi(sonuc.AylikTaksit);
			ToplamEtiketi.Text = ParaBicimi(sonuc.ToplamOdeme);
			FaizToplamEtiketi.Text = ParaBicimi(sonuc.ToplamFaiz);
			SonucBaslik.Text = $"Sonuç · {tur.Ad}";
			SonucAciklama.Text =
				$"{ParaBicimi(tutar)} · {vade} ay · aylık %{aylikOran.ToString("0.##", Turkce)} " +
				$"(vergilerle brüt %{(sonuc.BrutFaiz * 100).ToString("0.####", Turkce)})";
		}
		catch (Exception ex)
		{
			// Beklenmeyen bir hata olursa uygulama kapanmasın
			SonuclariSifirla("Hesaplama yapılamadı.");
			await DisplayAlertAsync("Hata", $"Beklenmeyen bir hata oluştu: {ex.Message}", "Tamam");
		}
	}

	/// <summary>Temizle butonu: tüm girişleri ve sonuçları başlangıç durumuna döndürür.</summary>
	private void OnTemizleClicked(object? sender, EventArgs e)
	{
		KrediTuruPicker.SelectedIndex = -1;
		VergiBilgiEtiketi.IsVisible = false;
		TutarEntry.Text = string.Empty;
		FaizEntry.Text = string.Empty;
		AylikRadio.IsChecked = true;
		VadeSlider.Value = 12;
		HatayiGizle(KrediTuruHata);
		HatayiGizle(TutarHata);
		HatayiGizle(FaizHata);
		SonuclariSifirla("Bilgileri girip Hesapla'ya basın.");
	}

	// ---------------------------------------------------------------
	// Yardımcı metotlar
	// ---------------------------------------------------------------

	/// <summary>
	/// Tüm girişleri kontrol eder. Hatalı alanların altına mesaj yazar ve hata listesini döndürür.
	/// Faiz yıllık girildiyse aylığa çevrilir (formül aylık oran kullanır).
	/// </summary>
	private List<string> GirisleriDogrula(out KrediTuru? tur, out double tutar, out double aylikOran)
	{
		var hatalar = new List<string>();
		tutar = 0;
		aylikOran = 0;

		// Kredi türü seçilmiş mi?
		tur = KrediTuruPicker.SelectedItem as KrediTuru;
		if (tur is null)
			HataEkle(hatalar, KrediTuruHata, "Kredi türü seçmelisiniz.");

		// Tutar: boş mu, sayı mı, aralıkta mı?
		if (string.IsNullOrWhiteSpace(TutarEntry.Text))
			HataEkle(hatalar, TutarHata, "Kredi tutarı boş bırakılamaz.");
		else if (!SayiAyristirici.TryParse(TutarEntry.Text, out tutar))
			HataEkle(hatalar, TutarHata, "Kredi tutarı geçerli bir sayı olmalıdır.");
		else if (tutar < EnAzTutar || tutar > EnFazlaTutar)
			HataEkle(hatalar, TutarHata,
				$"Kredi tutarı {ParaBicimi(EnAzTutar)} ile {ParaBicimi(EnFazlaTutar)} arasında olmalıdır.");

		// Faiz oranı: boş mu, sayı mı, negatif mi, makul mü?
		if (string.IsNullOrWhiteSpace(FaizEntry.Text))
			HataEkle(hatalar, FaizHata, "Faiz oranı boş bırakılamaz.");
		else if (!SayiAyristirici.TryParse(FaizEntry.Text, out double girilenOran))
			HataEkle(hatalar, FaizHata, "Faiz oranı geçerli bir sayı olmalıdır.");
		else if (girilenOran < 0)
			HataEkle(hatalar, FaizHata, "Faiz oranı negatif olamaz.");
		else
		{
			aylikOran = YillikRadio.IsChecked ? girilenOran / 12 : girilenOran;
			if (aylikOran > EnFazlaAylikOran)
				HataEkle(hatalar, FaizHata, $"Aylık faiz oranı en fazla %{EnFazlaAylikOran} olabilir.");
		}

		return hatalar;
	}

	/// <summary>Hata mesajını hem listeye ekler hem de ilgili alanın altında gösterir.</summary>
	private static void HataEkle(List<string> hatalar, Label hataEtiketi, string mesaj)
	{
		hatalar.Add(mesaj);
		hataEtiketi.Text = mesaj;
		hataEtiketi.IsVisible = true;
	}

	private static void HatayiGizle(Label hataEtiketi) => hataEtiketi.IsVisible = false;

	private void SonuclariSifirla(string aciklama)
	{
		TaksitEtiketi.Text = "-";
		ToplamEtiketi.Text = "-";
		FaizToplamEtiketi.Text = "-";
		SonucBaslik.Text = "Sonuç";
		SonucAciklama.Text = aciklama;
	}

	/// <summary>Sayıyı "1.098,03 ₺" biçiminde yazar.</summary>
	private static string ParaBicimi(double deger) => deger.ToString("N2", Turkce) + " ₺";
}
