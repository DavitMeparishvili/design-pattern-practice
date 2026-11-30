1. The one-paragraph mental model

An LLM agent is a model with a context window (its working memory), a set of tools (Read, Edit, Bash, Skill, Agent, MCP tools…), and a harness (Claude Code) that decides what text goes into that window and when. Everything in .claude/ and CLAUDE.md exists to answer one question:

▎ What should be in the model's working memory at this moment, and what should wait?

The system is not one program. It is several loaders plus triggers, plus a non-AI enforcement layer (the compiler). Understanding which loader owns which file — and what triggers it — is the whole skill.

---

2. The whiteboard analogy

┌───────────────────────────────┬─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┐
│ Thing │ Analogy │
├───────────────────────────────┼─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ Context window │ A whiteboard the model can see │
├───────────────────────────────┼─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ CLAUDE.md │ A note permanently taped to the whiteboard — always visible, so keep it short │
├───────────────────────────────┼─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ .claude/rules/ │ Sticky notes in a drawer, pinned to the whiteboard when you pick up the right kind of file │
├───────────────────────────────┼─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ .claude/skills/ │ A binder; its table of contents is on the whiteboard, pages are photocopied only when opened │
├───────────────────────────────┼─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ references/ │ Chapters you fetch only when a page says "see chapter 4" │
├───────────────────────────────┼─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ .claude/agents/ │ A colleague in another room: hand them a task, they return a memo; they cannot see your whiteboard and cannot ask you questions │
├───────────────────────────────┼─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ docs/ │ A library for humans; the model reads it only if asked or pointed │
├───────────────────────────────┼─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ .claude/settings.json + hooks │ Automatic scripts and door locks around the room │
├───────────────────────────────┼─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ MCP servers │ Phone lines to external systems (Jira, GitHub, databases) │
├───────────────────────────────┼─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ Compiler / analyzers / tests │ The building inspector — doesn't read notes, just rejects violations │
└───────────────────────────────┴─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┘

---

3. Every component and its job

┌────────────────────────────────────┬────────────────────────────────────────────────────────────┬───────────────────────────────────────────────┬────────────────────────────────────────────────┐
│ Component │ Job │ Who decides to use it │ What it costs │
├────────────────────────────────────┼────────────────────────────────────────────────────────────┼───────────────────────────────────────────────┼────────────────────────────────────────────────┤
│ CLAUDE.md │ Always-on project index: facts, commands, non-negotiables, │ Harness (location) │ Full text, entire session │
│ │ pointers │ │ │
├────────────────────────────────────┼────────────────────────────────────────────────────────────┼───────────────────────────────────────────────┼────────────────────────────────────────────────┤
│ CLAUDE.local.md │ Personal overrides, not shared │ Harness (location) │ Full text, entire session │
├────────────────────────────────────┼────────────────────────────────────────────────────────────┼───────────────────────────────────────────────┼────────────────────────────────────────────────┤
│ Nested CLAUDE.md │ Directory-specific rules │ Harness, on demand when working there │ That file, while active │
├────────────────────────────────────┼────────────────────────────────────────────────────────────┼───────────────────────────────────────────────┼────────────────────────────────────────────────┤
│ @imports in CLAUDE.md │ Split a big memory file │ Harness, eagerly │ Imported file, entire session │
├────────────────────────────────────┼────────────────────────────────────────────────────────────┼───────────────────────────────────────────────┼────────────────────────────────────────────────┤
│ .claude/rules/_.md │ Short musts, often path-scoped │ Harness (paths) │ Only when active │
├────────────────────────────────────┼────────────────────────────────────────────────────────────┼───────────────────────────────────────────────┼────────────────────────────────────────────────┤
│ .claude/skills/_/SKILL.md │ Procedures and reference material │ Model (description), harness (paths), or you │ Description always; body on invocation │
│ │ │ (/name) │ │
├────────────────────────────────────┼────────────────────────────────────────────────────────────┼───────────────────────────────────────────────┼────────────────────────────────────────────────┤
│ Skill references/_.md │ Deep detail behind a skill │ Model, on demand │ Only when read │
├────────────────────────────────────┼────────────────────────────────────────────────────────────┼───────────────────────────────────────────────┼────────────────────────────────────────────────┤
│ .claude/agents/_.md │ Isolated workers with their own prompt and tools │ Model (description), you (@agent-…), CLI │ Description in context; full run in a separate │
│ │ │ (--agent) │ context │
├────────────────────────────────────┼────────────────────────────────────────────────────────────┼───────────────────────────────────────────────┼────────────────────────────────────────────────┤
│ .claude/settings.json │ Permissions and hooks │ Harness/user │ No model context (hook output may enter) │
├────────────────────────────────────┼────────────────────────────────────────────────────────────┼───────────────────────────────────────────────┼────────────────────────────────────────────────┤
│ Hooks │ Deterministic scripts at lifecycle events │ Harness │ No reasoning cost; hook stdout can be injected │
├────────────────────────────────────┼────────────────────────────────────────────────────────────┼───────────────────────────────────────────────┼────────────────────────────────────────────────┤
│ .mcp.json / MCP servers │ Tools for external systems │ Model (via tool use) │ Tool schemas occupy context │
├────────────────────────────────────┼────────────────────────────────────────────────────────────┼───────────────────────────────────────────────┼────────────────────────────────────────────────┤
│ docs/ │ Rationale for humans, on-demand for the model │ You or model Read │ Only when read │
├────────────────────────────────────┼────────────────────────────────────────────────────────────┼───────────────────────────────────────────────┼────────────────────────────────────────────────┤
│ .editorconfig, │ Style, language version, warnings-as-errors │ Compiler/MSBuild │ Zero model context │
│ Directory.Build.props │ │ │ │
├────────────────────────────────────┼────────────────────────────────────────────────────────────┼───────────────────────────────────────────────┼────────────────────────────────────────────────┤
│ Tests / CI │ Behavioral and architectural guarantees │ CI/compiler │ Zero model context │
├────────────────────────────────────┼────────────────────────────────────────────────────────────┼───────────────────────────────────────────────┼────────────────────────────────────────────────┤
│ Plugin │ Packages the above for reuse across repos │ Install/config │ Same as its contents │
└────────────────────────────────────┴────────────────────────────────────────────────────────────┴───────────────────────────────────────────────┴────────────────────────────────────────────────┘

