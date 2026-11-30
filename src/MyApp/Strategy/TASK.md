# Chapter 1 - Strategy

Status: complete (verified)

## Scenario

SimUDuck has Mallard, Rubber, and Decoy ducks. They look different and behave
differently: mallards fly with wings and quack, rubber ducks cannot fly and
squeak, decoys cannot fly and stay silent. The mallard can also be changed at
runtime - first wounded (no flight), then given a rocket. New ducks and new
behaviors arrive later.

## The naive design and why it breaks

Put `Fly()` and `Quack()` in `Duck` and let subclasses inherit them:

- rubber and decoy ducks inherit flying they must then override,
- every flying variant that repeats the same code duplicates it,
- a new behavior such as a rocket edits every duck class,
- behavior is fixed at compile time, so one instance cannot change its
  behavior at runtime.

Adding a combination through inheritance (one subclass per variation) grows
explosively and still cannot change behavior per object.

## Why this pattern exists

### Problem it solves

Algorithms that vary independently of the object that uses them. Any type
whose behavior comes in interchangeable flavors - a sorting comparison, a
pricing rule, an encryption algorithm, a duck's flight - otherwise encodes
each flavor in its type or in a flag. Choosing a flavor then means a new
subclass or a branch, changing one at runtime is impossible, and shared
algorithm code is duplicated across variants. Inheritance couples the
algorithm to the type.

### What it buys

- The context keeps one stable shape while the algorithm varies behind it.
- Algorithms can be swapped per instance at runtime.
- Each algorithm is isolated, reusable, and testable on its own.
- New algorithms are new classes; the context is untouched.
- Composition replaces a combinatorial subclass tree.

### When to reach for it

- A family of algorithms satisfies the same contract.
- The right algorithm is chosen at runtime or per instance.
- The algorithm carries data or dependencies the context should not own.
- Conditional logic keeps selecting between algorithm variants.

### When not to

- Only one algorithm exists or it never changes; direct code is clearer.
- The algorithm is one line and stateless; a delegate or `Func<T>` is
  lighter.
- Variants differ only by data, not logic; pass configuration instead.
- The strategy needs deep access to the context's internals; the boundary is
  probably wrong.

## Principles

- Identify the aspects that vary and separate them from what stays the same.
- Program to an interface, not an implementation.
- Favor composition over inheritance.

## Pattern

Strategy defines a family of algorithms, encapsulates each one, and makes them
interchangeable. Strategy lets the algorithm vary independently from the
clients that use it.

Structure:

- Strategy (`IFlyBehavior`, `IQuackBehavior`) - a one-method contract.
- ConcreteStrategy (`FlyWithWings`, `FlyNoWay`, `FlyWithRocket`,
  `NormalQuack`, `Squeak`, `MuteQuack`) - one algorithm each.
- Context (`Duck`) - holds strategy references and delegates work to them.
- Client - chooses strategies and may swap them at runtime.

## How the pattern works

### Mental model

The context keeps the same shape; only the algorithm object behind it changes.
The context decides *when* to act, the strategy decides *how*.

### Roles in this chapter

| Role | Type here | Job |
|---|---|---|
| Context | `Duck` | holds two strategies, delegates `PerformFly` / `PerformQuack` |
| Strategy | `IFlyBehavior`, `IQuackBehavior` | one-method algorithm contracts |
| Concrete strategy | `FlyWithWings`, `FlyNoWay`, `FlyWithRocket`, `NormalQuack`, `Squeak`, `MuteQuack` | one algorithm each |
| Client | `StrategyExample.Run()` and the duck constructors | choose strategies, swap at runtime |

### Mechanics, step by step

1. The context stores strategy references, not algorithm code. `Duck` has a
   `FlyBehavior` and a `QuackBehavior` property.
2. `PerformFly()` calls `FlyBehavior.Fly()`; the context controls the call,
   the strategy supplies the result.
3. Concrete ducks choose default strategies in their constructor.
4. The behavior properties are settable, so a strategy is replaced for that
   instance only. Other ducks keep their own references.
5. Each strategy is small and has no reference back to the context, so it can
   be reused and tested alone.
6. Adding a behavior is a new class implementing the interface. No context or
   duck edits.

### Worked miniature example (different domain)

Shipping cost selection - an illustration, not the duck solution:

