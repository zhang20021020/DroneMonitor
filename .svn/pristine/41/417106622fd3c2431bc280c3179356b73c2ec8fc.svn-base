using System.Diagnostics;
using DroneMonitor;
using DroneMonitor.Pages;
using Esri.ArcGISRuntime;
namespace DroneMonitor;

public partial class App : Application
{
	public static IServiceProvider ServiceProvider { get; set; }

	public App()
    {
        InitializeComponent();

        //App.Current.UserAppTheme = AppTheme.Dark;
        // 设置 ArcGIS Runtime 的 License Key
        string licKey = "runtimelite,1000,rud4319155367,none,LHH93PJPXLK2RJE15059";
		ArcGISRuntimeEnvironment.SetLicense(licKey);

		if (DeviceInfo.Idiom == DeviceIdiom.Phone)
            Shell.Current.CurrentItem = PhoneTabs;
        
		//Routing.RegisterRoute(nameof(SettingsPage), typeof(SettingsPage));
		//Routing.RegisterRoute("mapPage", typeof(MapPage));		
	}

    async void TapGestureRecognizer_Tapped(System.Object sender, System.EventArgs e)
    {
        try { 
            await Shell.Current.GoToAsync($"///settings");
        }catch (Exception ex) {
            Debug.WriteLine($"err: {ex.Message}");
        }
    }
}
