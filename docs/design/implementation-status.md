# Implementation status

**Status:** Working (2026-12-15). What of the design is in the game. Only **Agreed** and **Working** items are tracked here; **Open** items are proposals and get no issue until they are decided. Every missing or partial item has one GitHub issue with a type label and one component label (`.claude/rules/player-expectations.md`). When an issue lands, its row moves to Done.

## The game today

- Two run kinds (`RunKind`): **Duel** — a 15×5 field, the slime against one chosen enemy with a 5-unit loadout from the menu — and **Campaign** — 20 generated levels at a chosen difficulty: each level is a chain of rooms and corridors with enemies per room and an exit to the next level ([level-generator.md](../level-generator.md)). There is no persistence between runs, no stops and no map themes yet.
- The turn engine, strike and puddle rules, statuses and their stacking, body order for hits, devouring corpses, enemy AI (Unity Behavior + A*) and the action log are in place.

Status: **Done** — in the game; **Partial** — some of it is; **Missing** — none of it is.

## turn-structure.md

| Item | Status | Issue |
| --- | --- | --- |
| Strict turns: slime, then every enemy; statuses pulse at the start of the owner's turn | Done | — |
| Enemies move N cells; fast enemies escaped by slowing (Instability) | Done | — |
| 2 action points per round, every action costs 1 | Missing | #100 |
| Affinity (heavy liquids) changes action points | Missing | #105 |
| Enemy turn order shown on the board | Missing | #101 |
| Walls block line of sight | Missing | #81 |
| Fast enemy dash: move and bite in one turn | Missing | #95 |

## actions.md

| Item | Status | Issue |
| --- | --- | --- |
| Strike, pour, devour, wait | Done | — |
| Gather from puddles, flasks and tanks | Done | — |
| Swap two adjacent units | Missing | #102 |
| Last-drop strike | Missing | #106 |
| Spit (ranged) | Missing — comes with the mechanic ladder | #93 |

## volume.md

| Item | Status | Issue |
| --- | --- | --- |
| Body ordered edge → centre; hits take from the edge | Done | — |
| Spending (strike, pour) takes from the edge | Missing — the code takes any chosen liquid from the centre | #103 |
| Affinity at 60 % of the current volume | Partial — the code needs 80 % | #104 |
| Start capacity by difficulty (10 / 7 / 6) | Partial — a constant 10 | #78 |
| Capacity grows to about 25 over a run | Missing | #107 |
| The body is the wallet | Missing — needs stops | #91 |

## growth.md

| Item | Status | Issue |
| --- | --- | --- |
| Corpses digest into body units; hits free room, drinking refills | Done | — |
| Poured liquid stays until taken; the slime's own puddle has no effect | Done | — |
| Softcore spawn pool with unlimited Water; Iron Man reserve fountain | Partial — 5 Water on the death cell | #116 |
| Fountains: flasks and tanks | Done | — |
| River refills the body; a flask on levels 1–2 | Done — 6 Water by the exit each level; the river's other liquids from level 8 wait for liquid choices | — |

## substances.md

| Item | Status | Issue |
| --- | --- | --- |
| Today's liquids and effects; stacking in strength, separate copies; one puddle per cell | Done | — |
| Flammable stacks additively | Missing — the code multiplies per copy | #109 |
| Oil removed; Fat and Sulfur | Missing | #110 |
| Reactions in the body (Water + Lava → Stone first) | Missing | #111 |
| Creature elements in combat | Missing | #112 |
| Physical and magical damage; Ectoplasm | Missing | #113 |
| Mercury affinity is defensive | Missing — Mercury affinity gives Invisible | #114 |
| The rest of the 17-liquid roster, rarity by biome | Missing — follows the roster and the generator | — |

## enemies.md

| Item | Status | Issue |
| --- | --- | --- |
| Enemies act alone; AI through Behavior graphs | Done | — |
| Every enemy brings a mechanic | Partial — only the Bat (Vampirism); five live enemies are stubs | #94 |
| Few heavy shooters; the Ballista trap | Missing | #89 |
| Guardian on the last level of a place | Missing | #88 |
| Hunters on Hard; the squad by difficulty | Missing | #90 |

## progression.md and vision.md

| Item | Status | Issue |
| --- | --- | --- |
| No survival meter | Done | — |
| Difficulty Easy / Normal / Hard | Partial — chosen at the start; sets enemy vision and room size; other levers open | #78 |
| Softcore by default; Iron Man chosen at the start | Done — the revive still happens on the death cell, the spawn pool is #116 | — |
| Level-1 kit: Water only | Done — the campaign slime starts with 6 Water; locking actions per level is #93 | — |
| One new mechanic per level; spit on level 2 | Missing | #93 |
| Past-slime puddle | Missing | #86 |
| Secret place (for example the smithy) | Missing | #87 |
| Achievements | Missing | #96 |

## levels.md, level-generator.md and route.md

| Item | Status | Issue |
| --- | --- | --- |
| A level is a chain of rooms, doorways and corridors; size by level and difficulty | Done | — |
| Enemies per room by level and difficulty | Done | — |
| Spawner from level 3 | Done — the Rat King and the Hive come with their enemies | — |
| Exit and the next level; 20 levels | Done — the 5 maps and their themes come with stops and themes | — |
| Chest rooms and mimics | Partial — visible chest rooms, mimic by difficulty; hidden entrances, real loot and a mimic creature open | #85 |
| River Water at the exit; early flasks | Done | — |
| Stops between maps | Missing | #91 |

## curios.md

| Item | Status | Issue |
| --- | --- | --- |
| Single-unit curios: ale, Aphrodisiac | Missing | #97 |
| Final pay-off by difficulty | Missing | #98 |
| One option drawn per place; unseen options weigh twice | Missing | #99 |

## Issues per component

| Component | Issues |
| --- | --- |
| `p1:brain` | 11 |
| `p1:challenge` | 11 |
| `p1:progression` | 9 |
| `p2:loot` | 5 |
| `p2:superpowers` | 3 |
