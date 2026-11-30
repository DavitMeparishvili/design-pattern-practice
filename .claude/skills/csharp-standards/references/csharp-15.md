# C# 15 reference

Ships with **.NET 11** (the .NET 11 SDK is required). Available in this repo
(`net11.0`, SDK 11.0.100). C# 15 is the default language version for projects
that target `net11.0`. The runnable versions live in
`src/MyApp/Examples/CSharp15Examples.cs`.

Official page:
https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-15

Only the memory-safety feature is preview; everything else below is stable.

## Collection expression arguments

A `with(...)` element as the first element passes constructor or factory
arguments to the collection being built.

```csharp
string[] values = ["one", "two", "three"];

List<string> names = [with(capacity: values.Length * 2), .. values];

HashSet<string> set = [with(StringComparer.OrdinalIgnoreCase), "Hello", "HELLO", "hello"];
// one element: all three are equal under OrdinalIgnoreCase
```

References:
- https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/collection-expressions#collection-expression-arguments
- https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/proposals/csharp-15.0/collection-expression-arguments

## Union types

`union` declares a type whose value is one of several case types. Each case type
converts implicitly to the union, and `switch` expressions are checked for
exhaustiveness.

```csharp
public record class Cat(string Name);
public record class Dog(string Name);
public record class Bird(string Name);

public union Pet(Cat, Dog, Bird);

Pet pet = new Dog("Rex");
string name = pet switch
{
    Dog d => d.Name,
    Cat c => c.Name,
    Bird b => b.Name,
};
```

References:
- https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/union
- https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/proposals/csharp-15.0/unions

## Closed hierarchies

The `closed` modifier limits derivation to the declaring assembly and fixes the
set of direct descendants. A closed class is implicitly abstract and cannot be
`sealed`, `static`, or explicitly `abstract`. Exhaustiveness is not transitive:
mark intermediate descendants `closed` too.

```csharp
public closed record class GateState;
public record class Closed : GateState;
public record class Open(float Percent) : GateState;

string Describe(GateState state) => state switch
{
    Closed => "closed",
    Open(var percent) => $"{percent}% open",
};
```

References:
- https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/closed
- https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/patterns#closed-hierarchy-patterns
- https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/proposals/csharp-15.0/closed-hierarchies

## Extension indexers

Indexers can be declared in an `extension` block. Because indexers are instance
members, the block needs a named receiver parameter.

```csharp
public static class SequenceIndexer
{
    extension(IEnumerable<int> sequence)
    {
        public int this[int index] => sequence.ElementAt(index);
    }
}

IEnumerable<int> numbers = Enumerable.Range(1, 10);
int third = numbers[2];
```

References:
- https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/extension#extension-indexers
- https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/proposals/csharp-15.0/extension-indexers

## Labeled `break` and `continue`

`break` and `continue` can name a label on an enclosing loop or `switch`
statement, replacing boolean flags and `goto` workarounds. Place the label
directly on the target statement. Without a label, behavior is unchanged.

```csharp
outer:
for (var row = 0; row < grid.Height; row++)
{
    for (var column = 0; column < grid.Width; column++)
    {
        if (grid[row, column].IsBlocked)
        {
            continue outer;
        }

        if (grid[row, column].IsGoal)
        {
            break outer;
        }
    }
}
```

References:
- https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/jump-statements
- https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/proposals/csharp-15.0/labeled-break-continue

## Non-virtual static interface members on older runtimes

An interface can declare and use a non-virtual static member even when the
target runtime has no default interface implementations. Instance default
implementations, `static abstract`/`static virtual`, and protected interface
members still need runtime support.

```csharp
public interface IMeasurement
{
    public static double ToMeters(double centimeters) => centimeters / 100;
}

var meters = IMeasurement.ToMeters(250);
```

Reference:
https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/interface#static-interface-members-and-runtime-support

## Memory safety — PREVIEW, DO NOT USE

This is a preview feature. It requires `<LangVersion>preview</LangVersion>`, and
the updated rules also need the `updated-memory-safety-rules` compiler feature.
This repo forbids preview, so **do not use any of it**:

- `unsafe(expression)`
- the `safe` contextual keyword
- the pointer relaxations for address-of, `fixed`, `stackalloc`, and `sizeof`
- the `requires-unsafe` caller model

It is documented here only so it is recognized and avoided.

References:
- https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/unsafe-code
- https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/proposals/unsafe-evolution
