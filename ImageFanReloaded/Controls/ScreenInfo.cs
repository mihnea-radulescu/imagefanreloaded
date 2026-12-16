using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Platform;
using ImageFanReloaded.Core.Controls;
using ImageFanReloaded.Core.ImageCore;

namespace ImageFanReloaded.Controls;

public class ScreenInfo : IScreenInfo
{
	public async Task<ImageSize> GetScaledScreenSize(object currentWindowObject)
	{
		var currentWindow = (Window)currentWindowObject;
		var currentScreen = GetCurrentScreen(currentWindow);

		while (currentScreen is null)
		{
			await Task.Delay(ScreenRefreshDelay);

			currentScreen = GetCurrentScreen(currentWindow);
		}

		var screenBounds = currentScreen.Bounds;
		var screenScaling = currentScreen.Scaling;

		var scaledScreenWidth = (int)(screenBounds.Width / screenScaling);
		var scaledScreenHeight = (int)(screenBounds.Height / screenScaling);
		var scaledScreenSize = new ImageSize(
			scaledScreenWidth, scaledScreenHeight);

		return scaledScreenSize;
	}

	public async Task<ImageSize> GetHalfScaledScreenSize(
		object currentWindowObject)
	{
		var scaledScreenSize = await GetScaledScreenSize(currentWindowObject);
		var halfScaledScreenSize = new ImageSize(
			scaledScreenSize.Width / 2, scaledScreenSize.Height / 2);

		return halfScaledScreenSize;
	}

	private static readonly TimeSpan ScreenRefreshDelay =
		TimeSpan.FromMilliseconds(50);

	private static Screen? GetCurrentScreen(Window currentWindow)
		=> currentWindow.Screens.ScreenFromWindow(currentWindow);
}
