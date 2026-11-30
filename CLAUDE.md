# MyApp

A small .NET console app used to learn modern C# and to serve as the reference
setup for coding standards in this repository.

- **Target:** `net11.0` (SDK 11.0.100), **C# 15** by default
- **App:** `src/MyApp/` — a menu that runs one set of examples per C# version
- **Not a git repository yet**; no CI, tests, or hooks (see `docs/standards/csharp.md`)

## Layout

```text
src/MyApp/
  Program.cs                         menu
  Examples/
    CSharp13Examples.cs              C# 13 features
    CSharp14Examples.cs              C# 14 features
    CSharp15Examples.cs              C# 15 features
    ModernIdioms.cs                  old -> new patterns
    StringExercises.cs               the original exercises
.claude/rules/csharp.md              short musts, loaded on C# file edits
.claude/skills/csharp-standards/     feature catalog, loaded on demand
.claude/skills/design-pattern-chapters/  chapter task workflow for design patterns
.claude/skills/design-pattern-grading/   rubric and scoring workflow for chapters
docs/standards/csharp.md             rationale and scaling guide
Directory.Build.props                language version + analyzers + warnings-as-errors
.editorconfig                        style + analyzer severities
```

## Commands

```powershell
dotnet build MyApp.slnx
dotnet run --project src/MyApp        # choose 1-7 or 0
dotnet format MyApp.slnx              # before calling work done
```

## Non-negotiables

- Target `net11.0` and write **C# 15**. Never lower `LangVersion`.
- Stable C# 13/14/15 features only. Never `LangVersion=preview`; the C# 15
  memory-safety preview is off-limits.
- Builds are warning-free: `TreatWarningsAsErrors` is on. Do not suppress
  warnings to get around it; fix the code or justify a single rule in
  `.editorconfig`. The one existing suppression is `CS1591` (missing XML
  comments), required because docs are generated for `IDE0005`.
- Run `dotnet format MyApp.slnx` after edits. Do not edit `bin/`, `obj/`, or
  generated files.
- Use these idioms by default: collection expressions `[...]`, primary
  constructors, the `field` keyword, file-scoped namespaces, `?.` assignment,
  and pattern-matching `switch` expressions. Declare collection-expression
  targets explicitly (`List<int> ids = [];`), never `var ids = new List<int>()`.

## Standards map

| Layer | Holds | Loads |
|---|---|---|
| `CLAUDE.md` (this file) | project facts, commands, non-negotiables, pointers | every session |
| `.claude/rules/csharp.md` | short musts for C# work | when a `*.cs` / `*.csproj` file is touched |
| `.claude/skills/csharp-standards/` | C# 13/14/15 catalog, idioms, examples | on demand (auto on C# files, or `/csharp-standards`) |
| `.claude/skills/design-pattern-chapters/` | chapter tasks: folder, `TASK.md`, boilerplate, verification | on demand ("chapter N", "verify ch N") |
| `.claude/skills/design-pattern-grading/` | 100-point rubric and evidence rules for scoring chapter work | on demand ("score my work", "rate ch N") |
| `.claude/agents/` | example subagents: review, scan, check running | description always; runs on delegation or `@agent-…` |
| `docs/standards/csharp.md` | rationale, decision log, scaling path | when a human needs the why |

Mechanical enforcement lives outside the model: `Directory.Build.props`
(`LangVersion`, `AnalysisLevel`, `TreatWarningsAsErrors`) and `.editorconfig`
(style, analyzer severities). If a rule can be enforced there, enforce it there.

## Adding a rule

1. Compiler or analyzer can express it → `Directory.Build.props` or `.editorconfig`.
2. Short "always/never" → `.claude/rules/csharp.md`.
3. Needs explanation or examples → the skill (and a reference file).
4. Needs the *why*, or affects more than C# → `docs/standards/csharp.md`.

Before changing an existing standard, read `docs/standards/csharp.md` and add an
entry to its decision log.

## References

- Rationale, decisions, and scaling: `docs/standards/csharp.md`
- Agent examples and guidance: `docs/standards/agents.md`
- C# 13: https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-13
- C# 14: https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-14
- C# 15: https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-15
