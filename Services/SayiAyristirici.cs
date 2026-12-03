using System.Globalization;

namespace GorselOdev2.Services;

/// <summary>
/// Kullanıcının Entry'ye yazdığı metni sayıya çevirir.
/// Türkçe (10.000,50) ve İngilizce (10,000.50) yazımların ikisini de kabul eder.
/// </summary>
public static class SayiAyristirici
{
	/// <summary>
	/// Metni double'a çevirmeye çalışır. Başarısızsa false döner (exception fırlatmaz).
	/// </summary>
	public static bool TryParse(string? metin, out double sonuc)
	{
		sonuc = 0;
		if (string.IsNullOrWhiteSpace(metin))
			return false;

		// Boşlukları ve para birimi işaretlerini temizle: "10 000 ₺" -> "10000"
		string temiz = metin.Trim()
			.Replace(" ", "")
			.Replace("₺", "")
			.Replace("TL", "", StringComparison.OrdinalIgnoreCase)
			.Replace("%", "");

		int sonVirgul = temiz.LastIndexOf(',');
		int sonNokta = temiz.LastIndexOf('.');

		if (sonVirgul >= 0 && sonNokta >= 0)
		{
			// İkisi birden varsa sonda olan ondalık ayırıcıdır, diğeri binlik ayırıcıdır.
			if (sonVirgul > sonNokta)
				temiz = temiz.Replace(".", "").Replace(',', '.');   // 10.000,50
			else
				temiz = temiz.Replace(",", "");                     // 10,000.50
		}
		else if (sonVirgul >= 0)
		{
			// Sadece virgül: Türkçe ondalık ayırıcı ("1,39")
			temiz = temiz.Replace(',', '.');
		}
		else if (temiz.Count(c => c == '.') > 1)
		{
			// Birden fazla nokta: binlik ayırıcıdır ("1.000.000")
			temiz = temiz.Replace(".", "");
		}

		return double.TryParse(temiz, NumberStyles.Float, CultureInfo.InvariantCulture, out sonuc)
			&& !double.IsNaN(sonuc) && !double.IsInfinity(sonuc);
	}
}
