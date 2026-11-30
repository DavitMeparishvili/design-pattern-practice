---
name: design-pattern-grading
description: Use when the user asks to score, grade, rate, or assess a Head First Design Patterns chapter exercise in MyApp - including "score my work", "out of 100", "how did I do", "rate chapter N", or a rubric review of a pattern folder.
---

# Design Pattern Grading

Give every chapter exercise a score out of 100 against a fixed rubric.
`design-pattern-chapters` builds and verifies; this skill judges.

## Grade the submitted work, not the repaired work

Score the version the learner actually wrote. If code was fixed after
submission, score the original and report the repaired version separately. If
the original is no longer recoverable, say so and score what is on disk, with
an explicit attribution note. Never let AI-completed code inflate a learner's
score.

## Evidence first

1. Read the chapter folder and its `TASK.md`; the acceptance checklist is the
   functionality contract.
2. Run `dotnet format MyApp.slnx`, `dotnet build MyApp.slnx --no-incremental`,
   and the menu option. Use the real output, not the learner's claim.
3. Check the pattern's signature behavior in the table below.
4. Cite `file:line` for every deduction. No evidence, no deduction.

## Rubric (100 points)

| Dimension | Weight | What earns it |
|---|---|---|
| Pattern & architecture | 40 | Correct participants and responsibilities; context/clients depend on abstractions; no duplicated algorithm; variation encapsulated; the runtime flexibility the pattern promises is real. |
| Required functionality | 25 | Every deliverable and acceptance item in `TASK.md` works, including the chapter's proof case (e.g. adding a display, swapping a strategy at runtime). |
| Build & C# standards | 20 | Clean forced rebuild (0 warnings), `dotnet format` clean, C# 15 idioms where they fit, nullable-correct, naming and typos, no dead usings, readonly where possible. |
| Demo & verification | 15 | Demo exercises the pattern's promises and prints evidence; menu wired; addition/removal/swap visible; learner verified it themselves; warm-up questions answered when required. |

## Scoring discipline

- Deduct for missing required work, not missing stretch work.
- If it does not build: Build & C# standards scores 0-5 and the total is capped
  at 70.
- A broken or unwired menu means "not verified": the demo dimension cannot
  exceed half, and the total cannot exceed 85.
- Cap at 85 when the core pattern is right but a required deliverable is
  missing.
- Pattern & architecture scores 0-10 if the implementation does not exhibit the
  pattern at all (for example, Observer implemented as direct calls).
- 100 requires every rubric criterion met. Optional design notes may still
  exist; report them separately and do not deduct unless they break a
  checklist item.
- When torn between two totals, choose the lower and state exactly what would
  raise it. Never inflate; never punish effort.

## Calibration

| Score | Meaning |
|---|---|
| 90-100 | Complete, correct, idiomatic, independently verified. |
| 75-89 | Correct pattern; one required behavior missing or several small standards gaps. |
| 60-74 | Core pattern present; missing deliverables and/or build problems. |
| 40-59 | Partial pattern; significant rework needed. |
| <40 | Pattern not demonstrated, or the submission does not build. |

Worked anchor: a chapter 2 submission with a correct subject/observer split,
but a missing `HeatIndexDisplay`, a forecast that never compares pressure, a
clean-build error, and an unwired menu scored 38 + 12 + 9 + 9 = **68**.

## Pattern signature checks

| Chapter | Must demonstrate |
|---|---|
| Strategy | Runtime strategy swap; no behavior duplication in the context; context depends on interfaces |
| Observer | Subject knows only the observer interface; runtime register/remove; every observer updates; new observer without subject edits |
| Decorator | Wrapping via composition; stackable decorators; no subclass explosion; behavior added without modifying the component |
| Factory | Creation isolated from clients; new product without client changes; factory method vs simple factory distinguished |
| Singleton | One instance enforced; thread safety considered; DI lifetime alternative noted |
| Command | Invoker decoupled from receiver; commands encapsulate invocation; undo/queue when required |
| Adapter & Facade | Adapter converts an incompatible interface; facade simplifies a subsystem; neither leaks internals |
| Template Method | Algorithm skeleton in the base; hooks/abstract steps vary; no duplicated algorithm across subclasses |
| Iterator & Composite | Traversal without exposing internals; uniform leaf/composite treatment |
| State | State-dependent behavior delegated; transitions explicit; no scattered conditionals |
| Proxy | Same interface as the subject; access control/laziness/remoting shown; proxy vs decorator distinction |
| Compound | Patterns composed deliberately; responsibilities still separated |

## Report format

1. Total score and a one-sentence verdict.
2. Rubric table: dimension, weight, score, evidence-based reason.
3. What the learner got right, named specifically.
4. Deductions ranked by cost, each with `file:line`.
5. What would raise the score, cheapest fix first.
6. Attribution note when fixes were applied after submission.

Tone: direct, specific, fair. The score is feedback on the work, not on the
person.