---

4. What is a loader?

A loader is a harness component that scans a known location and injects content into the model's context according to rules you don't see in the chat. It is not the model reading files; it is Claude Code pre-processing.

There are four relevant loaders:

Memory loader

- Scans CLAUDE.md / CLAUDE.local.md from the filesystem root down to the working directory.
- Loads all of them eagerly, concatenated root → cwd.
- Subdirectory CLAUDE.md files load on demand when work happens there.
- Resolves @path imports eagerly (up to 4 hops; external paths need approval).
- Re-injects the project root CLAUDE.md after /compact.

Rules loader

- Scans .claude/rules/\*.md (and ~/.claude/rules/).
- A rule without paths loads at session start, like CLAUDE.md.
- A rule with paths loads when the model reads/writes/edits a matching file.
- Only paths is read from frontmatter.

Skills loader

- Scans .claude/skills/<name>/SKILL.md (project), ~/.claude/skills/ (user), plugins.
- Loads name + description into the skill listing for every request.
- Loads the body only when the skill is invoked.
- Supporting files are never automatic; the skill must point at them and the model must read them.
- paths in skill frontmatter also activates the skill on matching file touches.

Agents loader

- Scans .claude/agents/<name>.md (project), ~/.claude/agents/, plugins.
- Loads name + description so the main model can delegate.
- Loads the agent's body as its system prompt only when it is spawned, in a separate context.

And two non-AI loaders

- Settings loader reads .claude/settings.json for permissions/hooks — harness behavior, not instructions.
- MCP exposes tool schemas — the model sees them as available tools.

Loader vs trigger vs decision

This distinction is the most important one for a beginner:

┌──────────────────────────────────┬────────────────┬───────────────────────────────────┐
│ Mechanism │ Decided by │ Guarantee │
├──────────────────────────────────┼────────────────┼───────────────────────────────────┤
│ File location (CLAUDE.md, rules) │ Harness │ Mechanical │
├──────────────────────────────────┼────────────────┼───────────────────────────────────┤
│ paths: frontmatter │ Harness │ Mechanical on matching file touch │
├──────────────────────────────────┼────────────────┼───────────────────────────────────┤
│ Skill/agent description │ Model judgment │ Strong, not absolute │
├──────────────────────────────────┼────────────────┼───────────────────────────────────┤
│ /skill-name, @agent-name │ You │ Explicit │
├──────────────────────────────────┼────────────────┼───────────────────────────────────┤
│ Hooks │ Harness script │ Deterministic │
├──────────────────────────────────┼────────────────┼───────────────────────────────────┤
│ Compiler/analyzers/tests │ Toolchain │ Hard failure │
└──────────────────────────────────┴────────────────┴───────────────────────────────────┘

When people say "the skill loads automatically," they mean: the harness lists its description, and the model decides to invoke it. When people say "the rule loads automatically," they mean the harness does it. That's a different level of guarantee.

---

5. Timeline: what appears when

SESSION START

1. settings.json → permissions, hooks registered
2. CLAUDE.md hierarchy → full text, ancestors root→cwd
3. rules without paths → full text
4. skill descriptions → listing (name + description)
5. agent descriptions → delegation menu
6. MCP tool schemas → available tools
   ─────────────────────────────────────────────
   (nothing else is loaded: no skill bodies, no references,
   no path-scoped rules, no docs)

USER ASKS SOMETHING 7. model plans; may call tools:
Read/Edit/Write \*.cs → path-scoped rule(s) injected
Skill(csharp-standards) → SKILL.md body injected
Agent(dotnet-reviewer) → NEW isolated context:
own system prompt + CLAUDE.md hierarchy + rules (on file touch) + skill listing + its tool schemas
(no conversation history) 8. tool results enter context 9. skill points at reference → model Reads it → content enters

COMPACTION (context nearly full) 10. older turns summarized 11. root CLAUDE.md re-injected 12. path rules reload on next matching touch 13. recent skill content reattached within a token budget

---

6. Who sees what: main session, skill, subagent

┌──────────────────────────┬─────────────────┬─────────────────┬────────────────────────────┐
│ Content │ Main session │ Skill invoked │ Subagent │
├──────────────────────────┼─────────────────┼─────────────────┼────────────────────────────┤
│ Conversation history │ Yes │ Shares it │ No │
├──────────────────────────┼─────────────────┼─────────────────┼────────────────────────────┤
│ Your CLAUDE.md hierarchy │ Yes │ Yes │ Yes │
├──────────────────────────┼─────────────────┼─────────────────┼────────────────────────────┤
│ Non-path rules │ Yes │ Yes │ Yes │
├──────────────────────────┼─────────────────┼─────────────────┼────────────────────────────┤
│ Path-scoped rules │ On file touch │ On file touch │ On file touch │
├──────────────────────────┼─────────────────┼─────────────────┼────────────────────────────┤
│ Skill descriptions │ Yes │ Yes │ Yes (unless hidden) │
├──────────────────────────┼─────────────────┼─────────────────┼────────────────────────────┤
│ Full skill body │ Only if invoked │ Yes │ Only if in its skills list │
├──────────────────────────┼─────────────────┼─────────────────┼────────────────────────────┤
│ Its own system prompt │ Harness default │ Harness default │ Replaces the default │
├──────────────────────────┼─────────────────┼─────────────────┼────────────────────────────┤
│ Tool schemas │ All available │ Same │ Only its tools list │
├──────────────────────────┼─────────────────┼─────────────────┼────────────────────────────┤
│ AskUserQuestion │ Yes │ Yes │ No │
├──────────────────────────┼─────────────────┼─────────────────┼────────────────────────────┤
│ Sees your file reads │ Yes │ Yes │ No │
└──────────────────────────┴─────────────────┴─────────────────┴────────────────────────────┘

A subagent is not a "smarter skill." It is a fresh worker. That is why it is good at isolation and bad at collaboration.

---

7. The cost model (why tiers exist)

Every token in the context window is:

- re-sent each turn (though prompt caching can reduce price/latency),
- occupying window space,
- competing for the model's attention.

So the tiers are a budget:

