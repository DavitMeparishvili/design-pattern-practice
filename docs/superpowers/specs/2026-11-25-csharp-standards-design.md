# Design: C# coding standards, enforcement, and minimal repo scaffold

**Date:** 2026-11-25
**Status:** Proposed — awaiting approval
**Owner:** mefar

## 1. Intent and why

The project is a tiny .NET console app. The goals are:

1. **Behavioral:** make Claude write modern C# by default. C# 13, 14, and 15 are recent
   enough that model training data is thin; without explicit instructions the model
   tends to fall back to older idioms (explicit backing fields, `new List<T>()`,
   `new[] { ... }`, block-scoped namespaces, `if (x != null)` guards before assignment).
2. **Learning:** the owner wants to experience how a mature repository organizes
   instructions and enforcement, not just a minimal `CLAUDE.md`. The file layout,
   the split between rules and reference material, and the mechanical enforcement
   layer are the learning artifacts.

The repo now targets `net11.0` (SDK 11.0.100 installed), where C# 15 is the default
language version. Verified: `dotnet build` succeeds.

## 2. Goals

- A layered standards setup with one job per layer:
  - `CLAUDE.md` — always-on index: project facts, commands, non-negotiables, pointers.
  - `.claude/rules/csharp.md` — short, imperative constraints scoped to C# files.
  - `.claude/skills/csharp-standards/` — on-demand reference catalog for C# 13/14/15.
  - `docs/standards/csharp.md` — the rationale, decision log, and scaling guide.
- Mechanical enforcement independent of the model: `.editorconfig`,
  `Directory.Build.props`, warnings-as-errors, `dotnet format`.
- A minimal but realistic scaffold: solution, `src/`, `global.json`, `.gitignore`,
  and runnable example files organized by C# version.
- Everything readable and navigable by a human.

## 3. Non-goals

- No `git init`, CI workflow, test project, Claude Code hooks, or plugin packaging.
  These are documented as the next scaling steps, not built now.
- No full style guide (naming, layering, architecture). Scope is language-version
  guidance and modern idioms only.
- No preview language features. C# 15 memory-safety preview stays off; it requires
  `<LangVersion>preview</LangVersion>` and changes safety semantics.
- No `.claude/settings.json` permissions/hooks for now.

## 4. Constraints

- Windows 11, PowerShell primary; paths use `\`.
- Installed SDKs: 11.0.100 (default), 10.0.302, 9.0.x, 7.0.404. No git repository.
- C# 15 stable features only; `LangVersion` stays at 15 (never `preview`).
- `CLAUDE.md` under 200 lines; `SKILL.md` under 500 lines (documented guidance).
- Instructions are context, not enforcement; analyzers and builds are enforcement.

## 5. Approaches considered

| Approach | What it is | Why rejected / chosen |
|---|---|---|
| A. Everything in `CLAUDE.md` | One file with policy and the full feature catalog | Catalog loads every session, pushes past the 200-line guidance, dilutes adherence |
| **B. `CLAUDE.md` + skill** | Index in `CLAUDE.md`, detailed catalog in a project skill | **Chosen.** Progressive disclosure; catalog loads only for C# work |
| C. `.claude/rules/` only | Path-scoped rules carry everything | Whole rule file loads on every C# touch; no supporting-file disclosure or `/` command |
| D. B + C | Rules for musts, skill for catalog | Redundant: a skill with `paths` already activates on C# files. Rules stay short and distinct |

Scaffold options considered: layout only, examples only, and layout + examples.
Layout + examples chosen so the owner can navigate both structure and features.

## 6. Target layout

```text
MyApp/
├── MyApp.slnx
├── Directory.Build.props
├── global.json
├── .editorconfig
├── .gitignore
├── CLAUDE.md
├── docs/
│   ├── standards/csharp.md
│   └── superpowers/specs/2026-11-25-csharp-standards-design.md
├── .claude/
│   ├── rules/csharp.md
│   └── skills/csharp-standards/
│       ├── SKILL.md
│       └── references/
│           ├── csharp-13.md
│           ├── csharp-14.md
│           └── csharp-15.md
└── src/
    └── MyApp/
        ├── MyApp.csproj
        ├── Program.cs
        └── Examples/
            ├── StringExercises.cs
            ├── CSharp13Examples.cs
            ├── CSharp14Examples.cs
            ├── CSharp15Examples.cs
            └── ModernIdioms.cs
