using CommunityToolkit.Maui;
using DroneMonitor.Pages;
using DroneMonitor.ViewModels;
using Esri.ArcGISRuntime;
using Esri.ArcGISRuntime.Maui;
using Esri.ArcGISRuntime.Toolkit.Maui;
using Microsoft.Maui.LifecycleEvents;
using Syncfusion.Licensing;
using Syncfusion.Maui.Core.Hosting;
using System.IO;
using System.Reflection;

//用于程序启动即窗口最大化
#if WINDOWS
using System.Runtime.InteropServices;
using DroneMonitor.WinUI;
#endif

namespace DroneMonitor;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
		//Syncfusion暂时没用到
		SyncfusionLicenseProvider.RegisterLicense("NDAxMjgwMUAzMzMwMmUzMDJlMzAzYjMzMzAzYll2V1JWV0Q0RW40bHl0ZkVjaTE0RE9zeTMraUQxTXpDTllaZ1FScUZYOXM9");

		var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()			
			.UseMauiCommunityToolkit()
			.UseMauiCommunityToolkitMediaElement() //win 10.0.17763 支持
			.ConfigureSyncfusionCore()   // 👈 Syncfusion datagrid表格必须加这一行
			.UseArcGISToolkit()
			.ConfigureFonts(fonts => {
                fonts.AddFont("fa-solid-900.ttf", "FontAwesome");
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-SemiBold.ttf", "OpenSansSemiBold");
				//fonts.AddFont("MaterialDesignIconsDesktop.ttf", "MDI");//这个好像有点慢
			});
		builder.UseArcGISRuntime(config =>
		{

			config.UseApiKey("AAPTxy8BH1VEsoebNVZXo8HurPgxKPTCpViaSyzF5WxjT13tCGtVfgMC_gCA5TgdgjYDqKUpEjnnQ61k-FQkHfBJ4mOWl49jv0J3_7jJ3sv-hxTULJzAzcaxglLGw_tk7_c5LunptLEpdXB-68jM9uOO0mDhGzMzXfmhMdGmFwKl8nEIbsIvKmcjukIf4FSabTXvUMr1E2KziJN2hRK4z-NTh8iGd-_LflgJYTGbAktOGmI.AT1_WHWKSSEL");

		});
		builder.ConfigureLifecycleEvents(lifecycle => {
#if WINDOWS
        //lifecycle
        //    .AddWindows(windows =>
        //        windows.OnNativeMessage((app, args) => {
        //            if (WindowExtensions.Hwnd == IntPtr.Zero)
        //            {
        //                WindowExtensions.Hwnd = args.Hwnd;
        //                WindowExtensions.SetIcon("Platforms/Windows/trayicon.ico");
        //            }
        //        }));

		lifecycle.AddWindows(windows =>
        {
            windows.OnWindowCreated(window =>
            {
                string appTitle = AppInfo.Current.Name;
                string version = AppInfo.Current.VersionString;
                //这个不起效果
                window.Title = $"{appTitle} - v{version}";

                //用于程序启动即窗口最大化
                var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(window);
                ShowWindow(hwnd, SW_MAXIMIZE);               
            });
        });
#endif
		});

        var services = builder.Services;
#if WINDOWS
            services.AddSingleton<ITrayService, WinUI.TrayService>();
            services.AddSingleton<INotificationService, WinUI.NotificationService>();
            services.AddSingleton<IFolderPicker, WinUI.FolderPickerImplementation>();            

#elif MACCATALYST
		services.AddSingleton<ITrayService, MacCatalyst.TrayService>();
            services.AddSingleton<INotificationService, MacCatalyst.NotificationService>();
#endif
        services.AddSingleton<HomeViewModel>();
        services.AddSingleton<HomePage>();

		// 注册 SQLite 数据库服务
		var execDir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
		string dbPath = Path.Combine(execDir, "sqlite/drone.db");
		DatabaseService Database = new DatabaseService(dbPath);
		services.AddSingleton<DatabaseService>(sp => new DatabaseService(dbPath));

		var app = builder.Build();

		// 保存静态引用
		App.ServiceProvider = app.Services;

		return app;
	}

	//用于程序启动即窗口最大化
#if WINDOWS
    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

    private const int SW_MAXIMIZE = 3;
#endif
}