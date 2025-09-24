using DroneMonitor.Models;
using DroneMonitor.Models.Weather;

namespace DroneMonitor.Services;

public interface IWeatherService
{
    Task<IEnumerable<Location>> GetLocations(string query);
    Task<WeatherResponse> GetWeather(Coordinate location);
}