```

`bin/` and `obj/` from the old root build are leftovers; delete after the move.

## 7. File-by-file design

### `MyApp.slnx`
Created with `dotnet new sln --format slnx -n MyApp` and `dotnet sln add`.
If the SDK rejects `--format slnx`, fall back to a classic `MyApp.sln` and note it
in `docs/standards/csharp.md`.

### `global.json`
Pin the SDK feature band, allow newer feature bands on other machines:

```json
{
  "sdk": {
    "version": "11.0.100",
    "rollForward": "latestFeature"
  }
}
```

### `Directory.Build.props` (repo root)
Applies to every project added later. Move shared settings out of the csproj:

- `TargetFramework` stays in the csproj (per-project).
- `Nullable=enable`, `ImplicitUsings=enable`.
- `LangVersion=15` (explicit guardrail; `net11.0` already defaults to it).
- `AnalysisLevel=latest`, `EnforceCodeStyleInBuild=true`.
- `TreatWarningsAsErrors=true`.

If a default analyzer rule is too noisy for this small project, downgrade that one
rule in `.editorconfig` with a comment explaining why. Do not turn off
warnings-as-errors.

### `.editorconfig`
- `root = true`, UTF-8, LF (the authoring tools write LF; `dotnet format`
  enforces whatever is set), final newline, trim trailing whitespace.
- 4-space indent for `*.cs`, 2 spaces for `*.{json,xml,csproj,props,editorconfig}`.
- C# style preferences aligned with C# 13–15: file-scoped namespaces,
  collection expressions, primary constructors, `var` when the type is apparent,
  expression-bodied members where clear.
- Key IDE analyzers raised to `warning` so `TreatWarningsAsErrors` makes them real:
  `IDE0005` (unused usings), `IDE0161` (file-scoped namespace),
  `IDE0290` (primary constructor), `IDE0300`/`IDE0305` (collection expressions).
  Everything is auto-fixable with `dotnet format`.
- No `csharp_style_prefer_field_keyword`-style setting is assumed; if the IDE does
  not ship one in SDK 11, the `field` preference lives in the rule/skill text only.

### `src/MyApp/MyApp.csproj`
Keep `OutputType=Exe` and `TargetFramework=net11.0`. Remove the properties now in
`Directory.Build.props`. No packages.

### `src/MyApp/Program.cs`
Top-level statements replaced with a small navigable menu:

```text
MyApp — C# 13/14/15 examples
1  C# 13 features
2  C# 14 features
3  C# 15 features
4  Modern idioms
5  String exercises (moved from the original Program.cs)
0  Run all
```

Reads a line, dispatches to `Examples.<Class>.Run()`, prints a section header and
blank line between groups. Unknown input prints usage. No interactive `ReadKey`,
so it still works when run non-interactively.

### `src/MyApp/Examples/StringExercises.cs`
The original `GcdOfStrings` and `MergeAlternately` local functions move here as
`public static` methods on `StringExercises`. Logic is preserved, not rewritten.
`Run()` calls both so neither is unused (this removes `CS8321`). `GcdOfStrings`
keeps its current `OrdinalIgnoreCase` comparison; behavior changes are out of scope.

### `src/MyApp/Examples/CSharp13Examples.cs`
`namespace MyApp.Examples;` with `Run()` and static demo methods covering:
- `params` collections (`params ReadOnlySpan<T>`)
- `System.Threading.Lock` with `lock`
- `\e` escape sequence
- partial properties (declare + implement across partial types in one file)
- implicit `^` index in a collection initializer
- `ref struct` implementing an interface and `allows ref struct`
- `OverloadResolutionPriority` (small, self-contained example)

### `src/MyApp/Examples/CSharp14Examples.cs`
- `field` keyword property (validation + lazy init)
- extension members: instance property, static extension member
- null-conditional assignment (`customer?.Order = ...`)
- `nameof(List<>)`
- span implicit conversions (e.g. `ReadOnlySpan<char>` from a string literal helper)
- simple lambda parameter modifiers (`(text, out result) => ...`)
- partial constructor and partial event
- user-defined compound assignment

### `src/MyApp/Examples/CSharp15Examples.cs`
- collection expression arguments (`[with(capacity: ...), .. values]`,
  `[with(StringComparer.OrdinalIgnoreCase), ...]`)
- union types (`union Pet(Cat, Dog, Bird);`) with an exhaustive `switch`
- closed hierarchies (`closed record class`) with exhaustive `switch`
- extension indexers
- labeled `break` / `continue`
- non-virtual static interface member
- Memory-safety preview explicitly excluded (comment explains why)

### `src/MyApp/Examples/ModernIdioms.cs`
"Old way → new way" pairs that are the most common model regressions:
`new List<T>()` → collection expression; explicit backing field → `field`;
`new[] { ... }` → `[...]`; block namespace → file-scoped; null-guard assignment →
`?.` assignment; manual extension method → extension member; `class` with
constructor boilerplate → primary constructor. Each method prints or returns the
result, and the file is the primary teaching artifact.

**Decision (reviewer question 1):** the "old way" halves exist only in comments
(and in the printed explanation). Every line of real, compiled code uses the new
form. This keeps `TreatWarningsAsErrors`, the IDE analyzer rules, and
`dotnet format --verify-no-changes` all green without weakening enforcement.

### `.claude/rules/csharp.md`
Frontmatter:

```yaml
---
paths:
  - "**/*.cs"
  - "**/*.csproj"
