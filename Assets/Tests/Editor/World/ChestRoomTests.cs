using NUnit.Framework;
using UnityEngine;

namespace SlimesRevenge.Tests
{
    /// <summary>
    /// A chest room is a closed 3×3 dead end off the path, one per map from map 2 at 60 %;
    /// a chest is a mimic 25 / 50 / 75 % by difficulty
    /// (docs/design/level-generator.md#secret-rooms-and-chests).
    /// </summary>
    public class ChestRoomTests : SpawnFixture
    {
        private const int Seeds = 60;

        private static readonly RectInt Room = new RectInt(4, 5, 3, 3);
        private static readonly Vector2Int ChestCell = new Vector2Int(5, 6);
        private static readonly Vector2Int Door = new Vector2Int(5, 4);

        /// <summary>Returns the queued values in order (then 0).</summary>
        private sealed class QueuedRng : IRng
        {
            private readonly System.Collections.Generic.Queue<int> picks;

            public QueuedRng(params int[] picks)
            {
                this.picks = new System.Collections.Generic.Queue<int>(picks);
            }

            public int Pick(int count) =>
                picks.Count > 0 ? Mathf.Min(picks.Dequeue(), count - 1) : 0;

            public bool WanderRatherThanIdle() => false;
        }

        private static World OpenWorld()
        {
            var world = new World(10, 10, TerrainType.Wall);
            foreach (var cell in Room.allPositionsWithin)
            {
                world.SetTerrain(cell, TerrainType.Grass);
            }

            world.SetTerrain(Door, TerrainType.Grass);
            return world;
        }

        [Test]
        public void AMimic_AppearsInTheRoom_AndTheDoorClosesUntilItDies()
        {
            var world = OpenWorld();
            var chest = new ChestRoom(Room, ChestCell, Door);
            Creature mimic = null;

            var outcome = chest.Open(
                new QueuedRng(0, 2),
                Difficulty.Easy,
                _ => false,
                cell => mimic = Body(cell),
                out var loot
            );

            Assert.AreEqual(ChestOutcome.Mimic, outcome);
            Assert.IsNull(loot);
            Assert.IsTrue(Room.Contains(mimic.Cell));
            Assert.AreNotEqual(ChestCell, mimic.Cell);

            Assert.IsTrue(chest.UpdateDoor(world, _ => false));
            Assert.IsTrue(world.IsWall(Door), "No running out while the mimic lives.");

            mimic.Die();
            Assert.IsTrue(chest.UpdateDoor(world, _ => false));
            Assert.IsFalse(world.IsWall(Door), "The door opens once the mimic is dead.");
        }

        [Test]
        public void ADoorWithSomeoneInIt_ClosesAsSoonAsItIsFree()
        {
            var world = OpenWorld();
            var chest = new ChestRoom(Room, ChestCell, Door);
            chest.Open(new QueuedRng(0), Difficulty.Hard, _ => false, Body, out _);

            Assert.IsFalse(chest.UpdateDoor(world, cell => cell == Door));
            Assert.IsFalse(world.IsWall(Door));

            Assert.IsTrue(chest.UpdateDoor(world, _ => false));
            Assert.IsTrue(world.IsWall(Door));
        }

        [Test]
        public void AMimicThatIsGone_OpensTheDoor()
        {
            var world = OpenWorld();
            var chest = new ChestRoom(Room, ChestCell, Door);
            Creature mimic = null;
            chest.Open(
                new QueuedRng(0),
                Difficulty.Normal,
                _ => false,
                c => mimic = Body(c),
                out _
            );
            chest.UpdateDoor(world, _ => false);

            Object.DestroyImmediate(mimic.gameObject);

            Assert.IsTrue(chest.UpdateDoor(world, _ => false));
            Assert.IsFalse(world.IsWall(Door));
        }

