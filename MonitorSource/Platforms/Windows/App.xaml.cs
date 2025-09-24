using Microsoft.Maui.Platform;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using WinRT.Interop;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace DroneMonitor.WinUI;

/// <summary>
/// Provides application-specific behavior to supplement the default Application class.
/// </summary>
public partial class App : MauiWinUIApplication
{
    /// <summary>
    /// Initializes the singleton application object.  This is the first line of authored code
    /// executed, and as such is the logical equivalent of main() or WinMain().
    /// </summary>
    public App()
    {
        InitializeComponent();
    }

    protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        base.OnLaunched(args);

		var mauiWindow = Application.Windows[0].Handler.PlatformView as Microsoft.UI.Xaml.Window;
		if (mauiWindow == null) return;

		//下面没有效果
		// ⚠️ 关键：关闭 MAUI 的扩展标题栏
		mauiWindow.ExtendsContentIntoTitleBar = false;

		// 获取 WinUI AppWindow
		var hwnd = WindowNative.GetWindowHandle(mauiWindow);
		var windowId = Win32Interop.GetWindowIdFromWindow(hwnd);
		var appWindow = AppWindow.GetFromWindowId(windowId);

		//下面都不起作用
		if (appWindow != null)
		{
			if (appWindow.Presenter is OverlappedPresenter presenter)
			{
				// ✅ 恢复系统标题栏
				presenter.SetBorderAndTitleBar(true, true);
			}

			// ✅ 设置窗口标题（应用名 + 版本）
			string appTitle = AppInfo.Current.Name;
			string version = AppInfo.Current.VersionString;
			//appWindow.Title = $"{appTitle} - v{version}";
			appWindow.Title = "生态保护红线无人机智能监测工具 v" + AppInfo.Current.VersionString;

			// 禁用系统标题栏
			appWindow.TitleBar.ExtendsContentIntoTitleBar = true;
			appWindow.TitleBar.PreferredHeightOption = Microsoft.UI.Windowing.TitleBarHeightOption.Tall;
		}
	}
}