┌────────────┬─────────────────────────────────────┬──────────────────────────┐
│ Tier │ Example │ Paid │
├────────────┼─────────────────────────────────────┼──────────────────────────┤
│ Always │ CLAUDE.md, skill/agent descriptions │ Every request │
├────────────┼─────────────────────────────────────┼──────────────────────────┤
│ On touch │ path-scoped rule │ While relevant │
├────────────┼─────────────────────────────────────┼──────────────────────────┤
│ On invoke │ SKILL.md body │ Once per session (stays) │
├────────────┼─────────────────────────────────────┼──────────────────────────┤
│ On demand │ references/, docs/ │ Once, when read │
├────────────┼─────────────────────────────────────┼──────────────────────────┤
│ Never (AI) │ compiler, editorconfig, tests │ Zero │
└────────────┴─────────────────────────────────────┴──────────────────────────┘

Rules of thumb from the docs: CLAUDE.md under ~200 lines, SKILL.md under ~500. Descriptions are not free; a warning fires above ~15,000 combined description tokens.

---

8. Deep dive: CLAUDE.md

Role: the always-open index. It is the only AI text guaranteed to be present in every session.

Put here:

- what the project is and its stack,
- build/run/test commands,
- non-negotiables (language version, warnings-as-errors, forbidden patterns),
- a compact architecture map,
- pointers to deeper material,
- a decision tree for where new rules go.

Do not put here:

- feature catalogs,
- long procedures,
- rationale and decision logs,
- anything that only matters in one directory.

Mechanics to remember:

- It loads from every ancestor directory; in a monorepo, root + package files both apply.
- Subdirectory files load on demand.
- @import is eager; a plain path is a pointer.
- After compaction, the root file is re-injected.
- If it grows past ~200 lines, adherence drops — move material into rules/skills.

Authority: advice. The model can ignore it. It is not enforcement.

---

9. Deep dive: .claude/rules/

Role: short, imperative constraints that should appear only when relevant.

Example from our repo:

---

paths:

- "\*_/_.cs"
- "\*_/_.csproj"

---

Rules of thumb:

- One screen per rule file.
- Imperatives only; no tutorials.
- If a compiler/analyzer can express it, put it there instead.
- If it needs examples, it belongs in a skill.
- A rule without paths is always-on, like a second CLAUDE.md — use sparingly.
- No slash command; rules are not user-invocable.
- The glob is relative to the working directory; it won't fire outside the repo root.

Authority: advice, but delivered mechanically at the right moment.

---

10. Deep dive: skills

Role: reusable procedures and reference material, loaded into the current context only when needed.

Structure:

.claude/skills/csharp-standards/
├── SKILL.md # <500 lines: router + core content

.claude/skills/csharp-standards/
├── SKILL.md # <500 lines: router + core content
└── references/
├── csharp-13.md # deep detail, read on demand
└── ...

Frontmatter that matters:

┌──────────────────────────┬────────────────────────────────────────────────────┐
│ Field │ Effect │
├──────────────────────────┼────────────────────────────────────────────────────┤
│ name │ Slash command name; defaults to folder │
├──────────────────────────┼────────────────────────────────────────────────────┤
│ description │ The always-loaded line that drives auto-invocation │
├──────────────────────────┼────────────────────────────────────────────────────┤
│ when_to_use │ Extra trigger phrases │
├──────────────────────────┼────────────────────────────────────────────────────┤
│ paths │ Harness-level activation on matching files │
├──────────────────────────┼────────────────────────────────────────────────────┤
│ disable-model-invocation │ User-only /name; also hides the description │
├──────────────────────────┼────────────────────────────────────────────────────┤
│ user-invocable │ Whether it appears in / │
├──────────────────────────┼────────────────────────────────────────────────────┤
│ allowed-tools │ Pre-approved tools for the invoking turn │
├──────────────────────────┼────────────────────────────────────────────────────┤
│ argument-hint │ Autocomplete hint │
├──────────────────────────┼────────────────────────────────────────────────────┤
│ model │ Model override │
└──────────────────────────┴────────────────────────────────────────────────────┘

Three invocation paths:

1. Model matches your request against description.
2. Harness activates it via paths.
3. You type /name.

Why references matter: the body is loaded once and stays for the session; every line is a recurring attention cost. Supporting files let the body stay short while deep detail remains one Read away.

Skills are not agents: a skill runs in your conversation, sees your context, and can ask questions. Use a skill for "how we do X"; use an agent for "go do X in isolation."