        [Test]
        public void AboveTheMimicChance_TheChestGivesLoot_NotWaterOrBlood()
        {
            for (var kind = 0; kind < 8; kind++)
            {
                var world = OpenWorld();
                var chest = new ChestRoom(Room, ChestCell, Door);
                var outcome = chest.Open(
                    new QueuedRng(99, kind),
                    Difficulty.Hard,
                    _ => false,
                    Body,
                    out var loot
                );

                Assert.AreEqual(ChestOutcome.Loot, outcome);
                Assert.IsNotNull(loot);
                Assert.IsFalse(loot is Water || loot is Blood, $"{loot}");
                Assert.IsFalse(chest.UpdateDoor(world, _ => false));
                Assert.IsFalse(world.IsWall(Door));
            }
        }

        [Test]
        public void AFullRoom_GivesLootInsteadOfAMimic()
        {
            var chest = new ChestRoom(Room, ChestCell, Door);
            var outcome = chest.Open(
                new QueuedRng(0),
                Difficulty.Hard,
                _ => true,
                Body,
                out var loot
            );

            Assert.AreEqual(ChestOutcome.Loot, outcome);
            Assert.IsNotNull(loot);
        }

        [TestCase(Difficulty.Easy, 25)]
        [TestCase(Difficulty.Normal, 50)]
        [TestCase(Difficulty.Hard, 75)]
        public void MimicChance_FollowsTheDifficulty(Difficulty difficulty, int percent)
        {
            Assert.AreEqual(percent, DifficultyRules.MimicChance(difficulty));
        }

        [TestCase(1, false)]
        [TestCase(5, false)]
        [TestCase(6, true)]
        [TestCase(10, true)]
        [TestCase(14, true)]
        [TestCase(18, true)]
        [TestCase(20, false)]
        public void ChestLevels_AreTheSecondLevelOfMapsTwoToFive(int level, bool chest)
        {
            Assert.AreEqual(chest, LevelGenerator.IsChestLevel(level));
        }

        [Test]
        public void OnAChestLevel_AboutSixtyPercentHaveOne_AndNoOtherLevelDoes()
        {
            var with = 0;
            for (var seed = 0; seed < Seeds; seed++)
            {
                var layout = LevelGenerator.Generate(6, Difficulty.Normal, new SystemRng(seed));
                if (layout.ChestRoom != null)
                {
                    with++;
                }

                Assert.IsNull(
                    LevelGenerator.Generate(7, Difficulty.Normal, new SystemRng(seed)).ChestRoom
                );
            }

            Assert.That(with, Is.InRange(Seeds * 40 / 100, Seeds * 80 / 100));
        }

        [Test]
        public void AChestRoom_IsAClosedDeadEndReachableFromTheEntrance()
        {
            for (var seed = 0; seed < Seeds; seed++)
            {
                var layout = LevelGenerator.Generate(10, Difficulty.Hard, new SystemRng(seed));
                if (layout.ChestRoom == null)
                {
                    continue;
                }

                var room = layout.ChestRoom.Value;
                var world = layout.World;
                Assert.AreEqual(LevelGenerator.ChestRoomSide, room.width);
                Assert.AreEqual(LevelGenerator.ChestRoomSide, room.height);
                foreach (var cell in room.allPositionsWithin)
                {
                    Assert.IsTrue(world.IsTerrainWalkable(cell), $"seed {seed}: {cell}");
                    foreach (var other in layout.Rooms)
                    {
                        Assert.IsFalse(other.Contains(cell), $"seed {seed}: overlaps a room");
                    }
                }

                // The only way in is the door below the room.
                var door = layout.ChestDoor.Value;
                Assert.IsTrue(world.IsTerrainWalkable(door));
                var openSides = 0;
                for (var x = room.x - 1; x <= room.xMax; x++)
                {
                    for (var y = room.y - 1; y <= room.yMax; y++)
                    {
                        var cell = new Vector2Int(x, y);
                        if (!room.Contains(cell) && world.IsTerrainWalkable(cell))
                        {
                            openSides++;
                        }
                    }
                }

                Assert.AreEqual(1, openSides, $"seed {seed}: more than one way in");
                var goal = new[] { layout.Chest.Value };
                var path = GridPath.Find(world, layout.Entrance, goal, world.IsWall);
                Assert.IsNotNull(path, $"seed {seed}: the chest is unreachable");
            }
        }
    }
}
