# Chapter 3 - Decorator

Status: todo

## Scenario

Starbuzz Coffee sells four base beverages (House Blend, Dark Roast, Decaf,
Espresso) and four condiments (Milk, Mocha, Soy, Whip). A customer may order a
beverage with any combination of condiments, including a double mocha, and the
register must produce the exact description and price at order time.

Two changes are coming: the shop adds drink sizes (Tall, Grande, Venti) whose
condiment prices differ, and it introduces a new condiment every few months.
Neither change may require editing the existing beverages.

## The naive design and why it breaks

Attempt 1 - boolean flags on `Beverage`:

```csharp
public bool HasMilk { get; set; }
public bool HasMocha { get; set; }
public bool HasSoy { get; set; }
public bool HasWhip { get; set; }
```

`Cost()` in every beverage grows a block of `if (HasMocha) total += ...`. New
condiments edit every beverage, double mocha is impossible, and condiment
pricing lives in the wrong class.

Attempt 2 - one subclass per combination (`DarkRoastWithMocha`,
`DarkRoastWithMochaAndWhip`, ...) gives 2^4 classes for four condiments, cannot
choose the combination at runtime, and doubles again on every new condiment.

Both attempts change existing code whenever the menu changes: they violate the
Open/Closed Principle.

## Why this pattern exists

### Problem it solves

Adding optional, combinable responsibilities to an individual object. The
recurring problem is not coffee: it is any type whose features are optional,
stackable, and chosen per instance - streams with buffering, compression, and
encryption; HTTP handler pipelines; UI widgets with borders, scrollbars, and
shadows. Inheritance ties every combination to a class and chooses it at
compile time. Flags scatter feature logic through the object and cannot
represent duplicates or wrapping order.

### What it buys

- Responsibility added to one object without touching its class or creating a
  class per combination.
- Layers compose in the order the client chooses and can be added or removed
  at runtime.
- The wrapped object stays usable through the shared component type, so the
  client does not know how many layers exist.
- New features are new classes: the Open/Closed Principle.

### When to reach for it

- Features are optional and additive, and many combinations are possible.
- Different instances of the same type need different feature sets.
- The original class cannot or should not be modified.
- Behavior must be layered, ordered, or dropped dynamically.

### When not to

- The responsibility is core and always present - put it in the class.
- Clients must test the concrete type or identity; decoration hides both.
- Features replace rather than add behavior, or an inner layer must be
  removed; a state or configuration object fits better.
- Chains grow deep enough to hurt comprehension and debugging without an
  unwrap/debug aid.
- A simple options object expresses the same variation with fewer types.

## Principles

- Open/Closed Principle: classes should be open for extension but closed for
  modification.
- Favor composition over inheritance.
- Encapsulate what varies - here, the condiment set and its price.
- Program to abstractions, not concrete implementations.

## Pattern

Decorator attaches additional responsibilities to an object dynamically.
Decorators provide a flexible alternative to subclassing for extending
functionality.

Structure:

- Component (`Beverage`) - the common type the client codes against.
- ConcreteComponent (`HouseBlend`, `DarkRoast`, `Decaf`, `Espresso`).
- Decorator (`CondimentDecorator`) - IS-A component and HAS-A component; it
  wraps one and forwards the component contract to it.
- ConcreteDecorator (`Milk`, `Mocha`, `Soy`, `Whip`) - delegates, then adds its
  own description and price.

Mechanics worth noticing:

- A decorator has the same type as the object it wraps, so clients stay
  transparent to decoration.
- `Cost()` and `Description` recurse down the stack; the outermost call adds
  its layer to the inner result.
- Wrapping order is the order the caller chooses, at runtime, for that
  instance only.
- Any number of layers compose; the same condiment may appear twice.

## How the pattern works

### Mental model

You never modify the object; you wrap it in another object of the same type.
A call travels inward through the layers, and each layer adds its contribution
on the way back out.

### Roles in this chapter