Skills vs slash commands: skills supersede the older .claude/commands/ format. Use skills for new work.

Authority: advice, with strong routing.

---

11. Deep dive: agents (subagents)

Role: isolated workers. Separate context window, own system prompt, own tool list, returns a summary.

Frontmatter that matters:

┌────────────────────────────────────┬──────────────────────────────────────────────────────────────────────────────────┐
│ Field │ Effect │
├────────────────────────────────────┼──────────────────────────────────────────────────────────────────────────────────┤
│ name (required) │ Identity │
├────────────────────────────────────┼──────────────────────────────────────────────────────────────────────────────────┤
│ description (required) │ Drives delegation; add "use proactively" │
├────────────────────────────────────┼──────────────────────────────────────────────────────────────────────────────────┤
│ tools │ Restrict what it can do │
├────────────────────────────────────┼──────────────────────────────────────────────────────────────────────────────────┤
│ disallowedTools │ Remove tools (applied first; command-level patterns still remove the whole tool) │
├────────────────────────────────────┼──────────────────────────────────────────────────────────────────────────────────┤
│ model │ sonnet/opus/haiku/fable/inherit │
├────────────────────────────────────┼──────────────────────────────────────────────────────────────────────────────────┤
│ permissionMode │ default, acceptEdits, auto, dontAsk, bypassPermissions, plan, manual │
│ permissionMode │ default, acceptEdits, auto, dontAsk, bypassPermissions, plan, manual │
├────────────────────────────────────┼──────────────────────────────────────────────────────────────────────────────────┤
│ skills │ Preload named skill bodies │
├────────────────────────────────────┼──────────────────────────────────────────────────────────────────────────────────┤
│ mcpServers │ Give it MCP access │
├────────────────────────────────────┼──────────────────────────────────────────────────────────────────────────────────┤
│ hooks │ Agent-scoped hooks │
├────────────────────────────────────┼──────────────────────────────────────────────────────────────────────────────────┤
│ memory │ user/project/local │
├────────────────────────────────────┼──────────────────────────────────────────────────────────────────────────────────┤
│ background, maxTurns, omitClaudeMd │ Operational controls │
└────────────────────────────────────┴──────────────────────────────────────────────────────────────────────────────────┘

Invocation:

- automatic delegation from the description,
- natural language: "use the dotnet-reviewer subagent,"
- @agent-dotnet-reviewer,
- claude --agent dotnet-reviewer.
- No /agent-name slash command. /agents is management.

What it inherits: CLAUDE.md hierarchy, rules, CLAUDE.local.md, managed policy, AGENTS.md; path rules on file touch; skill listing. Not inherited: your conversation, your earlier reads, your context size, output style, AskUserQuestion.

When to use:

- verbose output you don't want in main context (test runs),
- tool restriction/permissions,
- self-contained work that returns a summary,
- parallel independent research.

When not to use:

- back-and-forth or iterative refinement,
- multi-phase work sharing context,
- quick edits,
- latency-sensitive work,
- anything where the agent must ask you a question.

Costs: fresh context means re-reading files; each run spends tokens; many detailed reports flood the main context; defaults are 20 concurrent subagents and 3 nesting levels.

Project vs plugin: project agents are committed for the team; plugin agents are for reuse across repos, are namespaced, and ignore permissionMode, hooks, mcpServers, and initialPrompt for security.

Authority: its system prompt plus whatever text loaded; it cannot silently edit outside its tools.

---

12. The other layers

Settings and hooks

.claude/settings.json holds permissions and hooks. Hooks run shell commands at lifecycle events (before/after a tool, on stop). They are deterministic where text is advisory: a hook can run dotnet format or block a dangerous command. Their output can be injected into context, but they do not "reason." Not used in our repo; the build is our enforcement.

MCP

MCP servers expose tools for external systems. Tool schemas occupy context; that is why enabling many servers is expensive. The documented pattern for "team workflow around an external system" is MCP + skill:

▎ MCP provides the connection; a skill teaches Claude how to use it well.

For Jira: MCP server for access, a /jira skill for your template and required fields. An agent is only justified for isolation or tool restriction.

Plugins

A plugin bundles skills, agents, hooks, and MCP config for reuse. Use it when a second repository needs the same setup. Namespacing (my-plugin:agent) avoids collisions.

