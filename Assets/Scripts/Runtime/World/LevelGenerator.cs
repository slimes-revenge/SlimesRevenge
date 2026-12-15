using System.Collections.Generic;
using UnityEngine;

namespace SlimesRevenge
{
    /// <summary>A generated level: its world, the rooms in path order, entrance and exit.</summary>
    public sealed class LevelLayout
    {
        public LevelLayout(World world, IReadOnlyList<RectInt> rooms)
        {
            World = world;
            Rooms = rooms;
        }

        public World World { get; }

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

            var world = new World(x + 1, band + 2, TerrainType.Wall);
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

            return new LevelLayout(world, rooms);
        }
    }
}
