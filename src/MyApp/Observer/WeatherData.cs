namespace MyApp.Observer;

/// <summary>Concrete subject: stores readings and pushes them to registered observers.</summary>
public sealed class WeatherData : IWeatherSubject
{
    private readonly HashSet<IWeatherObserver> _observers = [];
    private WeatherReading _current;

    public void RegisterObserver(IWeatherObserver observer)
    {
        _observers.Add(observer);
    }

    public void RemoveObserver(IWeatherObserver observer)
    {
        _observers.Remove(observer);
    }

    public void NotifyObservers()
    {
        foreach (var observer in _observers)
        {
            observer.Update(_current);
        }
    }

    public void SetMeasurements(double temperature, double humidity, double pressure)
    {
        _current = new WeatherReading(temperature, humidity, pressure);
        NotifyObservers();
    }
}
