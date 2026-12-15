# Softcore revive

What happens when the slime is defeated, by game mode.

## Modes

- `GameMode.Softcore` — the main mode: a defeat revives the slime. `GameMode.IronMan` — a defeat ends the run. Iron Man is not a difficulty (Hard is not Iron Man).
- A new campaign asks for the mode after the difficulty (Main menu → Campaign → difficulty → Softcore / Iron Man). `RunConfig.Mode` carries it (default Softcore) and survives the editor's domain reload; `WorldView` sets `GameSettings.Mode` from it when the run starts, and nothing changes it during the run.
- A duel is always Iron Man: a sandbox fight that ends on a defeat.

## Defeat flow

`TurnManager` handles a defeat once (`IsGameOver` guards repeats):

1. `IsGameOver = true`, the player creature `Die()`s, `PlayerDefeated` fires.
2. In `Softcore`, if `TrySoftcoreContinue` is bound and returns `true`, `IsGameOver` goes back to `false` and the run continues on the same board.
3. Otherwise (`IronMan`, nothing bound, or the revive failed) the `GameOverScreen` is shown and the run returns to the main menu.

`WorldView` binds `TrySoftcoreContinue` to `SoftcoreRevive.TryContinue(turnManager, slime, Map)` for a campaign level, before `TurnManager.Bind`; the duel binds nothing.

## What a revive does (`SoftcoreRevive.TryContinue`)

1. Returns `false` for a null player.
2. Aborts a `Digesting` meal without granting its reward, then clears all statuses.
3. Replaces the volume with `SpawnPoolWater` units of water. Whatever the slime held before is lost.
4. Reactivates the creature's `GameObject` if it was disabled; a `Slime` gets `SetMaxHitPoints(0)` (its life is its volume, not hit points).
5. Recomputes volume statuses (`RefreshVolumeStatuses`) and returns `IsAlive`.

The slime stays on the cell where it died. The design places it next to a spawning pool; that pool does not exist yet (`TODO(SpawnPool)` in `SoftcoreRevive`).

## Tests

`DigestionDevourTests` (revive during a meal) and `StatusTickOrderTests` (revive after a status tick) assert `SpawnPoolWater` units, all water.
