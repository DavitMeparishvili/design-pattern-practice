# C# 13 reference

Ships with **.NET 9**. Available in this repo (`net11.0`). The runnable versions
live in `src/MyApp/Examples/CSharp13Examples.cs`.

Official page:
https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-13

## `params` collections

`params` works with `Span<T>`, `ReadOnlySpan<T>`, and any collection type that
implements `IEnumerable<T>` with an `Add` method. Interfaces including
`IEnumerable<T>`, `IReadOnlyList<T>`, `IList<T>`, `ICollection<T>`, and
`IReadOnlyCollection<T>` are also allowed.

```csharp
public void Concat<T>(params ReadOnlySpan<T> items)
{
    foreach (var item in items)
    {
        Console.Write(item);
    }
}
```

Reference:
https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-specification/classes#15624-parameter-collections

## New lock type

`System.Threading.Lock` uses `Lock.EnterScope()`, which returns a `ref struct`
that disposes out of the exclusive scope. The `lock` statement recognizes a
`Lock` target and uses the newer API automatically.

```csharp
Lock gate = new();
lock (gate)
{
    // exclusive scope
}
```

Reference: https://learn.microsoft.com/en-us/dotnet/api/system.threading.lock

## `\e` escape sequence

`\e` is the ESCAPE character, U+001B. Prefer it over `\u001b` and especially over
`\x1b`, which can absorb following hexadecimal digits.

```csharp
char escape = '\e';
```

Reference:
https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-specification/lexical-structure#6455-character-literals

## Method group natural type improvements

Overload resolution now prunes inapplicable candidates (for example generic
methods with the wrong arity or unsatisfied constraints) at each scope before
determining a method group's natural type. This is a compiler behavior change;
there is no new syntax.

Reference:
https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-specification/expressions#12228-anonymous-function-type

## Implicit index access in object initializers

The from-the-end operator `^` is allowed inside an object initializer for
single-dimensional collections.

```csharp
var countdown = new TimerRemaining
{
    Buffer =
    {
        [^1] = 0,
        [^2] = 1,
    },
};
```

Reference:
https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/object-and-collection-initializers

## `ref` and `unsafe` in iterators and `async` methods

Iterator and `async` methods can declare `ref` locals and `ref struct` locals.
They cannot be used across `await` or `yield return` boundaries. `unsafe`
contexts are allowed in iterators, but `yield return` / `yield break` must stay
in safe contexts.

```csharp
IEnumerable<int> Numbers()
{
    ReadOnlySpan<int> values = [1, 2, 3];
    yield return values.Length; // the span is not used across the yield
}
```

## `ref struct` interfaces

A `ref struct` can implement an interface without a boxing conversion. Explicit
interface implementations are reachable only through a type parameter with
`allows ref struct`. All interface members, including default implementations,
must be implemented.

```csharp
public interface IBox
{
    string Describe();
}

public ref struct SpanBox : IBox
{
    public string Describe() => "span box";
}
```

Reference:
https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/ref-struct#restrictions-for-ref-struct-types-that-implement-an-interface

## `allows ref struct` anti-constraint

Generic type parameters can accept `ref struct` type arguments. The anti-
constraint must be the **last** constraint in the clause.

```csharp
static string Describe<T>(T value)
    where T : IBox, allows ref struct => value.Describe();
```

Reference:
https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/generics/constraints-on-type-parameters#allows-ref-struct

## Partial properties and indexers

Declare one defining declaration (no body) and one implementing declaration
(with accessors). Auto-properties cannot be the implementing declaration.

```csharp
public partial class C
{
    public partial string Name { get; set; }
}

public partial class C
{
    public partial string Name
    {
        get => _name;
        set => _name = value;
    }

    private string _name = "";
}
```

Reference: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/partial-member

## Overload resolution priority

`[OverloadResolutionPriority(n)]` makes the compiler prefer an overload with a
higher value. Intended for library authors adding a better overload without
breaking callers.

```csharp
public static class Picker
{
    [OverloadResolutionPriority(1)]
    public static string Pick(int value) => "int";

    public static string Pick(object value) => "object";
}
```

Reference:
https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/attributes/general#overloadresolutionpriority-attribute

## `field` keyword (preview in C# 13, stable in C# 14)

C# 13 introduced `field` as a preview feature; it became stable in C# 14. See
`csharp-14.md` for the usable form. Do not use the C# 13 preview form here.

Reference:
https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/proposals/csharp-14.0/field-keyword
