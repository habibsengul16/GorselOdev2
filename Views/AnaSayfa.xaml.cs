namespace GorselOdev2.Views;

/// <summary>
/// Sayfa 1 - Ana Sayfa: öğrencinin adı, fotoğrafı ve diğer sayfalara kısayollar.
/// </summary>
public partial class AnaSayfa : ContentPage
{
	public AnaSayfa()
	{
		InitializeComponent();
	}

	// Kısayol butonları: Shell rotası ("//rota") ile ilgili sayfaya geçer.
	// Rotalar AppShell.xaml içindeki FlyoutItem Route değerleriyle aynıdır.
	private async void OnKrediClicked(object? sender, EventArgs e) => await SayfayaGit("//kredi");
	private async void OnVkiClicked(object? sender, EventArgs e) => await SayfayaGit("//vki");
	private async void OnRenkClicked(object? sender, EventArgs e) => await SayfayaGit("//renk");

	/// <summary>
	/// Verilen rotaya gider; beklenmedik bir hata olursa uygulama çökmesin diye kullanıcıya bildirir.
	/// </summary>
	private async Task SayfayaGit(string rota)
	{
		try
		{
			await Shell.Current.GoToAsync(rota);
		}
		catch (Exception ex)
		{
			await DisplayAlertAsync("Hata", $"Sayfa açılamadı: {ex.Message}", "Tamam");
		}
	}
}
