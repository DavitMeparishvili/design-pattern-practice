# C# standards: how this repository is organized

This document is the human-facing rationale. The rules the model follows live in
`CLAUDE.md`, `.claude/rules/csharp.md`, and the `csharp-standards` skill. Read
this when you need to know *why* a layer exists or how to grow the setup.

## The four layers

| Layer | Job | Load timing | Context cost |
|---|---|---|---|
| `CLAUDE.md` | project map, commands, non-negotiables, pointers | every session | full, every request |
| `.claude/rules/csharp.md` | short imperative musts, scoped by `paths` | when a matching file is read/edited/written | on demand |
| `.claude/skills/csharp-standards/` | feature catalog, idioms, runnable examples | auto on C# files via `paths`; `/csharp-standards` manually | cheap until invoked |
| `docs/standards/csharp.md` | rationale, decision log, scaling path | when a human reads it | none |

The split follows one rule: **put each fact where it is loaded only when it is
needed.** A feature catalog in `CLAUDE.md` would tax every session; a long
catalog in a path-scoped rule would load on every C# edit. The skill's supporting
files (`references/*.md`) are read only when the skill points at them.

## Mechanical enforcement

Instructions are soft; the compiler is not. These settings are the hard layer:

- `Directory.Build.props` — applies to every project in the repo:
  - `LangVersion=15` — explicit guardrail; `net11.0` already defaults to it.
  - `AnalysisLevel=latest` and `EnforceCodeStyleInBuild=true` — analyzers run in
    the build, not just in the IDE.
  - `TreatWarningsAsErrors=true` — warnings cannot accumulate.
  - `GenerateDocumentationFile=true` — required for `IDE0005` to run on build.
    `CS1591` (missing XML comments) is set to `none` in `.editorconfig` because
    this is a learning app. It is the one documented suppression.
- `.editorconfig` — style and analyzer severities. `IDE0005`, `IDE0161`,
  `IDE0290`, `IDE0300`, and `IDE0305` are warnings, so warnings-as-errors makes
  them real failures. They are all fixed automatically by `dotnet format`.
- `dotnet format MyApp.slnx --verify-no-changes` — the formatting gate.

If a rule can be expressed as a compiler or analyzer setting, do that instead of
writing it in prose.

## Adding a rule

1. **Can a compiler or analyzer enforce it?** Put it in `Directory.Build.props`
   or `.editorconfig`. This is the strongest option.
2. **Is it a short always/never?** Put it in `.claude/rules/csharp.md`.
3. **Does it need explanation, examples, or a catalog?** Put it in the skill
   (`SKILL.md`), with detail in `references/`.
4. **Is it rationale, a trade-off, or a decision?** Put it in this document.

Avoid duplicating the same rule across layers. Each layer has one job.

## Decision log

- **2026-11-25 — Target upgraded from `net10.0` to `net11.0`.** SDK 11.0.100 is
  installed; `net11.0` defaults to C# 15. C# 15 requires the .NET 11 SDK, so the
  upgrade had to come before any C# 15 instruction would compile.
- **2026-11-25 — C# 15 is the ceiling; preview is forbidden.** Stable C# 13, 14,
  and 15 features are available. `LangVersion=preview` would unlock the
  memory-safety model, but it changes safety semantics and is not a learning
  target for this repo.
- **2026-11-25 — Warnings are errors.** `TreatWarningsAsErrors` is on, and style
  rules are raised to warning. If a rule is genuinely noisy, downgrade that one
  rule in `.editorconfig` with a comment; do not disable the global switch.
- **2026-11-25 — Old forms in `ModernIdioms.cs` are comments only.** A runnable
  "old way" would either fail the analyzers or be rewritten by `dotnet format`,
  destroying the teaching contrast.
- **2026-11-25 — Line endings are LF.** The files are authored by tools that
  write LF, and `dotnet format` enforces what `.editorconfig` says.
- **2026-11-25 — No git, CI, tests, or hooks yet.** Those are deliberate
  follow-ups, listed below, not omissions.

## Fresh-session smoke test

After changing `CLAUDE.md`, the rule, or the skill:

1. Run `claude plugin validate .claude/skills` from the repo root, if the
   command is available. It catches malformed skill frontmatter.

   **Recorded 2026-11-25:** on CLI 2.1.318 this command printed
   "Validation passed" but reported empty contents — it did not enumerate the
   project skill. Treat it as a syntax check, not proof of activation. The
   skill *did* appear in the session's available-skills list after creation,
   which confirms discovery. Step 3 below is the behavioral check.
2. Open a fresh Claude Code session in this repo.
3. Ask: "Add a C# method that returns the first even number."
4. Expect idiomatic C# 15: file-scoped namespace, collection expressions or
   LINQ, no old backing-field or `new List<T>()` boilerplate. If the skill
   loaded, the answer may name `csharp-standards`.
5. Confirm `dotnet build MyApp.slnx` and `dotnet format MyApp.slnx
   --verify-no-changes` both pass.

   Result on 2026-11-25: steps 1 and 5 pass; the step 3 prompt test is still to
   be run in a new session.

The compact idiom list in `CLAUDE.md` is the fallback: path-scoped rules and
skills do not apply in every context, but `CLAUDE.md` always loads.

## Scaling path

- **Multiple projects:** `Directory.Build.props` already applies repo-wide. Add
  projects under `src/` and `tests/`; no per-project duplication of settings.
- **Tests:** add `tests/MyApp.Tests/` with xUnit, then require
  `dotnet test MyApp.slnx` in the workflow. Example behavior should get
  assertions instead of console output.
- **Git and CI:** once git is initialized, add a workflow that runs
  `dotnet build MyApp.slnx`, `dotnet test MyApp.slnx`, and
  `dotnet format MyApp.slnx --verify-no-changes`. The local gates and CI then
  match.
- **Hooks:** a `PostToolUse` hook on `Edit`/`Write` of `*.cs` can run
  `dotnet format` automatically; a `Stop` hook can run `dotnet build`. Hooks
  guarantee mechanics the model may forget, at the cost of speed.
- **More languages:** add one rule file and one skill per language
  (`.claude/rules/typescript.md`, `.claude/skills/typescript-standards/`) rather
  than growing a single file. `CLAUDE.md` stays the index.
- **Reuse across repositories:** move `.claude/` into a Claude Code plugin and
  install it in each repo. That is the org-scale version of this setup.
