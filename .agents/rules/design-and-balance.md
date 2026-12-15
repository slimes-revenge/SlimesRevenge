# Design and balance practice

Applies to everyone who designs or balances the game: lore, balance, the simulator and the game.

## Reading simulator results

- Every win rate is reported with its 95 % interval (at 20 seeds a cell is about ±21 points, at 50 about ±14). A result whose interval crosses the target is **inconclusive**, not pass or fail; add seeds only to those cells.
- Two tunings are compared on the same seeds. The report counts the flips per seed (won → lost, lost → won), not only the change in win rate.
- Bots are never changed to reach a target. A bot change needs a written reason ("a plausible player does this"), made before seeing results, and runs in its own batch, never together with a change of the enemy law.
- An enemy multiplier below ×0.5 is a finding, not a tuning result: report the cause (bot, reactions, body economy) instead of applying it.
- A balance proposal goes out only if it holds across all policies and seed sets. One that flips between them is marked **decide later**.
- Each proposal carries one line: lever → mechanism → metric it moves → why the player cannot route around it.

## Designing

- Every proposal names the game pillar it serves. Once the pillars are confirmed, a proposal that serves none is not made.
- **Attention budget:** count the systems the player must actively manage in one fight on each map (body order, affinity, reactions, heavy liquids, puddles, enemy vision, element dominance, statuses). More than 4 is flagged.
- **Teach before test:** a new liquid or enemy first appears where it cannot kill the player, not on the hardest level of a map.
- Every cause of a loss is readable in the game: shown before it happens, or named on the death screen.
- Per map, keep a **worst-case stack table**: every multiplier that can hit one target at once, multiplied together, against enemy HP on that map.
- **One owner per number:** balance. The same constant may appear in balance's working values, the simulator config, the game's data, [`docs/design/`](../../docs/design/) and the bestiary; a mismatch found anywhere is reported to the coordinator.
- Findings sent to the coordinator are tagged P0–P3 (impact × reach × confidence).
