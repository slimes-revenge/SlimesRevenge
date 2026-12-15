using System.Collections.Generic;
using UnityEngine;

namespace SlimesRevenge
{
    /// <summary>A generated level: its world, the rooms in path order, entrance and exit.</summary>
    public sealed class LevelLayout
    {
        public LevelLayout(
            World world,
            IReadOnlyList<RectInt> rooms,
            IReadOnlyList<Vector2Int> enemyCells,
            Vector2Int? spawnerCell,
            RectInt? chestRoom = null
        )
        {
            World = world;
            Rooms = rooms;
            EnemyCells = enemyCells;
            SpawnerCell = spawnerCell;
            ChestRoom = chestRoom;
        }

        /// <summary>A closed 3×3 dead end with a chest in its centre; null on most levels.</summary>
        public RectInt? ChestRoom { get; }

        public Vector2Int? Chest => ChestRoom is RectInt room ? CenterOf(room) : (Vector2Int?)null;

        /// <summary>The corridor cell next to the chest room; walled while a mimic lives.</summary>
        public Vector2Int? ChestDoor =>
            ChestRoom is RectInt room
                ? new Vector2Int(CenterOf(room).x, room.y - 1)
                : (Vector2Int?)null;

        public World World { get; }

        /// <summary>
        /// From level <see cref="Spawner.FirstLevel"/>: the centre of the middle room, never the
        /// entrance or exit room. Null on earlier levels.
        /// </summary>
        public Vector2Int? SpawnerCell { get; }

        /// <summary>Where enemies start: none in the entrance room, a per-room count elsewhere.</summary>
        public IReadOnlyList<Vector2Int> EnemyCells { get; }

        /// <summary>Room interiors (walkable), from the entrance room to the exit room.</summary>
        public IReadOnlyList<RectInt> Rooms { get; }

        public Vector2Int Entrance => CenterOf(Rooms[0]);

        public Vector2Int Exit => CenterOf(Rooms[Rooms.Count - 1]);

        public static Vector2Int CenterOf(RectInt room) =>
            new Vector2Int(room.x + (room.width - 1) / 2, room.y + (room.height - 1) / 2);
    }

    /// <summary>
    /// Builds a level as a chain of rectangular rooms from the entrance to the exit, joined by
    /// one-cell-wide corridors of <see cref="CorridorLength"/> cells; everything else is wall
    /// (docs/design/level-generator.md). Rooms run left to right; each room shares at least one
    /// row with the previous one so the corridor between them is straight.
    /// </summary>
    public static class LevelGenerator
    {
        public const int CorridorLength = 2;

        /// <summary>Base room side per difficulty before level growth: Easy 5–7, Normal 6–8, Hard 7–9.</summary>
        private static readonly (int Min, int Max)[] BaseSide = { (5, 7), (6, 8), (7, 9) };

        private const int SideCap = 11;
        private const int HardSideCap = 13;
        private const int LevelsPerSideStep = 3;

        /// <summary>Rooms on a level: 4 + ⌈level / 2⌉ (5 on level 1, 14 on level 20).</summary>
        public static int RoomCount(int level) => 4 + (Mathf.Max(1, level) + 1) / 2;

        /// <summary>
        /// Room side range: the base for the difficulty, the upper bound +1 every 3 levels up to 11
        /// (Hard 13); the lower bound is raised to 2 × vision + 1 so a corner stays out of an
        /// enemy's sight.
        /// </summary>
        public static (int Min, int Max) RoomSide(int level, Difficulty difficulty)
        {
            var (min, max) = BaseSide[(int)difficulty];
            var cap = difficulty == Difficulty.Hard ? HardSideCap : SideCap;
            max = Mathf.Min(cap, max + (Mathf.Max(1, level) - 1) / LevelsPerSideStep);
            min = Mathf.Max(min, 2 * DifficultyRules.EnemyVision(difficulty) + 1);
            return (min, Mathf.Max(min, max));
        }