| Role | Type here | Job |
|---|---|---|
| Component | `Beverage` | the type the client codes against |
| Concrete component | `HouseBlend`, `DarkRoast`, `Decaf`, `Espresso` | base drink and price |
| Decorator base | your condiment base class | holds one `Beverage`, forwards the contract |
| Concrete decorator | `Milk`, `Mocha`, `Soy`, `Whip` | adds description text and price |
| Client | `DecoratorExample.Run()` | builds and prices the order |

### Mechanics, step by step

1. A decorator derives from `Beverage`, so it can be used anywhere a beverage
   is expected.
2. It stores exactly one `Beverage` - the thing it wraps. That is composition:
   the decorator **has-a** component and **is-a** component.
3. `Cost()` calls the wrapped beverage's `Cost()` and adds the condiment price.
   `Description` calls the wrapped beverage's `Description` and appends the
   condiment name.
4. Because the wrapped value is also a `Beverage`, it can be another
   decorator. The chain is built at construction time and can be any depth.
5. `Size` must be forwarded to the wrapped beverage. Otherwise an outer layer
   and the base drink would disagree about the size.
6. The client never knows how many layers there are; it only sees `Beverage`.

### Worked miniature example (different domain)

A text pipeline with the same shape - an illustration, not the coffee
solution:

```csharp
public interface IMessage
{
    string Text { get; }
}

public sealed class PlainMessage(string text) : IMessage
{
    public string Text => text;
}

public abstract class MessageDecorator(IMessage inner) : IMessage
{
    public virtual string Text => inner.Text;
}

public sealed class Trimmed(IMessage inner) : MessageDecorator(inner)
{
    public override string Text => inner.Text.Trim();
}

public sealed class Bracketed(IMessage inner) : MessageDecorator(inner)
{
    public override string Text => $"[{inner.Text}]";
}
```

`MessageDecorator` is an `IMessage` and wraps one `IMessage`; `Trimmed` and
`Bracketed` add behavior by delegating first. The coffee chapter has the same
shape with `Cost()`/`Description` and the extra `Size` forwarding rule.

### Trace of one call

```csharp
Beverage order = new Whip(new Mocha(new Mocha(new DarkRoast())));
decimal price = order.Cost();
```

```text
Whip.Cost()
  -> inner.Cost()                     // Mocha
     -> inner.Cost()                  // Mocha
        -> inner.Cost()               // DarkRoast: returns 0.99
        + 0.20                        // inner Mocha
     + 0.20                           // outer Mocha
  + 0.10                              // Whip
= 1.49
```

`Description` unwinds the same way but accumulates text in wrapping order:
`"Dark Roast"` -> `"Dark Roast, Mocha"` -> `"Dark Roast, Mocha, Mocha"` ->
`"Dark Roast, Mocha, Mocha, Whip"`.

### Why it works, and how it fails

- Composition at runtime is what lets the same `DarkRoast` class serve every
  combination without one class per combination.
- The shared component type is what keeps decoration transparent.
- New behavior is a new class, which is the Open/Closed Principle in practice.
- Failure modes: `order is DarkRoast` is false after wrapping; a decorator
  that forgets to forward `Size` charges the wrong condiment price; very deep
  chains are painful to debug; a component must never depend on its
  decorators.

## C# lens

- `System.IO.Stream` is the classic BCL decorator chain: `FileStream` ->
  `BufferedStream` -> `GZipStream` -> `CryptoStream`; each wraps the previous
  stream and adds behavior.
- LINQ operators (`Where`, `Select`, `Take`) are lazy decorators over
  `IEnumerable<T>`; a query is a wrapper chain until enumerated.
- `HttpClient` handler pipelines (`DelegatingHandler`) decorate the innermost
  `HttpMessageHandler`.
- `ReadOnlyCollection<T>` / `IReadOnlyList<T>` wrappers restrict an existing
  collection without copying it.
- The book's `Beverage` is an abstract class to carry `Size`; the condiment
  base can also be an interface if no shared state is needed.
- Use `decimal`, never `double`, for money; format with `0.00`.
- Prefer primary constructors for decorators that just hold the wrapped
  beverage; expression-bodied `Cost()` reads well for small layers.
