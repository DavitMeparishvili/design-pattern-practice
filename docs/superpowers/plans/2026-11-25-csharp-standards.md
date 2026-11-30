# C# Standards and Minimal Scaffold Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Turn the tiny `net10.0` console app into a `net11.0` C# 15 project with a layered Claude Code standards setup, mechanical enforcement, and navigable runnable examples of every C# 13/14/15 feature.

**Architecture:** Four standards layers with distinct jobs — `CLAUDE.md` (always-on index), `.claude/rules/csharp.md` (path-scoped musts), `.claude/skills/csharp-standards/` (on-demand catalog), `docs/standards/csharp.md` (rationale). Mechanical enforcement lives in `Directory.Build.props` and `.editorconfig`. The app moves to `src/MyApp/` with a menu dispatching to one examples file per C# version.

**Tech Stack:** .NET 11 SDK 11.0.100, C# 15, MSBuild, `dotnet format`, Claude Code project rules/skills.

**Spec:** `docs/superpowers/specs/2026-11-25-csharp-standards-design.md`

## Global Constraints

- Target `net11.0`; C# 15 is the default language version. Never lower `LangVersion`.
- Stable C# 13/14/15 features only. Never `<LangVersion>preview</LangVersion>`.
- `TreatWarningsAsErrors=true` after Task 3; builds must end with 0 warnings, 0 errors.
- `CLAUDE.md` < 200 lines; `SKILL.md` < 500 lines.
- No `git init`, no CI, no test project, no hooks, no `.claude/settings.json`.
- The repo is **not** a git repository: skip every commit step; verify instead.
- Windows paths; PowerShell primary. Use `dotnet` CLI for all build/format/run checks.

## Review Focus

- **Fresh-session activation:** path-scoped rule/skill frontmatter must be valid, or none of the behavioral goal works. Verified by `claude plugin validate .claude/skills` plus a fresh-session smoke test.
- **Format-rule contradiction:** runnable "old way" code would fail build or be rewritten by `dotnet format`. Old forms live only in comments.
- **C# 15 feature gaps:** a documented stable feature may be missing from SDK 11.0.100. Build catches it; drop the example and annotate the reference row.
- **Analyzer noise under warnings-as-errors:** new analyzers may fail the build. Fix, or downgrade the single rule in `.editorconfig` with a comment.
- **Runtime failure in examples:** `dotnet run` option `0` must complete without an unhandled exception.

---

### Task 1: Move the project into the solution layout

**Files:**
- Create: `MyApp.slnx`, `global.json`, `.gitignore`
- Create: `src/MyApp/MyApp.csproj`
- Move: `Program.cs` → `src/MyApp/Program.cs`; `MyApp.csproj` → `src/MyApp/MyApp.csproj`
- Delete: root `bin/`, root `obj/`

**Interfaces:**
- Produces: `src/MyApp/MyApp.csproj` (`OutputType=Exe`, `TargetFramework=net11.0`), solution entry `MyApp.slnx`.

- [ ] **Step 1: Create the solution and folders**

Run:
```powershell
dotnet new sln --format slnx -n MyApp
New-Item -ItemType Directory -Force src\MyApp | Out-Null
```
Expected: `MyApp.slnx` created.

- [ ] **Step 2: Move the project and remove stale artifacts**

Move `Program.cs` and `MyApp.csproj` into `src/MyApp/`, delete root `bin/` and `obj/`, then run:
```powershell
dotnet sln MyApp.slnx add src\MyApp\MyApp.csproj
```
Expected: "Project `src\MyApp\MyApp.csproj` added to the solution."

- [ ] **Step 3: Write `global.json`**

```json
{
  "sdk": {
    "version": "11.0.100",
    "rollForward": "latestFeature"
  }
}
```

- [ ] **Step 4: Write `.gitignore`**

Standard .NET ignores: `bin/`, `obj/`, `.vs/`, `*.user`, `TestResults/`, `.idea/`.

- [ ] **Step 5: Verify the build from the new layout**

Run: `dotnet build MyApp.slnx --nologo`
Expected: `Build succeeded.` (the `CS8321` warning is allowed until Task 2).

---

### Task 2: Program menu and string exercises

**Files:**
- Create: `src/MyApp/Examples/StringExercises.cs`
- Modify: `src/MyApp/Program.cs` (replace top-level code with menu)