---
```

Body, under ~40 lines:
- The repo targets `net11.0`; write C# 15, never downgrade `LangVersion`.
- Use stable C# 13/14/15 features when they express intent better; do not write
  pre-C#-12 patterns.
- Never enable `LangVersion=preview` or use preview-only features without explicit
  approval.
- Required idioms: file-scoped namespaces, collection expressions, primary
  constructors where they fit, `field` over explicit backing fields, `?.`
  assignment, pattern-matching `switch` expressions, nullable annotations.
- Build must be warning-free (`TreatWarningsAsErrors` is on); run
  `dotnet format` after edits.
- Point to `.claude/skills/csharp-standards` for the full catalog and examples.

### `.claude/skills/csharp-standards/SKILL.md`
Frontmatter:

```yaml
---
name: csharp-standards
description: C# 13/14/15 coding standards for this repo (.NET 11). Use whenever writing, reviewing, or refactoring C# code, choosing language features, or modernizing older C# patterns.
paths:
  - "**/*.cs"
  - "**/*.csproj"
---
```

Body (target 120–200 lines, hard cap 500):
1. Version map: C# 13 → .NET 9, C# 14 → .NET 10, C# 15 → .NET 11; this repo = 15.
2. The "house rules" in one short list (mirrors the rule file, but instruction-level).
3. Feature lookup table by version with one-line descriptions — the model's
   memory aid. Every row names the stable feature and a one-line example.
4. Preferred-idiom table (old → new).
5. Explicitly dangerous/off-limits: preview features, `LangVersion=preview`,
   memory-safety preview, `unsafe` changes.
6. Where the runnable examples live (`src/MyApp/Examples/`) and when to open each
   reference file.

### `.claude/skills/csharp-standards/references/csharp-13.md`, `-14.md`, `-15.md`
Each: full feature list from the Microsoft "What's new" pages, one short code
example per feature, the required .NET version, and a link to the official page
and feature spec. These are the deep reference; they are not auto-loaded.

**Decision (reviewer question 2):** mirror the full official page, including
preview features, but mark preview items **"preview — do not use"** and give them
no runnable example (or a clearly non-runnable snippet). If a documented feature
is absent from SDK 11.0.100, keep the catalog row with a "not available in this
SDK" note and drop only the runnable example. The catalog may *name* forbidden
syntax; the rule file and SKILL.md are what forbid using it.

### `CLAUDE.md` (target ~60–80 lines)
Sections:
1. What MyApp is, stack (`net11.0`, C# 15), layout in a compact tree.
2. Commands: `dotnet build`, `dotnet run --project src/MyApp`, `dotnet format`.
3. Non-negotiables: language version, warnings-as-errors, format-before-done,
   don't edit `bin/`/`obj/`, no preview features. Includes the **six required
   idioms** in one compact list (collection expressions, primary constructors,
   `field`, file-scoped namespaces, `?.` assignment, pattern-matching `switch`)
   so the guarantee does not depend on the rule/skill activation (reviewer
   question 3).
4. Standards map: which layer holds what and when it loads (the four-row table).
5. Workflow: build → run examples → format; where to add a new rule when one is
   learned (rule vs skill vs editorconfig vs docs).
6. Links: `docs/standards/csharp.md`, skill, reference docs, Microsoft C# 13/14/15
   pages.

### `docs/standards/csharp.md` (~100–150 lines)
For humans and future maintainers:
- The layered model and why each layer exists (with context-cost notes).
- Enforcement: what `.editorconfig` and `Directory.Build.props` guarantee.
- How to add a rule: mechanical if a compiler/analyzer can express it; rule file if
  it is a short must; skill if it needs explanation/examples; docs for rationale.
- Decision log: C# 15 ceiling, warnings-as-errors, preview policy, no CI yet.
- Scaling path: multi-project solutions, tests, git + CI
  (`dotnet build`, `dotnet format --verify-no-changes`, `dotnet test`), Claude Code
  hooks, reusable plugin for other repos.

### `.gitignore`
Standard .NET ignores: `bin/`, `obj/`, `.vs/`, `*.user`, `TestResults/`,
`.idea/`.

## 8. Verification

1. `dotnet build MyApp.slnx` succeeds with **0 warnings** under
   `TreatWarningsAsErrors`.
2. `dotnet run --project src/MyApp` prints the menu; each option runs without an
   unhandled exception; option `0` runs all.
3. `dotnet format MyApp.slnx --verify-no-changes` passes (run `dotnet format`
   first if needed).
4. Old root `bin/` and `obj/` removed; no references to `net10.0` remain.
5. `CLAUDE.md` < 200 lines; `SKILL.md` < 500 lines.
6. Each C# 15 example actually compiles on SDK 11.0.100. If a documented stable
   feature is missing, remove that example and note it in the reference file.
7. **Activation smoke test (reviewer question 3):** run
   `claude plugin validate .claude/skills` if available (catches malformed
   frontmatter), then from a fresh Claude Code session in this repo ask it to
   "add a C# method that returns the first even number" and confirm it loads
   `csharp-standards` (or at minimum follows the rules). Record the checklist in
   `docs/standards/csharp.md`. The compact idiom list in `CLAUDE.md` is the
   fallback when path-scoped layers do not apply.

### Design-time spike (completed 2026-11-25)

Every C# 13/14/15 feature listed above was compiled and run in a throwaway
`net11.0` project on SDK 11.0.100. All of them work. Gotchas found and to apply
in the examples:

- `allows ref struct` must be the **last** constraint: `where T : IBoxy, allows ref struct`.
- Static extension members are called through the receiver type:
  `IEnumerable<int>.Identity`, not `ExtClass.Identity`.
- A non-nullable `field`-backed property needs `required` (or nullable) to avoid `CS9264`.
- A partial event cannot be raised from the declaring part; use the backing
  delegate in the implementing part.
- `dotnet new sln --format slnx` works, and `dotnet sln <file>.slnx add` works.

## 9. Risks and mitigations

- **C# 15 docs are fresh** (page updated 2026-11-19). A feature may not be in
  SDK 11.0.100 GA. Mitigation: verify by compiling; drop what does not compile and
  record it.
- **Warnings-as-errors plus analyzers can produce noise.** Mitigation: downgrade
  individual noisy rules in `.editorconfig` with a comment; keep the global switch.
- **`.slnx` support.** Mitigation: fall back to `.sln`.
- **Duplication across layers.** Mitigation: each layer has a distinct job —
  musts (rules), catalog/examples (skill), rationale/decisions (docs). The version
  table exists once, in the skill; the rule file points at it.
- **Skills only hold content after invocation**, so the rule file remains the
  guaranteed short reminder on every C# edit.

## 10. Out of scope / next steps

- `git init` + `.github/workflows/ci.yml`.
- Test project (`tests/MyApp.Tests/` with xUnit) and `dotnet test`.
- Claude Code hooks: format on edit, build before stop; permissions in
  `.claude/settings.json`.
- Extract `.claude/` into a plugin for reuse across `repos/Workouts/*`.
