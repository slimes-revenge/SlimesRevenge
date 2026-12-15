using NUnit.Framework;
using UnityEngine;

namespace SlimesRevenge.Tests
{
    /// <summary>
    /// A chest room is a closed 3×3 dead end off the path, one per map from map 2 at 60 %;
    /// a chest is a mimic 25 / 50 / 75 % by difficulty
    /// (docs/design/level-generator.md#secret-rooms-and-chests).
    /// </summary>
    public class ChestRoomTests
    {
        private const int Seeds = 60;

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
