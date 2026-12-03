namespace GorselOdev2.Services;

/// <summary>
/// Bir kredi türünün adı ve vergi oranları (KKDF, BSMV).
/// Oranlar ondalık olarak tutulur: %15 -> 0.15
/// </summary>
public record KrediTuru(string Ad, double Kkdf, double Bsmv)
{
	// Picker'da görünen metin
	public override string ToString() => Ad;
}

/// <summary>Hesaplama sonucu.</summary>
public record KrediSonucu(double AylikTaksit, double ToplamOdeme, double ToplamFaiz, double BrutFaiz);

/// <summary>
/// Kredi hesaplamalarını yapan sınıf (arayüzden bağımsız).
/// </summary>
public static class KrediHesaplayici
{
	/// <summary>
	/// Ödevde verilen kredi türleri ve vergi oranları:
	/// İhtiyaç: KKDF %15 BSMV %10 · Konut: 0 / 0 · Taşıt: %15 / %5 · Ticari: 0 / %5
	/// </summary>
	public static readonly IReadOnlyList<KrediTuru> KrediTurleri =
	[
		new("İhtiyaç Kredisi", 0.15, 0.10),
		new("Taşıt Kredisi",   0.15, 0.05),
		new("Konut Kredisi",   0.00, 0.00),
		new("Ticari Kredi",    0.00, 0.05),
	];

	/// <summary>
	/// Ödevdeki formüle göre krediyi hesaplar.
	///   brutFaiz = (Oran + Oran*BSMV + Oran*KKDF) / 100
	///   taksit   = ((1+brutFaiz)^Vade * brutFaiz) / ((1+brutFaiz)^Vade - 1) * Tutar
	///   toplam   = taksit * Vade
	/// </summary>
	/// <param name="tutar">Anapara (TL)</param>
	/// <param name="aylikOranYuzde">Aylık faiz oranı, yüzde olarak (ör. 1.39)</param>
	/// <param name="vadeAy">Vade (ay sayısı)</param>
	/// <param name="tur">Kredi türü (vergi oranları için)</param>
	public static KrediSonucu Hesapla(double tutar, double aylikOranYuzde, int vadeAy, KrediTuru tur)
	{
		double oran = aylikOranYuzde;
		double brutFaiz = (oran + (oran * tur.Bsmv) + (oran * tur.Kkdf)) / 100;

		double taksit;
		if (brutFaiz == 0)
		{
			// Faiz 0 ise formülde 0/0 oluşur; bu durumda anapara vadeye eşit bölünür.
			taksit = tutar / vadeAy;
		}
		else
		{
			double carpan = Math.Pow(1 + brutFaiz, vadeAy);
			taksit = (carpan * brutFaiz) / (carpan - 1) * tutar;
		}

		double toplam = taksit * vadeAy;
		return new KrediSonucu(taksit, toplam, toplam - tutar, brutFaiz);
	}
}