**Interfaces:**
- Produces: `MyApp.Examples.StringExercises.Run()`, `MergeAlternately(string, string) -> string`, `GcdOfStrings(string, string) -> string`.
- Consumes (future tasks): each examples class exposes `public static void Run()`.

- [ ] **Step 1: Create `StringExercises` with the original logic**

Move the two local functions verbatim as public static methods on
`public static class StringExercises` in `namespace MyApp.Examples;`.
`Run()` calls both and prints the results:

```csharp
Console.WriteLine(GcdOfStrings("ABCABC", "ABC"));
Console.WriteLine(MergeAlternately("abc", "xyz"));
```

- [ ] **Step 2: Write the menu in `Program.cs`**

```csharp
using MyApp.Examples;

var options = new (string Key, string Label, Action Run)[]
{
    ("1", "C# 13 features", CSharp13Examples.Run),
    ("2", "C# 14 features", CSharp14Examples.Run),
    ("3", "C# 15 features", CSharp15Examples.Run),
    ("4", "Modern idioms", ModernIdioms.Run),
    ("5", "String exercises", StringExercises.Run),
    ("0", "Run all", () => { CSharp13Examples.Run(); CSharp14Examples.Run(); CSharp15Examples.Run(); ModernIdioms.Run(); StringExercises.Run(); }),
};
```

Print a header, each `Key  Label`, read one line, dispatch a match, print usage on
unknown/empty input. Print a blank line between groups. No loop, no `ReadKey`.
Temporary stubs for classes that do not exist yet would not compile, so create
empty skeleton classes in Task 4 before wiring their keys — for this task, wire
only `5` and verify.

- [ ] **Step 3: Verify**

Run: `dotnet build MyApp.slnx --nologo` → `Build succeeded.`, 0 warnings.
Run: `dotnet run --project src\MyApp` with input `5` → prints both results.

---

### Task 3: Mechanical enforcement

**Files:**
- Create: `Directory.Build.props`, `.editorconfig`
- Modify: `src/MyApp/MyApp.csproj` (remove duplicated properties)

**Interfaces:**
- Produces: repo-wide `Nullable`, `ImplicitUsings`, `LangVersion=15`, `AnalysisLevel=latest`, `EnforceCodeStyleInBuild`, `TreatWarningsAsErrors`.

- [ ] **Step 1: Write `Directory.Build.props`**

```xml
<Project>
  <PropertyGroup>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <LangVersion>15</LangVersion>
    <AnalysisLevel>latest</AnalysisLevel>
    <EnforceCodeStyleInBuild>true</EnforceCodeStyleInBuild>
    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
  </PropertyGroup>
</Project>
```

- [ ] **Step 2: Reduce `MyApp.csproj` to project-specific settings**

Keep only `OutputType` and `TargetFramework`; remove `ImplicitUsings`/`Nullable`.

- [ ] **Step 3: Write `.editorconfig`**

`root = true`; UTF-8; CRLF; final newline; trim trailing whitespace; 4-space `*.cs`,
2-space for JSON/XML/props. C# preferences: file-scoped namespaces, collection
expressions, primary constructors, `var` when apparent, expression bodies.
Raise to `warning`: `IDE0005`, `IDE0161`, `IDE0290`, `IDE0300`, `IDE0305`.

- [ ] **Step 4: Verify enforcement**

Run: `dotnet build MyApp.slnx --nologo` → 0 warnings, 0 errors.
Run: `dotnet format MyApp.slnx` then `dotnet format MyApp.slnx --verify-no-changes`
→ no output, exit 0. If an analyzer rule fails the build and is genuinely
undesirable for this repo, downgrade that single rule in `.editorconfig` with a
comment; do not disable `TreatWarningsAsErrors`.

---

### Task 4: C# 13 examples

**Files:**
- Create: `src/MyApp/Examples/CSharp13Examples.cs`
- Modify: `src/MyApp/Program.cs` (add key `1`)

**Interfaces:**
- Produces: `MyApp.Examples.CSharp13Examples.Run()`.

- [ ] **Step 1: Implement the class with one method per feature**

`namespace MyApp.Examples;`, `using System.Threading;`,
`using System.Runtime.CompilerServices;`. Features, each printing a result:
`params ReadOnlySpan<T>`; `System.Threading.Lock` with `lock`; `\e`; partial
properties; implicit `^` index in an object initializer; `ref struct` interface
plus `allows ref struct` (constraint must be **last**: `where T : IBoxy, allows ref struct`);
`OverloadResolutionPriority`.
`Run()` calls the demo methods in order.

