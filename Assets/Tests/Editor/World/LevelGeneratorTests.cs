using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace SlimesRevenge.Tests
{
    /// <summary>
    /// A campaign level is a chain of rooms joined by 2-cell corridors, sized by level and
    /// difficulty (docs/design/level-generator.md#size), with the exit reachable from the entrance.
    /// </summary>
    public class LevelGeneratorTests
    {
        private static readonly int[] Levels = { 1, 2, 10, 20 };
        private const int Seeds = 12;

        [TestCase(1, 5)]
        [TestCase(2, 5)]
        [TestCase(3, 6)]
        [TestCase(20, 14)]
        public void RoomCount_IsFourPlusHalfTheLevelRoundedUp(int level, int rooms)
        {
            Assert.AreEqual(rooms, LevelGenerator.RoomCount(level));
        }

        [TestCase(1, Difficulty.Easy, 5, 7)]
        [TestCase(1, Difficulty.Normal, 7, 8)]
        [TestCase(1, Difficulty.Hard, 9, 9)]
        [TestCase(4, Difficulty.Easy, 5, 8)]
        [TestCase(20, Difficulty.Normal, 7, 11)]
        [TestCase(20, Difficulty.Hard, 9, 13)]
        public void RoomSide_GrowsWithLevel_AndLeavesACornerOutOfSight(
            int level,
            Difficulty difficulty,
            int min,
            int max
        )
        {
            Assert.AreEqual((min, max), LevelGenerator.RoomSide(level, difficulty));
            Assert.GreaterOrEqual(min, 2 * DifficultyRules.EnemyVision(difficulty) + 1);
        }

        [Test]
        public void EveryLevel_IsAChainOfRoomsWithAReachableExit()
        {
            foreach (Difficulty difficulty in System.Enum.GetValues(typeof(Difficulty)))
            {
                foreach (var level in Levels)
                {
                    for (var seed = 0; seed < Seeds; seed++)
                    {
                        var layout = LevelGenerator.Generate(
                            level,
                            difficulty,
                            new SystemRng(seed)
                        );
                        var label = $"{difficulty} L{level} seed {seed}";
                        AssertChain(layout, level, difficulty, label);
                    }
                }
            }
        }

        [TestCase(1, Difficulty.Easy, 1, 1)]
        [TestCase(4, Difficulty.Easy, 1, 1)]
        [TestCase(5, Difficulty.Hard, 2, 3)]
        [TestCase(4, Difficulty.Normal, 1, 2)]
        [TestCase(4, Difficulty.Hard, 1, 2)]
        [TestCase(5, Difficulty.Easy, 1, 2)]
        [TestCase(5, Difficulty.Normal, 1, 3)]
        [TestCase(20, Difficulty.Hard, 2, 3)]
        public void EnemiesPerRoom_FollowTheTable(
            int level,
            Difficulty difficulty,
            int min,
            int max
        )
        {
            Assert.AreEqual((min, max), LevelGenerator.EnemiesPerRoom(level, difficulty));
        }

        [Test]
        public void Enemies_StandSinglyInEveryRoomButTheEntrance_OutOfSightOfTheSlime()
        {
            foreach (Difficulty difficulty in System.Enum.GetValues(typeof(Difficulty)))
            {
                foreach (var level in Levels)
                {
                    for (var seed = 0; seed < Seeds; seed++)
                    {
                        var layout = LevelGenerator.Generate(
                            level,
                            difficulty,
                            new SystemRng(seed)
                        );
                        var label = $"{difficulty} L{level} seed {seed}";
                        AssertEnemies(layout, level, difficulty, label);
                    }
                }
            }
        }

        [Test]
        public void SameSeed_BuildsTheSameLevel()
        {
            var a = LevelGenerator.Generate(5, Difficulty.Normal, new SystemRng(7));
            var b = LevelGenerator.Generate(5, Difficulty.Normal, new SystemRng(7));

            CollectionAssert.AreEqual(a.Rooms, b.Rooms);
            CollectionAssert.AreEqual(a.EnemyCells, b.EnemyCells);
        }

        private static void AssertEnemies(
            LevelLayout layout,
            int level,
            Difficulty difficulty,
            string label
        )
        {
            var (min, max) = LevelGenerator.EnemiesPerRoom(level, difficulty);
            var vision = DifficultyRules.EnemyVision(difficulty);
            CollectionAssert.AllItemsAreUnique(layout.EnemyCells, $"{label}: two on one cell");
            CollectionAssert.DoesNotContain(
                layout.EnemyCells,
                layout.Exit,
                $"{label}: on the exit"
            );
            for (var i = 0; i < layout.Rooms.Count; i++)
            {
                var room = layout.Rooms[i];
                var inRoom = layout.EnemyCells.Count(room.Contains);
                if (i == 0)
                {
                    Assert.AreEqual(0, inRoom, $"{label}: enemy in the entrance room");
                    continue;
                }

                Assert.That(inRoom, Is.InRange(min, max), $"{label}: room {i}");
            }

            foreach (var cell in layout.EnemyCells)
            {
                Assert.IsTrue(layout.World.IsTerrainWalkable(cell), $"{label}: {cell} in a wall");
                Assert.Greater(
                    GridStep.Chebyshev(cell, layout.Entrance),
                    vision,
                    $"{label}: {cell} sees the entrance"
                );
            }
        }

        private static void AssertChain(
            LevelLayout layout,
            int level,
            Difficulty difficulty,
            string label
        )
        {
            var world = layout.World;
            var rooms = layout.Rooms;
            var (min, max) = LevelGenerator.RoomSide(level, difficulty);

            Assert.AreEqual(LevelGenerator.RoomCount(level), rooms.Count, label);
            foreach (var room in rooms)
            {
                Assert.That(room.width, Is.InRange(min, max), label);
                Assert.That(room.height, Is.InRange(min, max), label);
                foreach (var cell in room.allPositionsWithin)
                {
                    Assert.IsTrue(world.IsTerrainWalkable(cell), $"{label}: room cell {cell}");
                }
            }

            for (var x = 0; x < world.Width; x++)
            {
                Assert.IsTrue(world.IsWall(new Vector2Int(x, 0)), $"{label}: open bottom edge");
                Assert.IsTrue(world.IsWall(new Vector2Int(x, world.Height - 1)), label);
            }

            for (var y = 0; y < world.Height; y++)
            {
                Assert.IsTrue(world.IsWall(new Vector2Int(0, y)), $"{label}: open left edge");
                Assert.IsTrue(world.IsWall(new Vector2Int(world.Width - 1, y)), label);
            }

            // Rooms plus one straight 2-cell corridor per joint, nothing else open.
            var roomArea = rooms.Sum(r => r.width * r.height);
            var open = 0;
            for (var y = 0; y < world.Height; y++)
            {
                for (var x = 0; x < world.Width; x++)
                {
                    if (world.IsTerrainWalkable(new Vector2Int(x, y)))
                    {
                        open++;
                    }
                }
            }

            var chestArea =
                layout.ChestRoom != null
                    ? LevelGenerator.ChestRoomSide * LevelGenerator.ChestRoomSide
                        + LevelGenerator.CorridorLength
                    : 0;
            Assert.AreEqual(
                roomArea + LevelGenerator.CorridorLength * (rooms.Count - 1) + chestArea,
                open,
                $"{label}: corridors"
            );

            for (var i = 1; i < rooms.Count; i++)
            {
                var previous = rooms[i - 1];
                Assert.AreEqual(
                    LevelGenerator.CorridorLength,
                    rooms[i].x - previous.xMax,
                    $"{label}: gap between rooms {i - 1} and {i}"
                );

                // The gap holds one straight corridor, one cell wide, on a row both rooms have.
                var corridorRows = Enumerable
                    .Range(0, world.Height)
                    .Where(y => world.IsTerrainWalkable(new Vector2Int(previous.xMax, y)))
                    .ToList();
                Assert.AreEqual(1, corridorRows.Count, $"{label}: corridor {i} width");
                var row = corridorRows[0];
                Assert.IsTrue(
                    world.IsTerrainWalkable(new Vector2Int(previous.xMax + 1, row)),
                    $"{label}: corridor {i} is broken"
                );
                Assert.IsTrue(
                    row >= previous.y && row < previous.yMax,
                    $"{label}: corridor {i} misses room {i - 1}"
                );
                Assert.IsTrue(
                    row >= rooms[i].y && row < rooms[i].yMax,
                    $"{label}: corridor {i} misses room {i}"
                );
            }

            var path = GridPath.Find(world, layout.Entrance, new[] { layout.Exit }, world.IsWall);
            Assert.IsNotNull(path, $"{label}: exit unreachable");
        }
    }
}
