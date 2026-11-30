# Design Pattern Practice

A small .NET 11 / C# 15 console app for working through *Head First Design
Patterns* (2nd edition) one chapter at a time. Each pattern lives in its own
folder with a runnable demo, and each chapter ships with a written task and a
verification checklist.

The repo also doubles as a modern C# reference: nullable enabled, analyzers on,
warnings treated as errors, and `dotnet format` enforced by habit.

## Chapters

| # | Pattern | Folder | Status |
|---|---|---|---|
| 1 | Strategy | `src/MyApp/Strategy/` | Complete |
| 2 | Observer | `src/MyApp/Observer/` | Complete |
| 3 | Decorator | — | Next |
| 4-13 | Factory, Singleton, Command, Adapter/Facade, Template Method, Iterator/Composite, State, Proxy, Compound, remaining GoF patterns | — | Planned |

Each completed folder contains the pattern implementation, a runnable
`*Example.cs`, and a `TASK.md` describing the exercise.

## Run

Requires the .NET SDK pinned in `global.json` (SDK 11.0.100; `net11.0`, C# 15).

```powershell
dotnet build MyApp.slnx
dotnet run --project src/MyApp
```

Menu:

```text
1  C# 13 features
2  C# 14 features
3  C# 15 features
4  Modern idioms
5  String exercises
6  Strategy pattern (ch. 1)
7  Observer pattern (ch. 2)
0  Run all
```

Quality gates:

```powershell
dotnet format MyApp.slnx
dotnet build MyApp.slnx --no-incremental
```

## Layout

```text
MyApp.slnx
Directory.Build.props        target framework, C# 15, analyzers, warnings-as-errors
.editorconfig                style and analyzer severities
src/MyApp/
  Program.cs                 menu
  Examples/                  C# 13/14/15 features, modern idioms, string exercises
  Strategy/                  chapter 1 (SimUDuck)
  Observer/                  chapter 2 (weather station)
.claude/
  rules/csharp.md            short C# musts
  skills/csharp-standards/   C# 13-15 feature catalog
  skills/design-pattern-chapters/  chapter task workflow
  skills/design-pattern-grading/   100-point rubric for scoring work
docs/standards/              rationale and decision log
```

## The chapter workflow

1. **Task** - explain the chapter's problem and pattern, write `TASK.md`, and
   scaffold compiling boilerplate.
2. **Implement** - fill in the pattern, wire it into the menu, keep the build
   warning-free.
3. **Verify** - `dotnet format`, a forced rebuild, and run the menu option.
4. **Score** - a 100-point rubric: architecture 40, required functionality 25,
   build and C# standards 20, demo and verification 15.

The `.claude/` skills automate this in Claude Code; the app itself has no
runtime dependency on them.

## Notes

- These are educational implementations, not production APIs.
- Not affiliated with the authors or publisher of *Head First Design Patterns*;
  no book text is included.
- Several examples deliberately show a naive design first, then the pattern that
  fixes it.
