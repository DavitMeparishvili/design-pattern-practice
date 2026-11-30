# Agents in this repository

These are examples of project subagents. They show three different shapes:
review, read-only scan, and command-output isolation.

An agent is a **separate context window** with its own system prompt and tool
list. It does not see your conversation, cannot ask you questions mid-task, and
returns only its final report. It does receive the `CLAUDE.md` hierarchy, project
rules, and path-scoped rules, so the C# standards still apply.

## The examples

| Agent | File | Tools | Model | Purpose |
|---|---|---|---|---|
| `dotnet-reviewer` | `.claude/agents/dotnet-reviewer.md` | Read, Glob, Grep, Bash | sonnet | Review C# for correctness, nullable/disposal issues, and idiom compliance |
| `legacy-csharp-scanner` | `.claude/agents/legacy-csharp-scanner.md` | Read, Glob, Grep | sonnet | Find pre-C#-13 idioms in compiled code and report replacements |
| `dotnet-check-runner` | `.claude/agents/dotnet-check-runner.md` | Bash, Read, Grep | haiku | Run build + format gates and return only failures |

`dotnet-reviewer` is the one to use proactively after edits.
`legacy-csharp-scanner` is read-only by construction and is a safe way to see
how an agent summarizes work. `dotnet-check-runner` demonstrates the classic
reason to use a subagent: verbose command output stays out of the main context.

## How to invoke them

Open a fresh Claude Code session in this repo (agents are discovered at session
start), then use any of:

```text
Use the dotnet-reviewer subagent to review src/MyApp/Examples/CSharp15Examples.cs.
@agent-legacy-csharp-scanner scan the examples for old idioms.
Use the dotnet-check-runner subagent to verify the build.
claude --agent dotnet-reviewer -p "Review the current C# examples."
```

Natural language is the normal path; the `description` field is what lets the
main session delegate automatically. There is no `/dotnet-reviewer` slash
command — slash commands are skills. `/agents` manages definitions; it does not
run one.

## What to observe

- **Fresh context:** the agent re-reads files and does not know what you just
  discussed.
- **Narrow output:** each prompt asks for a report format, so the result is
  structured instead of a transcript.
- **Standards still apply:** the agent gets `CLAUDE.md` and the C# rules even
  though it does not see the conversation.
- **Cost:** every agent spends its own tokens. A trivial task is cheaper in the
  main session.
- **No questions:** an agent cannot ask you "which file?" — give it a target.

## When not to use an agent

From the official guidance:

- the task needs back-and-forth or iterative refinement;
- several phases share a lot of context (planning + implementation + testing);
- it is a quick, targeted change;
- latency matters.

For those, use the main session. For reusable procedures, use a skill. For
external systems such as Jira, use an MCP server plus a skill — not an agent.

## Live demo (recorded 2026-11-25)

Read-only scanner, which needs no shell permission:

```powershell
claude --agent legacy-csharp-scanner -p "Scan src/MyApp and report the top modernization findings."
```

Result: a structured table with **0 findings**, because the compiled code is
already compliant; it correctly excluded the deliberate old forms in comments and
the feature demos. This is the intended behavior: no padding.

Command runner, non-interactive. The first attempt was **blocked by the
permission gate** (non-interactive sessions cannot answer an approval prompt).
Granting exactly the needed commands fixed it:

```powershell
claude --agent dotnet-check-runner `
  --allowedTools "Bash(dotnet build *)" "Bash(dotnet format *)" `
  -p "Run the build and format checks and report only failures."
```

Result: build PASS (0 warnings, 0 errors), format PASS (no diagnostics), tests
SKIPPED (no test project). That is verbose command output reduced to a short
report — the reason this shape is a subagent.

Two environment notes:

- The nested CLI printed `[claude-code:unrecognized_model]` because this
  environment's session model is not in the CLI's model list. It did not affect
  the agents.
- A subagent inherits permission rules. In interactive use, approvals appear
  normally; in `-p` mode, pass `--allowedTools` or run interactively.

## Adding another agent

Create `.claude/agents/<name>.md`:

```yaml
---
name: <name>
description: What it does and when to delegate. Add "use proactively" if wanted.
tools: Read, Glob, Grep
model: sonnet
---
Your system prompt goes here.
```

Only `name` and `description` are required. Commit project agents when they are
specific to this codebase; package them in a plugin when another repository
needs the same setup.

Validate with:

```powershell
claude plugin validate .claude/agents
```

The validator checks frontmatter syntax only; confirm delegation by asking for
the agent in a fresh session and checking `/tasks`.
