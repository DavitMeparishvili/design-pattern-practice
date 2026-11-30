# C# 14 reference

Ships with **.NET 10**. Available in this repo (`net11.0`). The runnable versions
live in `src/MyApp/Examples/CSharp14Examples.cs`.

Official page:
https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-14

## Extension members

Extension blocks can declare instance properties, static extension members, and
user-defined operators in addition to extension methods. A block with a named
receiver declares instance members; a block with only a receiver type declares
static members.

```csharp
public static class EnumerableExtensions
{
    extension<TSource>(IEnumerable<TSource> source)
    {
        public bool IsEmpty => !source.Any();
    }

    extension<TSource>(IEnumerable<TSource>)
    {
        public static IEnumerable<TSource> Identity => [];
    }
}
```

Call the static member through the receiver type: `IEnumerable<int>.Identity`.
Call the instance member on a value: `numbers.IsEmpty`.

References:
- https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/extension
- https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/proposals/csharp-14.0/extensions

## `field` backed properties

The `field` contextual keyword refers to a compiler-synthesized backing field
inside a property accessor. One or both accessors can have a body. A
non-nullable property needs `required` (or a nullable type) to satisfy nullable
analysis.

```csharp
public class Person
{
    public required string Name
    {
        get;
        set => field = value?.Trim() ?? string.Empty;
    }
}
```

Use `field` instead of declaring a private backing field manually. Use `@field`
or `this.field` only to disambiguate an existing symbol named `field`.

Reference:
https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/field

## Null-conditional assignment

`?.` and `?[]` can appear on the left side of `=` and compound assignments. The
right side is evaluated only when the receiver is not null. `++` and `--` are
not allowed.

```csharp
customer?.Order = GetCurrentOrder();
cache?[key] += 1;
```

Reference:
https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/member-access-operators#null-conditional-operators--and-

## `nameof` with unbound generic types

The argument may be an unbound generic type.

```csharp
var name = nameof(List<>); // "List"
```

Reference:
https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/nameof

## Implicit span conversions

C# 14 gives `Span<T>` and `ReadOnlySpan<T>` first-class support: they can be
extension method receivers, compose with other conversions, and participate in
generic type inference.

```csharp
static T First<T>(ReadOnlySpan<T> source) => source[0];

int[] array = [1, 2, 3];
Span<int> span = array;
var first = First(span); // ReadOnlySpan<T> inferred from Span<int>
```

References:
- https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/built-in-types
- https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/proposals/csharp-14.0/first-class-span-types

## Simple lambda parameters with modifiers

Parameters such as `scoped`, `ref`, `in`, `out`, and `ref readonly` can be added
without declaring every parameter's type. `params` still requires explicit
parameter types.

```csharp
TryParse<int> parse = (text, out result) => int.TryParse(text, out result);
```

Reference:
https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/lambda-expressions#input-parameters-of-a-lambda-expression

## Partial constructors and events

Instance constructors and events can be partial: exactly one defining and one
implementing declaration. Only the implementing constructor may use `this()` /
`base()`. The implementing event must provide `add` and `remove`; the defining
declaration is field-like.

```csharp
public partial class Widget
{
    public partial Widget(string name);
    public string Name { get; } = "";
    public partial event EventHandler? Changed;
}

public partial class Widget
{
    private EventHandler? _changed;

    public partial Widget(string name) => Name = name;

    public partial event EventHandler? Changed
    {
        add => _changed += value;
        remove => _changed -= value;
    }

    public void Raise() => _changed?.Invoke(this, EventArgs.Empty);
}
```

Reference: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/partial-member

## User-defined compound assignment operators

A type can implement compound assignment in place by declaring a `void` instance
operator. Instance `++` and `--` operators work the same way. The compiler
prefers these over the static binary operator plus assignment.

```csharp
public class Accumulator(int value)
{
    public int Value { get; private set; } = value;

    public void operator +=(int amount) => Value += amount;

    public void operator ++() => Value++;
}
```

Reference:
https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/proposals/csharp-14.0/user-defined-compound-assignment

## Preprocessor directives for file-based apps

Single-file programs can declare packages, the SDK, and other properties with
directives such as `#:package`, `#:sdk`, and `#:property`.

```csharp
#:package Newtonsoft.Json@13.0.3
```

Reference:
https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/preprocessor-directives#file-based-apps
