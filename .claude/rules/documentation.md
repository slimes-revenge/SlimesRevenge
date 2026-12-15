# Documentation and decisions

Context ends; project knowledge must not. Anything whose loss would force someone to re-investigate, or would lead to a wrong decision, goes into `docs/`. `docs/` is committed with the code it describes.

## Where things live

| What | Where |
|---|---|
| What the project is, layout, commands, gotchas, where the docs are | `AGENTS.md` (written by hand) |
| How to build, play and test, for a person | `README.md` |
| Lasting knowledge about the game and the code | `docs/<topic>.md`, `docs/architecture/<topic>.md`, index in `docs/README.md` |
| Decisions a reader could take for a mistake | `docs/adr/NNNN-<title>.md` |
| Findings outside the task's scope, follow-ups, accepted debt, questions for the user, input only an outside party can supply | GitHub Issues of this repository (see "The tracker") |
| Where a piece of work stands | its issue and its pull request |
| Rules for agents | `.claude/rules/` |
| Repeatable procedures for agents | `.claude/skills/<name>/SKILL.md` |

Do not create task-, plan- or status-files anywhere in the repository or the checkout: the tracker is the only place for them.

Write new notes in English, short sentences. Existing notes in Russian stay as they are; continue a note in its own language.

## Knowledge notes (`docs/<topic>.md`)

Record:

- How a part of the game actually behaves when it is not obvious from one file: turn order, status queues, dominance, pathfinding, what a library really does.
- Dependencies between systems and contracts with libraries and packages (Unity Behavior, A* Pathfinding Project, Localization): what they really do, quirks, limits.
- Results of investigations: what was checked, what was found, what was ruled out.
- Implementation details a future change must respect.

Do not record: a list of files opened or changed, a diary of steps, anything the code or `git log` already says plainly, secrets or personal data.

Update an existing note instead of creating a parallel one. A note describes the current state; delete statements that became false. Add every new note to `docs/README.md`. Describe what is merged into `dev`, not work in progress.

- **No history in notes.** Describe how it works now. Do not compare with how it worked before or write which PR changed it. That belongs in `git log` and ADRs.
- **Tunable values by name.** Name the constant, the ScriptableObject or the serialized field that holds a balance number; repeat the number only when the rule depends on it (a threshold the design is built around).
- **Secrets.** Never write a secret, a license or a signing key.

```md
<!-- Bad: history -->
Regeneration now grows on the pulse; before it grew on every volume refresh.

<!-- Good: current behaviour -->
Regeneration grows on `OnPulse`; the same dominant substance keeps its traits.
```

## Architecture decision records (`docs/adr/`)

Write an ADR when a decision is not obvious from the code and a future reader could take it for a mistake: an unusual structure, a rejected "obvious" alternative, a pinned Unity or package version, a vendored library, a constraint imposed by a tool or a store. Number sequentially, never reuse a number.

- **Only decisions that were actually made.** How a part of the game behaves is a knowledge note, not an ADR.
- **The title states the decision, not a comparison.** "A* Pathfinding Project is vendored under Assets", not "Vendoring vs UPM"; the rejected options go under Alternatives.

```md
# NNNN. <Decision in a short phrase>

Status: accepted | superseded by NNNN
Date: YYYY-MM-DD

## Context
What forced the decision. Constraints, facts, numbers.

## Decision
What we do.

## Alternatives
What else was considered and why it was rejected.

## Consequences
What becomes easier, harder, or must not be changed without revisiting this ADR.
```

Before changing code that an ADR covers, read the ADR. If the change contradicts it, write a new ADR that supersedes it (set the old one's status to `superseded by NNNN`); do not edit the decision of an accepted ADR.

## Feature notes (after every turn)

`docs/` describes how each feature of the game works, one feature per file (`docs/<feature>.md`, listed in `docs/README.md`).

- After every turn that changes the repository (code, tests, config, a commit), bring the notes of the features it touched up to date before the turn ends. A feature without a note gets one now, for the whole feature.
- A note says what the feature is for, its entry points, state and transitions, invariants and limits (by constant or field name), and the edge cases a change must respect.
- A change with no effect on any feature (formatting, CI, agent rules) says so in the report instead.

## The tracker (GitHub Issues)

All open work lives in this repository's GitHub Issues (`gh issue create` / `gh issue list`). There is no local plan file: do not create one. The repository is public, so an issue never holds a secret, a key, a license or personal data.

Write the issue in the same turn you notice the finding, before you answer. Mentioning it in the reply is not a record. A mistake of your own (a missed finding, a wrong claim, a broken build you let through) is recorded the same way.

While working on a task you notice things that are not part of it: a bug, a test that never runs, a wrong doc, a rule the code breaks, a missing file. They are out of scope, so you do not fix them now, and they are not ignored either: each becomes an issue.

- One issue per finding: where (`file:line`), what is wrong and what it causes, the proposed fix if you have one, and what it waits for (link the blocking issue by `#number`).
- Labels: `bug` (wrong behaviour), `enhancement` (cleanup, refactor, new work), `documentation` (a missing or wrong note). A player-facing issue also gets one component label `p1:*` / `p2:*` / `p3:*` (`player-expectations` rule).
- **Accepted debt** (kept on purpose) stays an open issue whose body starts with `**Accepted debt**`, the reason, and when to revisit.
- **Input only an outside party can supply** (a license, a store account, a key, a third party's answer) is an issue labelled `help wanted`: who supplies it, the exact step, what waits on it.
- Data loss (saves, serialized fields, scene references) is said in the title and named in the report every time until it is taken into work.
- A pull request that resolves an issue says `Closes #N`. An issue is closed when its fix is merged into `dev`, or with a comment saying why it is no longer needed.
- Before starting work, check the open issues for the area (`gh issue list --search <term>`) so a finding is not filed twice.

## Questions to the user

1. **File first, then ask.** Before asking the user anything, open an issue labelled `question` in the same turn: the date, the question in one sentence, the options, what waits on it (linked issues). The work it concerns gets its own issue.
2. **Every unanswered question**, whatever its weight, stays an open `question` issue and is asked again in the next report until it is answered. Then write the answer where it belongs (a note, an ADR, the issue it unblocks) and close the question with a comment that states the answer.

## Before finishing a task

Check whether the task changed something a note, an ADR, `AGENTS.md`, `README.md` or a rule states. Update them in the same change, and file follow-ups as issues instead of fixing unrelated things.
