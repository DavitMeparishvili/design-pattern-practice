---
name: design-pattern-chapters
description: Use when the user asks for a Head First Design Patterns chapter task, the next design pattern exercise, chapter boilerplate in MyApp, or verification and a final result for a pattern chapter.
---

# Design Pattern Chapters

Run *Head First Design Patterns* chapter by chapter in this repo's `MyApp` app.
Chapter 1 lives in `src/MyApp/Strategy/`; every chapter follows the same shape.

**Core split:** a *task* request produces the concept, the task, and compiling
boilerplate. The *solution* is written only on a final-result request.

## Non-negotiables

- Folder: `src/MyApp/<Pattern>/`, matching chapter 1 (`Strategy`, `Observer`,
  `Decorator`, ...). One `*Example.cs` exposes `static void Run()`.
- Persist the task as `TASK.md` in the chapter folder; explain the concept in
  chat too.
- Boilerplate compiles and runs: interfaces/records complete, bodies
  `throw new NotImplementedException("TODO: ...")`, demo prints a TODO line.
  Never leave the menu or `Run all` broken.
- Wire `Program.cs`: next free digit, `using MyApp.<Pattern>;`, and a `RunAll`
  group.
- C# 15 only, stable features. Follow `.claude/rules/csharp.md`; load
  `csharp-standards` for syntax.
- After any edit: `dotnet format MyApp.slnx`, `dotnet build MyApp.slnx`
  (0 warnings), run the new option.
- Never edit completed earlier chapters.

## Request routing

| User says | Do |
|---|---|
| "chapter N", "give me task", "next pattern" | Task workflow: concept + `TASK.md` + boilerplate + menu. No algorithm bodies. |
| "verify ch N", "review my ch N" | Read, check, run, report; fix only if asked. |
| "add final result", "solve ch N" | Implement the full chapter in the existing folder, verify, show output. |

If the request is ambiguous, ask one short question.

## Task workflow

1. Look up the chapter in the map; choose the folder.
2. Create `TASK.md`: scenario, naive design and why it breaks, principles,
   pattern definition + structure, C# lens (BCL equivalent, modern idioms,
   pitfalls), deliverables, constraints, acceptance checklist, stretch,
   warm-up questions.
3. Generate boilerplate:
   - contracts file: interfaces, records, immutable data types fully defined;
   - context skeleton: methods throw `NotImplementedException` with a TODO;
   - concrete classes: skeletons only;
   - `<Pattern>Example.cs`: `Run()` prints `"[<pattern>] TODO: ..."`.
4. Wire the menu (option, `using`, `RunAll`).
5. Verify with format/build/run; report the actual result.
6. In chat: problem -> failed naive fix -> principles -> pattern -> C# lens,
   then the task summary and acceptance checklist. Point to `TASK.md`.

## Verification workflow

1. Read every file in the chapter folder plus the `Program.cs` wiring.
2. Check the acceptance checklist and pattern rules; cite `file:line`.
3. Run format, build, and the menu option; quote the output.
4. Report failures first, pass/fail per checklist item. Do not silently fix.
5. If the user asks for a score, grade, or rating, use the
   `design-pattern-grading` skill's rubric; do not invent weights.

## Final-result workflow

1. Implement the full solution in the existing folder, preserving the chapter
   architecture.
2. Keep domain classes free of console output; `Run()` formats and prints.
3. Format, build, run; show the real output.
4. Update `TASK.md` status and list files changed.

## Chapter map

| # | Pattern | Book scenario | Folder | C# lens |
|---|---|---|---|---|
| 1 | Strategy | SimUDuck | `Strategy` | delegates, `Func<T>`, `IComparer<T>` |
| 2 | Observer | Weather station | `Observer` | `event`, `IObservable<T>`, Rx |
| 3 | Decorator | Starbuzz Coffee | `Decorator` | `Stream` wrappers, DI decorators |
| 4 | Factory Method / Abstract Factory | PizzaStore | `Factory` | factory delegates, keyed DI |
| 5 | Singleton | Chocolate boiler | `Singleton` | DI singleton lifetime, `Lazy<T>` |
| 6 | Command | Remote control | `Command` | `Action`/`Func`, undo stacks, queues |
| 7 | Adapter & Facade | Duck adapter, home theater | `AdapterFacade` | interface adapters, `StreamReader` |
| 8 | Template Method | Caffeine beverage | `TemplateMethod` | abstract hooks, default interface methods |
| 9 | Iterator & Composite | Diner menus | `IteratorComposite` | `IEnumerable<T>`, `yield return`, trees |
| 10 | State | Gumball machine | `State` | closed hierarchies + exhaustive switch |
| 11 | Proxy | Image proxy | `Proxy` | `DispatchProxy`, lazy/protection proxies |
| 12 | Compound | Duck simulator + MVC | `Compound` | composing earlier patterns |
| 13 + appendix | Remaining GoF patterns | Bridge, Builder, Chain of Responsibility, Flyweight, Interpreter, Mediator, Memento, Prototype, Visitor | `RemainingPatterns` | pattern catalog |

## TASK.md template

```md
# Chapter N - <Pattern>

Status: todo

## Scenario
## The naive design and why it breaks
## Principles
## Pattern
## C# lens
## Deliverables
## Constraints
## Acceptance checklist
- [ ] ...
## Stretch
## Warm-up questions
```

## Boilerplate rules

- Names follow the book so the learner can map the chapter: `WeatherData`,
  `CurrentConditionsDisplay`, `IWeatherObserver`.
- Keep signatures minimal; no fields that hint at the algorithm.
- Avoid skeleton fields that are never read (CS0414/CS0169); let the learner
  add state.
- Explain deviations from the book in `TASK.md` and chat (for example,
  returning strings instead of printing).
- Use C# 15 idioms only where they fit; never preview features.

## Red flags

- You wrote an algorithm body while the user asked for a task.
- `Run()` still throws, so `Run all` crashes.
- New menu option missing from `RunAll` or from the `using` list.
- Domain classes call `Console.WriteLine`.
- Build has warnings, or `dotnet format` was skipped.
- A previous chapter folder changed.
