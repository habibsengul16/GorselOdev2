namespace GorselOdev2;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();

		// Tasarım açık renk tema için hazırlandı; cihaz karanlık modda olsa da
		// yazıların okunabilir kalması için açık temayı sabitliyoruz.
		UserAppTheme = AppTheme.Light;
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		// Uygulama, menüyü (flyout) içeren AppShell ile başlar; ilk sayfa Ana Sayfa'dır.
		return new Window(new AppShell())
		{
			Title = "Görsel Programlama Ödev 2"
		};
	}
}
