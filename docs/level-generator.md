# Level generator

How a campaign level is built in code. The design spec is [design/level-generator.md](design/level-generator.md); what of it is built is tracked in [design/implementation-status.md](design/implementation-status.md).

## Entry points

- `LevelGenerator.Generate(level, difficulty, rng)` returns a `LevelLayout`: the `World`, the room interiors in path order (`Rooms`), `Entrance` (centre of the first room) and `Exit` (centre of the last).
- `WorldView.BootstrapCampaign` builds level 1 at the run's difficulty with a fresh `SystemRng`. The slime starts at the entrance; until enemies per room arrive (#82), one enemy stands in the centre of every room after the first, cycling `CreatureCatalog.Opponents`.
- The same seed (`new SystemRng(seed)`) gives the same level.

## Shape

- The world starts as wall. Rooms are rectangles carved left to right; a straight corridor of `LevelGenerator.CorridorLength` (2) cells, one cell wide, joins each room to the next. Nothing else is open, and a one-cell wall border closes the map.
- Each room shares at least one row with the previous room, so the corridor is a straight line on a row both rooms have. Rooms move up and down inside a band of `max side × 1.5` rows.
- Room count: `LevelGenerator.RoomCount` = 4 + ⌈level / 2⌉.
- Room side: `LevelGenerator.RoomSide` — the base range per difficulty (Easy 5–7, Normal 6–8, Hard 7–9), the upper bound +1 every 3 levels up to 11 (Hard 13), and the lower bound raised to 2 × enemy vision + 1 (`DifficultyRules.EnemyVision`), so every room has a corner out of an enemy's sight. With vision 3 / 4 that lifts Normal to 7 and Hard to 9.
- Width and height of a room are drawn separately from that range.

## Drawing

- `WorldView.Paint` puts grass only on walkable cells; walls get no tile, and the dark background reads as rock. Decorations go on walkable cells only.
- The camera frames the whole map (`WorldView.FrameCamera`), which fits level 1; wider levels need a following camera (#119).
