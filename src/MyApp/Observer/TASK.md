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