- Pitfalls: wrapping hides concrete type (`is DarkRoast` is false), deep stacks
  complicate debugging, a decorator that forgets to delegate silently drops
  inner state (here: `Size`), and a well-designed component must not depend on
  its decorators.

## Deliverables

Work only inside this folder.

1. Implement the four concrete beverages (description and base price):
   House Blend `0.89`, Dark Roast `0.99`, Decaf `1.05`, Espresso `1.99`.
2. Implement a condiment decorator base plus `Milk`, `Mocha`, `Soy`, `Whip`
   with book prices: Milk `0.10`, Mocha `0.20`, Soy `0.15`, Whip `0.10`.
   Wrapping must be dynamic and composable, for example
   `new Whip(new Mocha(new Mocha(new DarkRoast())))`.
3. Support sizes. `CoffeeSize` and `Beverage.Size` are already on the contract.
   Condiment prices by size: Milk `0.10/0.15/0.20`, Mocha
   `0.20/0.25/0.30`, Soy `0.15/0.20/0.25`, Whip `0.10/0.15/0.20` for
   Tall/Grande/Venti. The size must reach every layer, whether it was set on
   the outermost wrapper or on the beverage before wrapping.
4. Implement `DecoratorExample.Run()`: print several orders, each with its
   description and price, including a plain beverage, a double mocha, a Venti
   drink, and a mixed order. Show the order total. Also show that a wrapped
   `DarkRoast` still prices correctly even though `beverage is DarkRoast` is
   false.
5. Keep `Beverage` free of any condiment knowledge and each decorator free of
   any concrete beverage type.

## Constraints

- Beverage classes and `Beverage` mention no condiment name, field, or price.
- Decorator classes reference only `Beverage`, never `HouseBlend`,
  `DarkRoast`, `Decaf`, or `Espresso`.
- Every decorator is a `Beverage`, so it can wrap any `Beverage`, including
  another decorator.
- No console output outside `Run()`; domain types return strings and numbers.
- Money is `decimal`; prices print with two decimals.
- Adding a condiment must require exactly one new class and no edits to
  existing types.
- C# 15 idioms where natural; no `LangVersion=preview`.
- Warning-free build; run `dotnet format MyApp.slnx` after edits.

## Acceptance checklist

- [ ] `new HouseBlend()` -> `"House Blend"`, `0.89m`.
- [ ] `new Whip(new Mocha(new Mocha(new DarkRoast())))` ->
      `"Dark Roast, Mocha, Mocha, Whip"`, `1.49m`.
- [ ] Double mocha at Venti costs `0.20m` more than at Tall.
- [ ] Setting `Size` on the outermost wrapper changes the inner condiment
      prices too.
- [ ] A new condiment class needs no change to beverages, `Beverage`, or the
      menu.
- [ ] `beverage is DarkRoast` is false for a wrapped drink, yet cost and
      description remain correct.
- [ ] No console output in beverage or decorator classes.
- [ ] `dotnet build MyApp.slnx` -> 0 warnings, 0 errors.
- [ ] Menu option 8 runs the demo; `Run all` still completes.

## Stretch

- Make `Description` include the size (`"Venti Dark Roast, Mocha"`) without
  duplicating size logic in every decorator.
- Add an `Unwrap()` (or `Debug()`) helper that lists the wrapper chain - the
  book's answer to "how do I see what I ordered?".
- Decorators that add state: a `Milk` decorator that remembers how many
  milks were added, or a `Discount` decorator that subtracts a percentage.
- Wrap a `Stream` chain (`GZipStream` inside `BufferedStream` inside
  `FileStream`) and note which decorator rules the BCL keeps and which it
  relaxes.
- Compare against a simple order record with a condiment list and a pricing
  function; state when decoration is the better tool.

## Warm-up questions

1. Why is inheritance the wrong tool for arbitrary condiment combinations?
2. What does "a decorator is a component" buy the client, and what does it
   hide?
3. Where is `Size` stored, and how does every layer read it?
4. Why is `is DarkRoast` fragile after wrapping? What could replace it?
5. How are LINQ operators and `Stream` wrappers decorators?
6. When is decorating the wrong choice compared with a config object,
   builder, or flags?
