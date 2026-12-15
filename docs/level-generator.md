# Level generator

How a campaign level is built in code. The design spec is [design/level-generator.md](design/level-generator.md); what of it is built is tracked in [design/implementation-status.md](design/implementation-status.md).

## Entry points

- `LevelGenerator.Generate(level, difficulty, rng)` returns a `LevelLayout`: the `World`, the room interiors in path order (`Rooms`), `Entrance` (centre of the first room), `Exit` (centre of the last) and `EnemyCells`.
- `WorldView.BootstrapCampaign` builds level 1 at the run's difficulty with a fresh `SystemRng`. The slime starts at the entrance; an enemy stands on every cell of `EnemyCells`, cycling `CreatureCatalog.Opponents`.
- The same seed (`new SystemRng(seed)`) gives the same level.

## Shape

- The world starts as wall. Rooms are rectangles carved left to right; a straight corridor of `LevelGenerator.CorridorLength` (2) cells, one cell wide, joins each room to the next. Nothing else is open, and a one-cell wall border closes the map.
- Each room shares at least one row with the previous room, so the corridor is a straight line on a row both rooms have. Rooms move up and down inside a band of `max side × 1.5` rows.
- Room count: `LevelGenerator.RoomCount` = 4 + ⌈level / 2⌉.
- Room side: `LevelGenerator.RoomSide` — the base range per difficulty (Easy 5–7, Normal 6–8, Hard 7–9), the upper bound +1 every 3 levels up to 11 (Hard 13), and the lower bound raised to 2 × enemy vision + 1 (`DifficultyRules.EnemyVision`), so every room has a corner out of an enemy's sight. With vision 3 / 4 that lifts Normal to 7 and Hard to 9.
- Width and height of a room are drawn separately from that range.

## Enemies

- No enemy in the entrance room. Every other room gets a count from `LevelGenerator.EnemiesPerRoom`: levels 1–4 Easy 1, Normal 1–2, Hard 1–2; from level 5 Easy 1–2, Normal 1–3, Hard 2–3. Each stands alone on a random free cell of its room.
- Enemies are drawn after the rooms, so a seed's layout does not depend on them.
- The entrance room is at least as wide as 2 × vision + 1 and a corridor separates it from the next room, so no enemy starts within sight of the slime.

## Water on the floor

- Every level: the river's Water, a tank of `LevelGenerator.RiverWater` (6) drinks on the cell left of the exit, inside the exit room.
- Levels 1–`LevelGenerator.LastFlaskLevel` (2): one flask of 1 Water on a free cell of a random middle room (never the entrance or exit room, never an enemy's or the spawner's cell).
- Both are `Fountain`s ([puddles.md](puddles.md#фонтаны)), gathered one drink per action. They are drawn after the enemies, so a seed's rooms and enemies do not depend on them.
- Not yet: from level 8 the river alternates Water with the run's chosen liquids (that needs the liquid choices).

## Chest room

- A chest level is the second level of each map from map 2 (`LevelGenerator.IsChestLevel`: 6, 10, 14, 18). On it a chest room appears with `LevelGenerator.ChestRoomChance` (60 %), so about one per map. These are working choices: the design gives "one chest room per map from map 2 at 60 %" without a level.
- The room is a closed `ChestRoomSide` (3) square, a dead end above a middle room (never the entrance, exit or spawner room), joined by a straight corridor of 2 cells up from that room's centre column. On a chest level the world keeps `CorridorLength + ChestRoomSide` spare wall rows on top for it. Its entrance is visible; how hidden entrances are found is still open in the design.
- The chest stands in the centre (`LevelLayout.Chest`, a gold tile). `ChestRoom` holds the rules; `WorldView` calls it at the start of each slime turn. When the slime stands on the chest it opens (`ChestRoom.Open`):
  - with `DifficultyRules.MimicChance` (25 / 50 / 75 %) it is a mimic: an enemy from the cast appears on a free cell of the room (a stand-in until a mimic creature exists). `ChestRoom.UpdateDoor` walls the door cell (`LevelLayout.ChestDoor`) as soon as it is free and opens it once the mimic is dead or gone — no running out, no kiting. With no free cell in the room the chest gives loot instead;
  - otherwise it leaves a tank of three drinks of one random liquid other than Water and Blood — a placeholder until loot is designed.

## Spawner

- From level `Spawner.FirstLevel` (3) a level has one spawner: `LevelLayout.SpawnerCell`, the centre of the middle room (never the entrance or exit room, and never an enemy's start cell). It is marked with a purple tile.
- `Spawner.OnSlimeRound` counts the slime's rounds (`TurnManager.PlayerTurnBegan`). Every `Spawner.RoundsPerRelease` (15) rounds it releases one enemy on its cell, a random kind from the cast with the run's difficulty, as long as fewer than `Spawner.MaxAlive` (2) of its own enemies live and nothing stands on the cell; a missed release waits for the next one. `TurnManager.AddOccupant` puts the new enemy on the board.

## Exit and the next level

- The exit is the centre of the last room (`LevelLayout.Exit`), marked with a blue tile and never given an enemy.
- `TurnManager.ExitCell` holds it; after an action that leaves the living slime on it, `TurnManager.ExitReached` fires.
- `WorldView.OnExitReached` builds level N+1 (`LoadCampaignLevel`): the old level's creatures are destroyed, a new map is generated at the run's difficulty, the slime moves to the new entrance with its body and statuses, and the log shows "Level N". A corpse the slime is still digesting is kept, hidden, until `Digesting` finishes it.
- After level `RunConfig.CampaignLevels` (20) the exit ends the run: `TurnManager.CompleteRun` stops input and shows the end screen ("Run complete") with the way back to the menu.

## Drawing

- `WorldView.Paint` puts grass only on walkable cells; walls get no tile, and the dark background reads as rock. Decorations go on walkable cells only.
- The camera frames the whole map (`WorldView.FrameCamera`), which fits level 1; wider levels need a following camera (#119).
