namespace GorselOdev2.Services;

/// <summary>VKİ sonucu: değer, kategori adı ve kategoriyi temsil eden renk.</summary>
public record VkiSonucu(double Deger, string Kategori, Color Renk);

/// <summary>
/// Vücut Kitle İndeksi hesaplayıcısı (arayüzden bağımsız).
/// VKİ = Kilo / (Boy * Boy)   (boy metre cinsinden)
/// Örnek: 70 kg, 170 cm -> 70 / (1.7 * 1.7) = 24.22
/// </summary>
public static class VkiHesaplayici
{
	public static VkiSonucu Hesapla(double kiloKg, double boyCm)
	{
		double boyM = boyCm / 100.0;              // cm -> m
		double vki = kiloKg / (boyM * boyM);
		var (kategori, renk) = Siniflandir(vki);
		return new VkiSonucu(vki, kategori, renk);
	}

	/// <summary>
	/// Ödevde verilen aralıklara göre kategori:
	///   16'dan küçük     : İleri Düzeyde Zayıf
	///   16 - 16.99       : Orta Düzeyde Zayıf
	///   17 - 18.49       : Hafif Düzeyde Zayıf
	///   18.50 - 24.9     : Normal Kilolu
	///   25 - 29.99       : Hafif Şişman / Fazla Kilolu
	///   30 - 34.99       : 1. Derece Obez
	///   35 - 39.99       : 2. Derece Obez
	///   40 ve üzeri      : 3. Derece Obez / Morbid Obez
	/// </summary>
	public static (string Kategori, Color Renk) Siniflandir(double vki) => vki switch
	{
		< 16    => ("İleri Düzeyde Zayıf",         Color.FromArgb("#1D4ED8")),
		< 17    => ("Orta Düzeyde Zayıf",          Color.FromArgb("#2563EB")),
		< 18.5  => ("Hafif Düzeyde Zayıf",         Color.FromArgb("#0EA5E9")),
		< 25    => ("Normal Kilolu",               Color.FromArgb("#16A34A")),
		< 30    => ("Hafif Şişman / Fazla Kilolu", Color.FromArgb("#EAB308")),
		< 35    => ("1. Derece Obez",              Color.FromArgb("#F97316")),
		< 40    => ("2. Derece Obez",              Color.FromArgb("#EA580C")),
		_       => ("3. Derece Obez / Morbid Obez", Color.FromArgb("#DC2626")),
	};
}
