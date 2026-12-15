# Player expectations: what to work on first

Every game is judged by players on the same eight components; the genre decides their order. The ranking for this game, its reasoning and the source are in `docs/design/player-expectations.md`. Read it before proposing, designing or prioritising a feature.

## The ranking (labels)

| Label | Component | Tier | Color |
| --- | --- | --- | --- |
| `p1:brain` | Brain work | Must | `B60205` |
| `p1:challenge` | Challenge | Must | `B60205` |
| `p1:progression` | Character progression | Must | `B60205` |
| `p2:superpowers` | Superpowers | Should | `FBCA04` |
| `p2:loot` | Loot | Should | `FBCA04` |
| `p3:world` | Believable world | Later | `C5DEF5` |
| `p3:guns` | Guns and destruction | Later | `C5DEF5` |
| `p3:story` | Story | Later | `C5DEF5` |

The prefix is the priority: `p1` before `p2` before `p3`. The ranking is a design decision: it changes only when the user changes it, in `docs/design/player-expectations.md` and here together, and the labels are renamed or recoloured to match.

## Tag every player-facing issue

- Every issue about something the player sees or does (a mechanic, an enemy, a level, art, UI, balance) gets **exactly one** component label: the one it serves most. Pick by what the player gets, not by the code it touches.
- Engineering issues (refactors, tests, CI, tooling, docs, agent rules) get none; they keep `bug` / `enhancement` / `documentation`. A bug in a player-facing feature gets `bug` plus the feature's component.
- A feature that serves no component is questioned before it is built: say so to the user instead of tagging it at random.
- Tag an issue when you open it. When you meet an untagged player-facing issue, tag it.

## Decide by tier

- Work on `p1` before `p2`, and `p2` before `p3`, unless the user names the issue. Bugs that break play come first whatever their tier.
- `p3` work is "only if we are AAA": do not start it, or let a task grow into it, without the user's explicit yes.
- When you propose a feature or a design change, state its component and tier in the proposal and in its issue.
- When the user asks "what next", answer from the open `p1` issues first.

## Audit the backlog

When asked for a backlog review, or before planning a milestone:

1. Count open issues per component label (`gh issue list --state open --label <label> --json number --jq length`), and the design sections per component as in the note.
2. Compare with the ranking. Warning signs: `p1` components with little or no work; `p3` components with more work than a `p1` one; one favourite feature eating the effort; a game drifting into another genre (for example, more loot and progression than brain work turns it into an RPG).
3. Report the counts and the conclusions to the user and update the "Where the design work goes today" table in the note. The audit gives reasons for decisions; it does not take them.

## Creating or repairing the labels

Run once per repository, and again after the ranking changes (`--force` updates an existing label):

```bash
gh label create "p1:brain"       --color B60205 --force --description "Must: planning, chemistry, traps, thrift — a turn is a decision"
gh label create "p1:challenge"   --color B60205 --force --description "Must: difficulty, enemies, balance, Hard and Iron Man"
gh label create "p1:progression" --color B60205 --force --description "Must: the body grows; what you drink changes what you are"
gh label create "p2:superpowers" --color FBCA04 --force --description "Should: affinity and dominance perks, reactions as powers"
gh label create "p2:loot"        --color FBCA04 --force --description "Should: curios, chests, fountains, rare liquids"
gh label create "p3:world"       --color C5DEF5 --force --description "Later: route, biomes, art and tone of the world"
gh label create "p3:guns"        --color C5DEF5 --force --description "Later: weapon feel and destruction"
gh label create "p3:story"       --color C5DEF5 --force --description "Later: story beyond the premise"
```

Check with `gh label list`. A label that is renamed keeps its issues; never delete a component label that still has issues.
