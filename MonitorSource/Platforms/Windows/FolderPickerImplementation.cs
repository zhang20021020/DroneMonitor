// Platforms/Windows/FolderPickerImplementation.cs
using System;
using System.Linq;
using System.Threading.Tasks;
using Windows.Storage.Pickers;
using WinRT.Interop;
using Microsoft.Maui.Platform;      // 可能包含 MauiWinUIWindow
using Microsoft.UI.Xaml;            // WinUI Window

namespace DroneMonitor.WinUI
{
	public class FolderPickerImplementation : IFolderPicker
	{
		public async Task<string?> PickFolderAsync()
		{
			var folderPicker = new FolderPicker();
			folderPicker.SuggestedStartLocation = PickerLocationId.Desktop;
			folderPicker.FileTypeFilter.Add("*");

			IntPtr hwnd = IntPtr.Zero;

			// 从 MAUI Window 拿到 WinUI Window
			var mauiWindow = App.Current?.Application.Windows?.FirstOrDefault();
			if (mauiWindow?.Handler?.PlatformView is Microsoft.UI.Xaml.Window winuiWindow)
			{
				hwnd = WindowNative.GetWindowHandle(winuiWindow);
			}
			else
			{
				// 兜底方案
				var current = Microsoft.UI.Xaml.Window.Current;
				if (current != null)
					hwnd = WindowNative.GetWindowHandle(current);
			}

			InitializeWithWindow.Initialize(folderPicker, hwnd);

			var folder = await folderPicker.PickSingleFolderAsync();
			return folder?.Path;
		}
	}
}