```csharp
public interface IShippingCost
{
    decimal Calculate(decimal weightKg);
}

public sealed class StandardShipping : IShippingCost
{
    public decimal Calculate(decimal weightKg) => 5m + (weightKg * 1m);
}

public sealed class ExpressShipping : IShippingCost
{
    public decimal Calculate(decimal weightKg) => 15m + (weightKg * 2m);
}

public sealed class Checkout(IShippingCost shipping)
{
    public IShippingCost Shipping { get; set; } = shipping;

    public decimal Total(decimal weightKg) => 20m + Shipping.Calculate(weightKg);
}
```

`Checkout` is the context, `IShippingCost` is the strategy contract, and the
two shipping classes are concrete strategies. The same shape appears in
`Duck`: `PerformFly()` is `Total()` and `FlyBehavior` is `Shipping`.

### Trace of one call

```csharp
var checkout = new Checkout(new StandardShipping());
decimal first = checkout.Total(2);      // 20 + (5 + 2) = 27
checkout.Shipping = new ExpressShipping();
decimal second = checkout.Total(2);     // 20 + (15 + 4) = 39
```

The same `Checkout` object produces a different result because only its
strategy reference changed. In the chapter demo the same happens to the
mallard: `FlyBehavior = new FlyNoWay()` then `= new FlyWithRocket()`.

### Why it works, and how it fails

- Composition replaces an inheritance explosion.
- Algorithms are interchangeable and independently testable.
- A new algorithm is a new class, which is the Open/Closed Principle.
- Failure modes: a strategy that needs context state must receive it as
  parameters; a one-method strategy may be simpler as a delegate; the context
  must always have a strategy (a missed default or null breaks the call);
  shared mutable strategy instances leak state between contexts.

## C# lens

- A one-method strategy is often just a delegate: `Func<string> fly` or
  `Action quack`. Prefer the interface when the behavior has several methods,
  needs state, or must be resolved by DI.
- BCL: `IComparer<T>` / `Comparison<T>` passed to `List<T>.Sort`,
  `StringComparer.OrdinalIgnoreCase`, and the `IEqualityComparer<T>` chosen by
  `Dictionary<TKey, TValue>` are strategies selected by the caller.
- DI: register multiple strategies and pick one at runtime (keyed services or
  a dictionary).
- Pitfalls: static mutable strategies, null or missing defaults, and passing
  the whole context into a strategy instead of only the data it needs.

## Deliverables

Complete in this folder:

1. `Behaviors.cs` - the two strategy families and their concrete algorithms.
2. `Duck.cs` - the context; it holds and delegates to both strategies.
3. `Ducks.cs` - Mallard, Rubber, and Decoy ducks with default strategies.
4. `StrategyExample.cs` - prints the pond, swaps the mallard's flying
   behavior twice at runtime, and prints again.

## Constraints

- `Duck` mentions only `IFlyBehavior` and `IQuackBehavior`, never a concrete
  algorithm.
- Strategies never reference `Duck`.
- A behavior swap affects one instance only.
- Domain types return strings; `Run()` prints.
- C# 15 idioms; warning-free build; `dotnet format` after edits.

## Acceptance checklist

- [x] Mallard flies with wings and quacks; rubber cannot fly and squeaks;
      decoy cannot fly and is silent.
- [x] Swapping `FlyBehavior` at runtime changes that duck's result and no
      other duck's.
- [x] `Duck` references only the two strategy interfaces.
- [x] Adding `FlyWithRocket` required only the new class.
- [x] No console output outside `Run()`.
- [x] `dotnet build MyApp.slnx` -> 0 warnings, 0 errors.
- [x] Menu option 6 runs the demo; `Run all` completes.

## Stretch

- Replace the flying strategy with `Func<string>` and compare readability.
- Add a `FlyWithJetpack` strategy without editing `Duck` or the ducks.
- Make strategies stateless singletons and explain the safety rule.
- Add a duck whose behavior changes based on a condition (for example,
  wounded when health is low) and keep the selection in the client.
- Introduce DI and resolve behaviors by key instead of constructing them in
  the duck constructors.

## Warm-up questions

1. Which part of `Duck` varies, and which part stays the same?
2. Why does inheritance fail for combinations of flying and quacking?
3. In C#, when is a delegate a better strategy than an interface?
4. What happens if a strategy stores mutable state? Who owns that state?
5. How does swapping a strategy satisfy the Open/Closed Principle?
