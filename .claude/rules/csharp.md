---
paths:
  - "**/*.cs"
  - "**/*.csproj"
---

# C# musts

- Target `net11.0`; write C# 15. Never set `LangVersion` below 15.
- Prefer stable C# 13/14/15 features over older equivalents.
- Never use `LangVersion=preview` or preview-only features. The C# 15
  memory-safety preview (`unsafe` expressions, `safe`, pointer relaxations) is
  off-limits.
- Use these idioms: collection expressions, primary constructors, `field` over
  explicit backing fields, file-scoped namespaces, `?.` assignment,
  pattern-matching `switch` expressions, and nullable annotations.
- With a collection expression, declare the target type explicitly
  (`List<int> ids = [];`). Never write `var ids = new List<int>()` or
  `var items = new[] { 1, 2 }`.
- Keep the build warning-free. `TreatWarningsAsErrors` is on; do not suppress a
  warning to make it pass. The documented exception is `CS1591`, disabled in
  `.editorconfig` because docs are generated for `IDE0005`.
- Run `dotnet format MyApp.slnx` after edits.
- For the per-version feature catalog, examples, and gotchas, use the
  `csharp-standards` skill (`.claude/skills/csharp-standards/SKILL.md`).
