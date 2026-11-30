namespace MyApp.Observer;

/// <summary>Current temperature, humidity, and pressure.</summary>
public sealed class CurrentConditionsDisplay : IWeatherObserver, IDisplayElement
{
    private WeatherReading? _current;

    public void Update(WeatherReading reading) => _current = reading;

    public string Display() =>
        _current is { } current
            ? $"{nameof(CurrentConditionsDisplay)}: {current}"
            : $"{nameof(CurrentConditionsDisplay)}: No weather data available.";
}

/// <summary>Average, minimum, and maximum temperature seen so far.</summary>
public sealed class StatisticsDisplay : IWeatherObserver, IDisplayElement
{
    private readonly List<WeatherReading> _readings = [];

    public void Update(WeatherReading reading) => _readings.Add(reading);

    public string Display()
    {
        if (_readings.Count == 0)
        {
            return $"{nameof(StatisticsDisplay)}: No data to show.";
        }

        List<double> temperatures = _readings.ConvertAll(reading => reading.Temperature);
        return $"{nameof(StatisticsDisplay)}: average {temperatures.Average():0.0}°C, "
            + $"min {temperatures.Min():0.0}°C, max {temperatures.Max():0.0}°C";
    }
}

/// <summary>Naive forecast: compare the new pressure with the previous one.</summary>
public sealed class ForecastDisplay : IWeatherObserver, IDisplayElement
{
    private readonly List<WeatherReading> _readings = [];

    public void Update(WeatherReading reading) => _readings.Add(reading);

    public string Display()
    {
        if (_readings.Count < 2)
        {
            return $"{nameof(ForecastDisplay)}: Not enough data to forecast.";
        }

        WeatherReading current = _readings[^1];
        WeatherReading previous = _readings[^2];
        var outlook = current.Pressure.CompareTo(previous.Pressure) switch
        {
            > 0 => "Improving weather on the way!",
            < 0 => "Watch out for cooler, rainy weather.",
            _ => "More of the same.",
        };

        return $"{nameof(ForecastDisplay)}: {outlook} "
            + $"(pressure {previous.Pressure} -> {current.Pressure} hPa)";
    }
}