docs/

Ordinary documentation. Zero automatic cost. The model reads it only when a pointer, a skill, or you send it there. It is the right home for rationale and decisions — but it is not a loader.

Compiler and tests

Zero context cost, zero forgetting. TreatWarningsAsErrors, analyzers, ArchitectureTests, and CI are stronger than any prose. If a rule can be enforced mechanically, do that instead of writing a rule.

---

13. How they relate: the decision tree

Is it needed every session, short, and project-wide?
→ CLAUDE.md

Is it needed only for certain files or directories?
→ .claude/rules/\*.md with paths

Is it a repeatable procedure or a body of reference material?
→ .claude/skills/<name>/SKILL.md (+ references/)

Is it a bounded, isolated job whose intermediate output you don't need?
→ .claude/agents/<name>.md

Is it the "why", a trade-off, or a decision log?
→ docs/standards/\*.md

Is it a connection to an external system?
→ MCP server (+ a skill for the procedure)

Is it a guarantee that must never be skipped?
→ compiler/analyzer/test/CI, or a hook

Is it only for one person?
→ CLAUDE.local.md or ~/.claude/

And the authority ladder, strongest to weakest:

compiler/tests > hook > paths (harness) > description (model) > CLAUDE.md prose > docs

---

14. Four walkthroughs

A. "Add a method that returns the first even number."
CLAUDE.md (already) → model reads Program.cs → path rule loads → skill description matches or paths activates → SKILL.md body loads → code written → compiler enforces style. references/ and docs/ never load.

B. "Create a Jira ticket."
CLAUDE.md (already) → skill description for /jira matches → skill body loads with disable-model-invocation: true meaning you invoked it → the skill asks for missing fields → calls the MCP tool → ticket created. No agent.

C. "Review this large diff."
Model delegates to dotnet-reviewer → new context → agent loads CLAUDE.md + rules + its tool list → reads diff → runs build → returns findings. Your context receives only the report.

D. "Add a new standard."
CLAUDE.md decision tree says: enforceable → editorconfig; short → rule; explained → skill; why → docs. The always-on line tells the model to read docs/standards/csharp.md and update the decision log. The doc is read on demand, not eagerly.

---

15. Common misconceptions

┌─────────────────────────────────────────────────┬──────────────────────────────────────────────────────────────────────────────────┐
│ Misconception │ Reality │
├─────────────────────────────────────────────────┼──────────────────────────────────────────────────────────────────────────────────┤
│ "Links in CLAUDE.md make skills load" │ No. Loaders scan directories; links are advice │
├─────────────────────────────────────────────────┼──────────────────────────────────────────────────────────────────────────────────┤
│ "@import is better than a path" │ It is eager and defeats tiering │
├─────────────────────────────────────────────────┼──────────────────────────────────────────────────────────────────────────────────┤
│ "Skills are always in context" │ Only descriptions are; bodies load on invocation │
├─────────────────────────────────────────────────┼──────────────────────────────────────────────────────────────────────────────────┤
│ "Rules are enforcement" │ They are advice delivered mechanically │
├─────────────────────────────────────────────────┼──────────────────────────────────────────────────────────────────────────────────┤
│ "A subagent is a skill with more power" │ It is a separate worker with no conversation │
├─────────────────────────────────────────────────┼──────────────────────────────────────────────────────────────────────────────────┤
│ "The agent can ask me if something is unclear" │ No AskUserQuestion in subagents │
├─────────────────────────────────────────────────┼──────────────────────────────────────────────────────────────────────────────────┤
│ "All agents get my tools" │ Only their tools list │
├─────────────────────────────────────────────────┼──────────────────────────────────────────────────────────────────────────────────┤
│ "MCP is the same as a skill" │ MCP provides tools; skills provide procedure │
├─────────────────────────────────────────────────┼──────────────────────────────────────────────────────────────────────────────────┤
│ "A long SKILL.md is fine because it loads once" │ It stays for the session; still a recurring cost │
├─────────────────────────────────────────────────┼──────────────────────────────────────────────────────────────────────────────────┤
│ "Path globs work everywhere" │ They are relative to the working directory │
├─────────────────────────────────────────────────┼──────────────────────────────────────────────────────────────────────────────────┤
│ "Plugin agents behave like project agents" │ They ignore permissionMode, hooks, mcpServers, initialPrompt │
├─────────────────────────────────────────────────┼──────────────────────────────────────────────────────────────────────────────────┤
│ "Compaction keeps everything" │ It summarizes; root CLAUDE.md and recent skills are reattached, rest can be lost │
└─────────────────────────────────────────────────┴──────────────────────────────────────────────────────────────────────────────────┘