- [ ] **Step 2: Verify**

Run: `dotnet build MyApp.slnx --nologo` → 0 warnings.
Run: `dotnet run --project src\MyApp` input `1` → prints each result, no exception.

---

### Task 5: C# 14 examples

**Files:**
- Create: `src/MyApp/Examples/CSharp14Examples.cs`
- Modify: `src/MyApp/Program.cs` (add key `2`)

**Interfaces:**
- Produces: `MyApp.Examples.CSharp14Examples.Run()`.

- [ ] **Step 1: Implement the class**

Features: `field` keyword (non-nullable property needs `required` to avoid
`CS9264`); extension instance property and static extension member (call static
via `IEnumerable<int>.Identity`); null-conditional assignment; `nameof(List<>)`;
simple lambda parameter modifiers; partial constructor and partial event (raise
through the backing delegate in the implementing part, not the declaring part);
user-defined compound assignment and instance increment (`public void operator +=(int)`);
span inference (`First(Span<int>)` binding to `ReadOnlySpan<T>`).

- [ ] **Step 2: Verify**

Run: `dotnet build MyApp.slnx --nologo` → 0 warnings.
Run: `dotnet run --project src\MyApp` input `2` → prints each result, no exception.

---

### Task 6: C# 15 examples

**Files:**
- Create: `src/MyApp/Examples/CSharp15Examples.cs`
- Modify: `src/MyApp/Program.cs` (add key `3`)

**Interfaces:**
- Produces: `MyApp.Examples.CSharp15Examples.Run()`.

- [ ] **Step 1: Implement the class**

Features, all verified against SDK 11.0.100: collection expression arguments
(`[with(capacity: ...), .. values]`); union types (`public union Pet(Cat, Dog, Bird);`)
with exhaustive `switch`; closed hierarchies (`closed record class`) with
exhaustive `switch`; extension indexers; labeled `break`/`continue`; static
interface member. Add a comment stating the memory-safety preview is intentionally
excluded (requires `LangVersion=preview`).

- [ ] **Step 2: Verify**

Run: `dotnet build MyApp.slnx --nologo` → 0 warnings.
Run: `dotnet run --project src\MyApp` input `3` → prints each result, no exception.

---

### Task 7: Modern idioms

**Files:**
- Create: `src/MyApp/Examples/ModernIdioms.cs`
- Modify: `src/MyApp/Program.cs` (add key `4`)

**Interfaces:**
- Produces: `MyApp.Examples.ModernIdioms.Run()`.

- [ ] **Step 1: Implement the class**

Pairs: `new List<T>()` → collection expression; explicit backing field → `field`;
`new[] { ... }` → `[...]`; block namespace → file-scoped; null-guard assignment →
`?.` assignment; manual extension method → extension member; constructor
boilerplate → primary constructor; `switch` statement → `switch` expression.
**Old forms appear only in comments**, never in compiled code, so analyzers and
`dotnet format` stay green.

- [ ] **Step 2: Verify**

Run: `dotnet build MyApp.slnx --nologo` → 0 warnings.
Run: `dotnet run --project src\MyApp` input `4` → prints each result, no exception.
Run: `dotnet format MyApp.slnx --verify-no-changes` → exit 0.

---

### Task 8: Always-on layers (`CLAUDE.md`, rule, rationale doc)

**Files:**
- Create: `CLAUDE.md` (< 200 lines)
- Create: `.claude/rules/csharp.md`
- Create: `docs/standards/csharp.md`

**Interfaces:**
- Produces: the always-loaded project index, the path-scoped musts, and the human
  rationale/scaling guide referenced by `CLAUDE.md`.

- [ ] **Step 1: Write `CLAUDE.md`**

