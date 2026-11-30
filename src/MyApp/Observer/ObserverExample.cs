namespace MyApp.Observer;

/// <summary>
/// Chapter 2 demo: the weather station notifies three displays, then removes
/// one, and shows that a fourth display can be added without touching
/// <see cref="WeatherData"/>.
/// </summary>
public static class ObserverExample
{
    public static void Run()
    {
        var weatherData = new WeatherData();

        var currentDisplay = new CurrentConditionsDisplay();
        var statisticsDisplay = new StatisticsDisplay();
        var forecastDisplay = new ForecastDisplay();
        var heatIndexDisplay = new HeatIndexDisplay();

        List<IDisplayElement> displays =
        [
            currentDisplay,
            statisticsDisplay,
            forecastDisplay,
            heatIndexDisplay,
        ];

        Console.WriteLine("Registering observers...");
        weatherData.RegisterObserver(currentDisplay);
        weatherData.RegisterObserver(statisticsDisplay);
        weatherData.RegisterObserver(forecastDisplay);
        weatherData.RegisterObserver(heatIndexDisplay);

        Console.WriteLine("Publishing readings...");
        weatherData.SetMeasurements(12, 13, 14);
        PrintAll(displays);
        weatherData.SetMeasurements(14, 15, 17);
        PrintAll(displays);
        weatherData.SetMeasurements(17, 16, 19);
        PrintAll(displays);
        weatherData.SetMeasurements(14, 13, 16);
        PrintAll(displays);

        Console.WriteLine("Removing the current-conditions display...");
        weatherData.RemoveObserver(currentDisplay);
        weatherData.SetMeasurements(19, 23, 46);
        PrintAll(displays);
        Console.WriteLine(
            $"Removed observer still shows its last reading: {currentDisplay.Display()}");
    }

    private static void PrintAll(IEnumerable<IDisplayElement> displays)
    {
        foreach (var display in displays)
        {
            Console.WriteLine(display.Display());
        }
    }
}