---

16. Applying it to your two repos

MyApp (ours):

- CLAUDE.md 82 lines — always-on index.
- .claude/rules/csharp.md — path-scoped musts.
- .claude/skills/csharp-standards/ — catalog + 3 references.
- .claude/agents/ — reviewer, scanner, check-runner.
- docs/standards/ — rationale.
- Compiler/editorconfig — enforcement.
- Why this shape: the goal is language standards and learning, so the reference body is large and progressive disclosure matters.

clean-architecture:

- CLAUDE.md 32 lines — strong index.
- 7 workflow skills + 4 references — correct use of skills for procedures.
- No rules/agents — acceptable because the index is tiny and ArchitectureTests enforce boundaries.
- Fixes: bootstrap must update CLAUDE.md; mark destructive skills disable-model-invocation; ca-review needs a non-git fallback.
- Why this shape: the goal is repeatable scaffolding workflows, so skills are the center of gravity.

Same principles, different center of gravity.

---

17. Beginner checklist

1. Start with a short CLAUDE.md (facts, commands, musts, pointers).
1. Put one-off procedures in skills with a trigger-rich description.
1. Put deep detail in references/ and link it from SKILL.md.
1. Add path-scoped rules only when CLAUDE.md starts growing or a rule is file-type-specific.
1. Add an agent only for isolation, tool restriction, or verbose output.
1. Enforce whatever you can in the compiler/analyzers/tests.
1. Never use @import for optional depth.
1. Validate with a fresh-session prompt, not just a validator.
1. Watch context with /context; watch agents with /tasks.
1. When in doubt: is this needed every session, sometimes, or on request? Put it in the matching tier.

---

18. Glossary

- Context window — the model's working memory; measured in tokens.
- Token — a piece of text (~¾ of a word).
- Harness — Claude Code: the program managing tools, files, permissions, context.
- Loader — harness code that scans a location and injects content at a defined time.
- Trigger — what causes injection: location, paths, description, or explicit invocation.
- Frontmatter — YAML at the top of a Markdown file, between --- lines.
- System prompt — the top-level instructions defining an agent's role.
- Tool — an action the model can request (Read, Edit, Bash, Skill, Agent, MCP).
- MCP — Model Context Protocol; connects the model to external systems as tools.
- Progressive disclosure — loading detail only when needed.
- Compaction — automatic summarization when context fills.
- Subagent — a separate context spawned for a task; returns a summary.
- Plugin — a packaged bundle of skills/agents/hooks/MCP for reuse.
- Hook — a script the harness runs at a lifecycle event.
- Permission mode — what the harness allows without asking (default, acceptEdits, plan, …).

- Hook — a script the harness runs at a lifecycle event.
- Permission mode — what the harness allows without asking (default, acceptEdits, plan, …).
  The doc is read on demand, not eagerly.

--- The doc is read on demand, not eagerly.

---

15. Common misconceptions