Sections: what MyApp is (`net11.0`, C# 15) with a compact layout tree; commands
(`dotnet build MyApp.slnx`, `dotnet run --project src/MyApp`, `dotnet format MyApp.slnx`);
non-negotiables (language version, warnings-as-errors, format before done, no
`bin/`/`obj/` edits, no preview features); the **six required idioms** (collection
expressions, primary constructors, `field`, file-scoped namespaces, `?.`
assignment, pattern-matching `switch`); a four-row standards map with load timing;
workflow and where to add a new rule; links to the skill, references, and the
Microsoft C# 13/14/15 pages.

- [ ] **Step 2: Write `.claude/rules/csharp.md`**

Frontmatter:
```yaml
---
paths:
  - "**/*.cs"
  - "**/*.csproj"
---
```
Body under 40 lines: target `net11.0`/C# 15; use stable C# 13/14/15 features;
never `LangVersion=preview`; the required idioms; build must be warning-free; run
`dotnet format`; pointer to the skill.

- [ ] **Step 3: Write `docs/standards/csharp.md`**

Layered model and context cost; what enforcement guarantees; decision tree for
adding a rule (compiler/analyzer → rule → skill → docs); decision log (C# 15
ceiling, warnings-as-errors, preview policy, no CI yet); the fresh-session smoke
test checklist; scaling path (multi-project, tests, git + CI, hooks, plugin).

- [ ] **Step 4: Verify**

Run: `(Get-Content CLAUDE.md | Measure-Object -Line).Lines` → < 200.
Confirm the YAML opens on line 1 and is well-formed.

---

### Task 9: Skill and per-version catalogs

**Files:**
- Create: `.claude/skills/csharp-standards/SKILL.md` (< 500 lines)
- Create: `.claude/skills/csharp-standards/references/csharp-13.md`, `csharp-14.md`, `csharp-15.md`

**Interfaces:**
- Produces: auto-activating skill `csharp-standards` with supporting reference files.

- [ ] **Step 1: Write `SKILL.md`**

Frontmatter (line 1 is `---`):
```yaml
---
name: csharp-standards
description: C# 13/14/15 coding standards for this repo (.NET 11). Use whenever writing, reviewing, or refactoring C# code, choosing language features, or modernizing older C# patterns.
paths:
  - "**/*.cs"
  - "**/*.csproj"
---
```
Body: version map; house rules; a compact feature lookup table by version; the
old → new idiom table; explicitly forbidden items (preview, memory-safety preview);
where the runnable examples live; pointers to the three reference files.

- [ ] **Step 2: Write the three reference catalogs**

Mirror the official "What's new" pages: every feature, a short example, the
required .NET version, official link and spec link. Preview features are marked
**"preview — do not use"** with no runnable example. Any feature not available in
SDK 11.0.100 keeps its row with a "not available in this SDK" note and no runnable
example. Use the fetched facts: C# 13 → .NET 9, C# 14 → .NET 10, C# 15 → .NET 11.

- [ ] **Step 3: Verify**

Run: `(Get-Content .claude/skills/csharp-standards/SKILL.md | Measure-Object -Line).Lines` → < 500.
If available, run: `claude plugin validate .claude/skills`.
Expected: frontmatter accepted, no parse errors.

---

### Task 10: End-to-end verification

**Files:**
- Modify: `docs/standards/csharp.md` only if a verification reveals a needed note.

- [ ] **Step 1: Clean build**

Run: `dotnet build MyApp.slnx --nologo` → 0 warnings, 0 errors.

- [ ] **Step 2: Format check**

Run: `dotnet format MyApp.slnx --verify-no-changes` → exit 0, no output.

- [ ] **Step 3: Run every group**

Run: `dotnet run --project src\MyApp` for inputs `1`, `2`, `3`, `4`, `5`, and `0`
→ each exits without an unhandled exception; `0` runs all groups.

- [ ] **Step 4: Confirm no stale artifacts**

Run: `Get-ChildItem -Recurse -Directory -Filter obj` and the same for `bin`; the
only hits are under `src\MyApp\` and no `net10.0` path remains.

- [ ] **Step 5: Activation smoke test**

From a fresh session, "add a C# method that returns the first even number" and
confirm the rule/skill applied (frontmatter valid; idiomatic C# 15). Record the
result in `docs/standards/csharp.md`.

---

## Self-Review

- **Spec coverage:** every file in sections 6–7 maps to Task 1–9; verification
  steps 1–7 map to Task 10; the design-time spike gotchas are applied in Tasks 4–6.
- **Step scan:** no TBDs; every verification has a command and expected output.
- **Type consistency:** all example classes expose `public static void Run()`;
  menu keys `1`–`5`, `0`; `StringExercises` method signatures match the original local functions.
- **Review Focus:** activation → Task 9 Step 3 + Task 10 Step 5; format
  contradiction → Task 7 (comments only); SDK gaps → Tasks 4–6 builds; analyzer
  noise → Task 3 Step 4; runtime → Task 10 Step 3.
- **Proportion:** the plan is shorter than the spec and carries no full class bodies.
