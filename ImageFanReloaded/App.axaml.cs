using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using ImageFanReloaded.Core;

namespace ImageFanReloaded;

public class App : Application
{
	public override void Initialize()
	{
		AvaloniaXamlLoader.Load(this);
	}

	public override async void OnFrameworkInitializationCompleted()
	{
		var desktop =
			ApplicationLifetime! as IClassicDesktopStyleApplicationLifetime;

		IAppBootstrap appBootstrap = new AppBootstrap(desktop!);
		await appBootstrap.BootstrapApplication();
	}
}
