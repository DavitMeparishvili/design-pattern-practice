---
name: csharp-standards
description: C# 13/14/15 coding standards for this repo (.NET 11). Use whenever writing, reviewing, or refactoring C# code, choosing language features, or modernizing older C# patterns.
paths:
  - "**/*.cs"
  - "**/*.csproj"
---

# C# standards (.NET 11)

This repo targets `net11.0` and compiles **C# 15**. Use the newest stable syntax
that expresses intent more directly. Model training data is thin for C# 13-15;
this catalog is the memory aid. Runnable examples live in
`src/MyApp/Examples/`.

## Version map

| Language | Ships with | Status here |
|---|---|---|
| C# 13 | .NET 9 | available |
| C# 14 | .NET 10 | available |
| C# 15 | .NET 11 | default (`net11.0`) |

## House rules

- Never set `LangVersion` below 15, and never set `preview`.
- Prefer the idioms in the table below; they are enforced by analyzers where
  possible.
- Give a collection expression an explicit target type: `List<int> ids = [];`.
  Do not write `var ids = new List<int>()` or `var items = new[] { 1, 2 }`;
  analyzers cannot rewrite those `var` forms.
- Keep the build warning-free; `TreatWarningsAsErrors` is on.
- Run `dotnet format MyApp.slnx` after edits.
- Preview features are forbidden, including the C# 15 memory-safety preview
  (`unsafe` expressions, `safe`, pointer relaxations).

## Feature lookup

### C# 13 (.NET 9)

| Feature | Use |
|---|---|
| `params` collections | `void Log(params ReadOnlySpan<string> items)` |
| `System.Threading.Lock` | `Lock gate = new(); lock (gate) { ... }` |
| `\e` escape | `'\e'` is U+001B |
| Method group natural type | Overload resolution prunes inapplicable candidates |
| Implicit `^` in initializers | `new T { Items = { [^1] = 0 } }` |
| `ref`/`unsafe` in iterators and async | Allowed, but not across `await`/`yield` |
| `ref struct` interfaces | A `ref struct` can implement an interface (no boxing) |
| `allows ref struct` | `where T : IFoo, allows ref struct` (constraint **last**) |
| Partial properties and indexers | `public partial int Value { get; set; }` |
| `OverloadResolutionPriority` | `[OverloadResolutionPriority(1)]` prefers an overload |

### C# 14 (.NET 10)

| Feature | Use |
|---|---|
| Extension members | `extension<T>(IEnumerable<T> s) { public bool IsEmpty => !s.Any(); }` |
| `field` keyword | `set => field = value ?? throw new ArgumentNullException();` |
| Null-conditional assignment | `customer?.Order = GetOrder();` |
| `nameof` unbound generic | `nameof(List<>)` → `"List"` |
| Span implicit conversions | Spans as receivers, in inference, and composed conversions |
| Simple lambda modifiers | `TryParse<int> p = (text, out result) => ...;` |
| Partial constructors/events | One defining + one implementing declaration |
| User-defined compound assignment | `public void operator +=(int amount) => ...;` |
| File-based app directives | `#:package`, `#:sdk`, etc. for single-file programs |

### C# 15 (.NET 11)

| Feature | Use |
|---|---|
| Collection expression arguments | `[with(capacity: 4), .. items]`; `[with(StringComparer.OrdinalIgnoreCase), ...]` |
| Union types | `public union Pet(Cat, Dog, Bird);` with exhaustive `switch` |
| Closed hierarchies | `public closed record class State;` with exhaustive `switch` |
| Extension indexers | `extension(IEnumerable<int> s) { public int this[int i] => s.ElementAt(i); }` |
| Labeled `break`/`continue` | `continue outer;` / `break outer;` |
| Static interface members on older runtimes | `public static double ToMeters(double cm) => cm / 100;` |
| Memory safety (**preview**) | **Do not use** — requires `LangVersion=preview` |

## Old → new

| Old | New |
|---|---|
| `var list = new List<int>(); list.Add(1);` | `List<int> list = [1];` |
| `private string _name; public string Name { get => _name; set => _name = value; }` | `public string Name { get; set => field = value; }` |
| `new[] { 1, 2, 3 }` | `[1, 2, 3]` |
| block-scoped `namespace X { }` | `namespace X;` |
| `if (x is not null) { x.P = v; }` | `x?.P = v;` |
| `public static bool IsEmpty<T>(this IEnumerable<T> s)` | extension block with an `IsEmpty` property |
| constructor assigning fields | primary constructor |
| `if/else` chain on types | `switch` expression with patterns |
| `params T[]` | `params ReadOnlySpan<T>` |

## Gotchas verified on SDK 11.0.100

- `allows ref struct` must be the **last** constraint:
  `where T : IBox, allows ref struct`.
- Static extension members are called through the receiver type:
  `IEnumerable<int>.Identity`, not `Extensions.Identity`.
- A non-nullable `field`-backed property needs `required` (or a nullable type)
  to satisfy nullable analysis.
- A partial event cannot be raised from its declaring part; raise the backing
  delegate from the implementing part.

## Where to look

Runnable examples (this repo):

- `src/MyApp/Examples/CSharp13Examples.cs`
- `src/MyApp/Examples/CSharp14Examples.cs`
- `src/MyApp/Examples/CSharp15Examples.cs`
- `src/MyApp/Examples/ModernIdioms.cs`

Deep catalogs (read only when the summary is not enough):

- `references/csharp-13.md` — every C# 13 feature, example, official link
- `references/csharp-14.md` — every C# 14 feature, example, official link
- `references/csharp-15.md` — every C# 15 feature, example, official link

Official pages:

- https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-13
- https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-14
- https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-15