        /// <summary>
        /// Enemies per room (docs/design/level-generator.md#size): levels 1–4 Easy 1, Normal 1–2,
        /// Hard 1–2; from level 5 Easy 1–2, Normal 1–3, Hard 2–3.
        /// </summary>
        public static (int Min, int Max) EnemiesPerRoom(int level, Difficulty difficulty)
        {
            var early = level < 5;
            return difficulty switch
            {
                Difficulty.Easy => early ? (1, 1) : (1, 2),
                Difficulty.Hard => early ? (1, 2) : (2, 3),
                _ => early ? (1, 2) : (1, 3),
            };
        }

        public static LevelLayout Generate(int level, Difficulty difficulty, IRng rng)
        {
            var (min, max) = RoomSide(level, difficulty);
            var count = RoomCount(level);
            var sizes = new Vector2Int[count];
            for (var i = 0; i < count; i++)
            {
                sizes[i] = new Vector2Int(
                    min + rng.Pick(max - min + 1),
                    min + rng.Pick(max - min + 1)
                );
            }

            // A band of rows the rooms move up and down in; a one-cell wall border around it.
            var band = max + max / 2;
            var rooms = new List<RectInt>(count);
            var corridors = new List<Vector2Int>();
            var x = 1;
            for (var i = 0; i < count; i++)
            {
                var size = sizes[i];
                int y;
                if (i == 0)
                {
                    y = 1 + rng.Pick(band - size.y + 1);
                }
                else
                {
                    var previous = rooms[i - 1];
                    var low = Mathf.Max(1, previous.y - size.y + 1);
                    var high = Mathf.Min(1 + band - size.y, previous.yMax - 1);
                    y = low + rng.Pick(high - low + 1);

                    var rowLow = Mathf.Max(previous.y, y);
                    var rowHigh = Mathf.Min(previous.yMax, y + size.y) - 1;
                    var row = rowLow + rng.Pick(rowHigh - rowLow + 1);
                    for (var step = 0; step < CorridorLength; step++)
                    {
                        corridors.Add(new Vector2Int(x + step, row));
                    }

                    x += CorridorLength;
                }

                rooms.Add(new RectInt(x, y, size.x, size.y));
                x += size.x;
            }

            // On a chest level, rows above the band leave room for the chest room.
            var rise = IsChestLevel(level) ? ChestRise : 0;
            var world = new World(x + 1, band + 2 + rise, TerrainType.Wall);
            foreach (var room in rooms)
            {
                foreach (var cell in room.allPositionsWithin)
                {
                    world.SetTerrain(cell, TerrainType.Grass);
                }
            }

            foreach (var cell in corridors)
            {
                world.SetTerrain(cell, TerrainType.Grass);
            }

            Vector2Int? spawner =
                level >= Spawner.FirstLevel
                    ? LevelLayout.CenterOf(rooms[rooms.Count / 2])
                    : (Vector2Int?)null;
            var exit = LevelLayout.CenterOf(rooms[rooms.Count - 1]);
            var enemies = PlaceEnemies(rooms, level, difficulty, rng, exit, spawner);
            PlaceWater(world, rooms, level, rng, exit, spawner, enemies);
            var chestRoom = PlaceChestRoom(world, rooms, level, rng);
            return new LevelLayout(world, rooms, enemies, spawner, chestRoom);
        }

        /// <summary>Side of the closed chest room (docs/design/level-generator.md#secret-rooms-and-chests).</summary>
        public const int ChestRoomSide = 3;

        /// <summary>Chance of a chest room on a chest level, percent (balance's working 60 %).</summary>
        public const int ChestRoomChance = 60;

        private const int ChestRise = CorridorLength + ChestRoomSide;

