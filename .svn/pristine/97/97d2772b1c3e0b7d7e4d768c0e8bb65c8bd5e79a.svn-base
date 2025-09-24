using System.Globalization;

namespace DroneMonitor.Converters;

public class ActiveTabConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var target = (string)value;
        var tab = (string)parameter;

        switch(tab)
        {
            case "Home":
                return (target == "Home") ? "tab_home_on.png" : "tab_home.png";
            case "Map":
                return (target == "Map") ? "tab_map_on.png" : "tab_map.png";
            case "WarningAct":
                return (target == "WarningAct") ? "tab_history_on.png" : "tab_history.png";
            case "Settings":
            default:
                return (target == "Settings") ? "tab_settings_on.png" : "tab_settings.png";
        }
    }
     

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return (string)value;
    }
}