┌─────────────────────────────────────────────────┬──────────────────────────────────────────────────────────────────────────────────┐
│ Misconception │ Reality │
├─────────────────────────────────────────────────┼──────────────────────────────────────────────────────────────────────────────────┤
│ "Links in CLAUDE.md make skills load" │ No. Loaders scan directories; links are advice │
├─────────────────────────────────────────────────┼──────────────────────────────────────────────────────────────────────────────────┤
│ "@import is better than a path" │ It is eager and defeats tiering │
├─────────────────────────────────────────────────┼──────────────────────────────────────────────────────────────────────────────────┤
│ "Skills are always in context" │ Only descriptions are; bodies load on invocation │
├─────────────────────────────────────────────────┼──────────────────────────────────────────────────────────────────────────────────┤
│ "Rules are enforcement" │ They are advice delivered mechanically │
├─────────────────────────────────────────────────┼──────────────────────────────────────────────────────────────────────────────────┤
│ "A subagent is a skill with more power" │ It is a separate worker with no conversation │
├─────────────────────────────────────────────────┼──────────────────────────────────────────────────────────────────────────────────┤
│ "The agent can ask me if something is unclear" │ No AskUserQuestion in subagents │
├─────────────────────────────────────────────────┼──────────────────────────────────────────────────────────────────────────────────┤
│ "All agents get my tools" │ Only their tools list │
├─────────────────────────────────────────────────┼──────────────────────────────────────────────────────────────────────────────────┤
│ "MCP is the same as a skill" │ MCP provides tools; skills provide procedure │
├─────────────────────────────────────────────────┼──────────────────────────────────────────────────────────────────────────────────┤
│ "A long SKILL.md is fine because it loads once" │ It stays for the session; still a recurring cost │
├─────────────────────────────────────────────────┼──────────────────────────────────────────────────────────────────────────────────┤
│ "Path globs work everywhere" │ They are relative to the working directory │
├─────────────────────────────────────────────────┼──────────────────────────────────────────────────────────────────────────────────┤
│ "Plugin agents behave like project agents" │ They ignore permissionMode, hooks, mcpServers, initialPrompt │
├─────────────────────────────────────────────────┼──────────────────────────────────────────────────────────────────────────────────┤
│ "Compaction keeps everything" │ It summarizes; root CLAUDE.md and recent skills are reattached, rest can be lost │
└─────────────────────────────────────────────────┴──────────────────────────────────────────────────────────────────────────────────┘

---

16. Applying it to your two repos

MyApp (ours):

- CLAUDE.md 82 lines — always-on index.
- .claude/rules/csharp.md — path-scoped musts.
- .claude/skills/csharp-standards/ — catalog + 3 references.
- .claude/agents/ — reviewer, scanner, check-runner.
- docs/standards/ — rationale.
- Compiler/editorconfig — enforcement.
- Why this shape: the goal is language standards and learning, so the reference body is large and progressive disclosure matters.

clean-architecture:

- CLAUDE.md 32 lines — strong index.
- 7 workflow skills + 4 references — correct use of skills for procedures.
- No rules/agents — acceptable because the index is tiny and ArchitectureTests enforce boundaries.
- Fixes: bootstrap must update CLAUDE.md; mark destructive skills disable-model-invocation; ca-review needs a non-git fallback.
- Why this shape: the goal is repeatable scaffolding workflows, so skills are the center of gravity.

Same principles, different center of gravity.

---

17. Beginner checklist

1. Start with a short CLAUDE.md (facts, commands, musts, pointers).
1. Put one-off procedures in skills with a trigger-rich description.
1. Put deep detail in references/ and link it from SKILL.md.
1. Add path-scoped rules only when CLAUDE.md starts growing or a rule is file-type-specific.
1. Add an agent only for isolation, tool restriction, or verbose output.
1. Enforce whatever you can in the compiler/analyzers/tests.
1. Never use @import for optional depth.
1. Validate with a fresh-session prompt, not just a validator.
1. Watch context with /context; watch agents with /tasks.
1. When in doubt: is this needed every session, sometimes, or on request? Put it in the matching tier.

---

18. Glossary

- Context window — the model's working memory; measured in tokens.
- Token — a piece of text (~¾ of a word).
- Harness — Claude Code: the program managing tools, files, permissions, context.
- Loader — harness code that scans a location and injects content at a defined time.
- Trigger — what causes injection: location, paths, description, or explicit invocation.
- Frontmatter — YAML at the top of a Markdown file, between --- lines.
- System prompt — the top-level instructions defining an agent's role.
- Tool — an action the model can request (Read, Edit, Bash, Skill, Agent, MCP).
- MCP — Model Context Protocol; connects the model to external systems as tools.
- Progressive disclosure — loading detail only when needed.
- Compaction — automatic summarization when context fills.
- Subagent — a separate context spawned for a task; returns a summary.
- Plugin — a packaged bundle of skills/agents/hooks/MCP for reuse.
- Hook — a script the harness runs at a lifecycle event.
- Permission mode — what the harness allows without asking (default, acceptEdits, plan, …).

---

I'll run the dotnet-reviewer agent on that file, with build/format permissions so it can verify.

● Bash(timeout 300 claude -