        /// <summary>
        /// A chest level is the second level of each map from map 2: 6, 10, 14, 18 (one chest
        /// room per map at <see cref="ChestRoomChance"/> %).
        /// </summary>
        public static bool IsChestLevel(int level) => level >= 6 && (level - 2) % 4 == 0;

        /// <summary>
        /// A closed 3×3 dead end above a middle room (not the entrance, exit or spawner room),
        /// joined by a straight corridor of <see cref="CorridorLength"/> cells up from the room's
        /// centre column. Null when the level has none.
        /// </summary>
        private static RectInt? PlaceChestRoom(
            World world,
            List<RectInt> rooms,
            int level,
            IRng rng
        )
        {
            if (!IsChestLevel(level) || rng.Pick(100) >= ChestRoomChance)
            {
                return null;
            }

            var hosts = new List<int>();
            for (var i = 1; i < rooms.Count - 1; i++)
            {
                if (i != rooms.Count / 2)
                {
                    hosts.Add(i);
                }
            }

            var host = rooms[hosts[rng.Pick(hosts.Count)]];
            var column = LevelLayout.CenterOf(host).x;
            for (var step = 0; step < CorridorLength; step++)
            {
                world.SetTerrain(new Vector2Int(column, host.yMax + step), TerrainType.Grass);
            }

            var bottom = host.yMax + CorridorLength;
            var chest = new RectInt(column - 1, bottom, ChestRoomSide, ChestRoomSide);
            foreach (var cell in chest.allPositionsWithin)
            {
                world.SetTerrain(cell, TerrainType.Grass);
            }

            return chest;
        }

        /// <summary>Drinks of Water the river gives at the exit of every level.</summary>
        public const int RiverWater = 6;

        /// <summary>The last level with a flask of Water (levels 1–2).</summary>
        public const int LastFlaskLevel = 2;

        /// <summary>
        /// The river's Water: a tank of <see cref="RiverWater"/> drinks on the cell left of the
        /// exit; on levels 1–<see cref="LastFlaskLevel"/> one flask of Water on a free cell of a
        /// middle room (docs/design/level-generator.md#things-placed-on-the-floor).
        /// </summary>
        private static void PlaceWater(
            World world,
            List<RectInt> rooms,
            int level,
            IRng rng,
            Vector2Int exit,
            Vector2Int? spawner,
            List<Vector2Int> enemies
        )
        {
            var river = new Substance[RiverWater];
            for (var i = 0; i < river.Length; i++)
            {
                river[i] = new Water();
            }

            world.Floor.TryPlaceFountain(exit + Vector2Int.left, Fountain.Tank(river));

            if (level > LastFlaskLevel)
            {
                return;
            }

            var room = rooms[1 + rng.Pick(rooms.Count - 2)];
            var free = new List<Vector2Int>();
            foreach (var cell in room.allPositionsWithin)
            {
                if (cell != spawner && !enemies.Contains(cell))
                {
                    free.Add(cell);
                }
            }

            world.Floor.TryPlaceFountain(free[rng.Pick(free.Count)], Fountain.Flask(new Water()));
        }

        private static List<Vector2Int> PlaceEnemies(
            List<RectInt> rooms,
            int level,
            Difficulty difficulty,
            IRng rng,
            Vector2Int exit,
            Vector2Int? spawner
        )
        {
            var (min, max) = EnemiesPerRoom(level, difficulty);
            var cells = new List<Vector2Int>();
            for (var i = 1; i < rooms.Count; i++)
            {
                var free = new List<Vector2Int>();
                foreach (var cell in rooms[i].allPositionsWithin)
                {
                    // The exit and the spawner stay free.
                    if (cell != exit && cell != spawner)
                    {
                        free.Add(cell);
                    }
                }

                var count = min + rng.Pick(max - min + 1);
                for (var n = 0; n < count; n++)
                {
                    var pick = rng.Pick(free.Count);
                    cells.Add(free[pick]);
                    free.RemoveAt(pick);
                }
            }

            return cells;
        }
    }
}
