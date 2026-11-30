namespace MyApp.Observer;

/// <summary>
/// Heat index from the Rothfusz regression (US National Weather Service).
/// Readings are stored in Celsius; the regression is evaluated in Fahrenheit.
/// </summary>
public sealed class HeatIndexDisplay : IWeatherObserver, IDisplayElement
{
    private WeatherReading? _latest;

    public void Update(WeatherReading reading) => _latest = reading;

    public string Display()
    {
        if (_latest is not { } reading)
        {
            return $"{nameof(HeatIndexDisplay)}: No weather data available.";
        }

        var fahrenheit = (reading.Temperature * 9 / 5) + 32;
        var humidity = reading.Humidity;
        var heatIndexFahrenheit =
            -42.379
            + (2.04901523 * fahrenheit)
            + (10.14333127 * humidity)
            - (0.22475541 * fahrenheit * humidity)
            - (0.00683783 * fahrenheit * fahrenheit)
            - (0.05481717 * humidity * humidity)
            + (0.00122874 * fahrenheit * fahrenheit * humidity)
            + (0.00085282 * fahrenheit * humidity * humidity)
            - (0.00000199 * fahrenheit * fahrenheit * humidity * humidity);
        var heatIndexCelsius = (heatIndexFahrenheit - 32) * 5 / 9;

        return $"{nameof(HeatIndexDisplay)}: heat index {heatIndexCelsius:0.0}°C";
    }
}
