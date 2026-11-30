# Chapter 2 - Observer

Status: complete (verified)

## Scenario

`WeatherData` receives readings (temperature, humidity, pressure) and three
displays must react: current conditions, statistics (average/min/max), and a
naive forecast. New displays will be added later (for example a heat-index
display), and some must be removed at runtime.

## The naive design and why it breaks

Calling `CurrentConditionsDisplay.Update(...)`, `StatisticsDisplay.Update(...)`,
and `ForecastDisplay.Update(...)` directly from `WeatherData.SetMeasurements`
means:

- every new display edits `WeatherData`,
- displays cannot be added or removed at runtime,
- the subject depends on concrete classes, not abstractions.

## Why this pattern exists

### Problem it solves

Keeping many dependents in sync with one changing object without hard-wiring
that object to them. Direct calls fix the set of dependents at compile time
and add a reference per dependent; inheritance makes every dependent part of
the subject. The recurring problem is any publish/subscribe fan-out: UI data
binding, event systems, cache invalidation, price alerts, dashboards.

### What it buys

- One-to-many notification through a single contract.
- Dependents join and leave at runtime.
- The subject knows nothing about concrete dependents: loose coupling.
- New observer types require no subject change (Open/Closed).
- Push or pull data flow becomes a design choice, not a rewrite.

### When to reach for it

- State changes must reach an unknown or changing set of consumers.
- Consumers are independent and must not know about each other.
- New consumer types are likely.
- Notification is cheaper than repeated polling.

### When not to

- Exactly one consumer exists; a direct call is simpler.
- Notifications must be ordered, transactional, or exactly-once; observers
  make those guarantees harder.
- Observers may publish back into the same subject, creating reentrancy loops.
- In C#, a plain `event` or `IObservable<T>` already fits; hand-roll only to
  learn the mechanics or when you need different semantics.

## Principles

- Encapsulate what varies: the set of interested objects.
- Program to an interface, not an implementation.
- Strive for loosely coupled designs between objects that interact.

## Pattern

Observer defines a one-to-many dependency between objects so that when one
object changes state, all its dependents are notified and updated
automatically.

Subject: register / remove / notify. Observer: update. The concrete subject
owns the list; concrete observers implement update and rendering.

## How the pattern works

### Mental model

The subject owns the state and a list of subscribers. When state changes, it
walks the list and calls the same `Update` method on every subscriber, so the
subject never needs to know who is listening.

### Roles in this chapter

| Role | Type here | Job |
|---|---|---|
| Subject contract | `IWeatherSubject` | register, remove, notify |
| Concrete subject | `WeatherData` | stores readings, owns the observer list |
| Observer contract | `IWeatherObserver` | one `Update(WeatherReading)` method |
| Concrete observers | `CurrentConditionsDisplay`, `StatisticsDisplay`, `ForecastDisplay`, `HeatIndexDisplay` | store and render readings |
| Client | `ObserverExample.Run()` | registers, publishes, removes |

### Mechanics, step by step

1. `WeatherData` keeps the observers in a collection; it knows only the
   `IWeatherObserver` interface.
2. `RegisterObserver` adds and `RemoveObserver` removes - both work at
   runtime, before or between readings.
3. `SetMeasurements` first updates the subject's own state, then calls
   `NotifyObservers`.
4. `NotifyObservers` iterates the collection and calls `Update` on each
   observer with the new reading (push). The pull variant would pass the
   subject and let observers query it.
5. Each concrete observer handles the same call differently; the subject does
   not branch on display type.
6. Adding a display is a new class plus a `RegisterObserver` call. No subject
   change.

### Worked miniature example (different domain)

A stock ticker - an illustration, not the weather solution:

```csharp
public interface IPriceObserver
{
    void OnPriceChanged(string symbol, decimal price);
}

public sealed class StockTicker
{
    private readonly List<IPriceObserver> _observers = [];

    public void Subscribe(IPriceObserver observer) => _observers.Add(observer);

    public void Unsubscribe(IPriceObserver observer) => _observers.Remove(observer);

    public void Publish(string symbol, decimal price)
    {
        foreach (var observer in _observers)
        {
            observer.OnPriceChanged(symbol, price);
        }
    }
}

public sealed class PriceAlert(string symbol, decimal threshold) : IPriceObserver
{
    public string? Message { get; private set; }

    public void OnPriceChanged(string changedSymbol, decimal price)
    {
        if (changedSymbol == symbol && price >= threshold)
        {
            Message = $"{symbol} reached {price}";
        }
    }
}
```

`StockTicker` is the subject, `IPriceObserver` is the observer contract, and
`PriceAlert` is one concrete observer. `Publish` is the notification step.

### Trace of one notification

```csharp
var ticker = new StockTicker();
var alert = new PriceAlert("MSFT", 400m);
ticker.Subscribe(alert);
ticker.Publish("MSFT", 420m);
```

```text
Publish("MSFT", 420)
  -> foreach observer in [alert]
     -> alert.OnPriceChanged("MSFT", 420)
        symbol matches, 420 >= 400
        -> Message = "MSFT reached 420"
  -> returns; the subject keeps no reference to PriceAlert specifics
```

After `ticker.Unsubscribe(alert)`, the next publish reaches nobody and
`alert.Message` stays as it was.

### Why it works, and how it fails

- One-to-many: one state change, many reactions, no compile-time coupling.
- Runtime subscription is what lets displays come and go without editing the
  subject.
- Loose coupling: the subject only calls the observer contract.
- Failure modes: forgetting to unsubscribe leaks observers (a long-lived
  subject keeps them alive); one observer throwing stops the loop for the
  rest; subscribing or unsubscribing during notification can change the
  collection mid-iteration (iterate a snapshot); notification order is not
  defined; an observer that publishes back can re-enter and loop.

## C# lens

- `event` and delegates are C#'s built-in observer (multicast, `+=` / `-=`).
- `IObservable<T>` + `IObserver<T>` add completion, error, and `IDisposable`
  unsubscribe; Rx builds LINQ over them.
- Hand-roll the pattern here to learn the mechanics, then know the BCL options.
- Push vs pull: this task pushes an immutable `WeatherReading`. The pull
  variant passes the subject and lets observers query it.

## Deliverables

Implement in this folder:

1. `WeatherData` - keep a list of observers; implement register, remove,
   notify, and `SetMeasurements`.
2. `CurrentConditionsDisplay`, `StatisticsDisplay`, `ForecastDisplay` - keep
   the latest reading(s), implement `Update`, return text from `Display`.
3. `ObserverExample.Run()` - create the subject and displays, register,
   publish three readings, print, remove one display, publish again, and show
   it stopped updating.
4. Add `HeatIndexDisplay` without editing `WeatherData`.

## Constraints

- `WeatherData` must not mention any concrete display type.
- Displays must not write to the console; `Run()` prints.
- Register and remove must work at runtime; unregistered observers get nothing.
- C# 15 idioms where natural; no `LangVersion=preview`.
- Warning-free build; `dotnet format` after edits.

## Acceptance checklist

- [x] Every registered observer updates on `SetMeasurements`.
- [x] A removed observer stops receiving updates.
- [x] Adding `HeatIndexDisplay` requires no change to `WeatherData`.
- [x] `WeatherData` references only `IWeatherObserver`.
- [x] No duplicated notification logic; no console output outside `Run()`.
- [x] `dotnet build MyApp.slnx` -> 0 warnings, 0 errors.
- [x] Menu option 7 runs the demo.

## Stretch

- Replace the hand-rolled registry with a C# `event` behind `IWeatherSubject`,
  keep the demo identical, and note what changed.
- Add `IDisposable` subscriptions so removal works with `using`.
- Decide what happens when one observer throws inside `NotifyObservers`;
  implement and justify.

## Warm-up questions

1. Which principle does the direct-call `WeatherData` violate, and why?
2. Push vs pull: what does each cost?
3. In C#, what do `+=` / `-=` on an event compile to, and how does that differ
   from this task's register/remove list?
4. What leak risk does a long-lived subject create, and how do you remove it?
