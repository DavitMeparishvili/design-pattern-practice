namespace MyApp.Observer;

/// <summary>One immutable weather measurement pushed from subject to observers.</summary>
public readonly record struct WeatherReading(double Temperature, double Humidity, double Pressure)
{
    public override string ToString() => $"{Temperature}°C, {Humidity}%, {Pressure} hPa";
}
