namespace MyApp.Observer;

/// <summary>Subject: observers can register, unregister, and receive notifications.</summary>
public interface IWeatherSubject
{
    void RegisterObserver(IWeatherObserver observer);

    void RemoveObserver(IWeatherObserver observer);

    void NotifyObservers();
}

/// <summary>Observer: receives every new reading pushed by the subject.</summary>
public interface IWeatherObserver
{
    void Update(WeatherReading reading);
}

/// <summary>A display can render its latest observation.</summary>
public interface IDisplayElement
{
    string Display();
}
