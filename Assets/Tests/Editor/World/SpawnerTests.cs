using NUnit.Framework;
using UnityEngine;

namespace SlimesRevenge.Tests
{
    /// <summary>
    /// A spawner releases one roaming enemy every 15 slime rounds, at most 2 of its own alive
    /// (docs/design/level-generator.md#enemies).
    /// </summary>
    public class SpawnerTests : SpawnFixture
    {
        private static readonly Vector2Int Cell = new Vector2Int(3, 3);

        [Test]
        public void ReleasesOnEveryFifteenthRound()
        {
            var spawner = new Spawner(Cell);
            var releasedOn = new System.Collections.Generic.List<int>();
            for (var round = 1; round <= 30; round++)
            {
                if (spawner.OnSlimeRound(true, Body) != null)
                {
                    releasedOn.Add(round);
                }
            }

            CollectionAssert.AreEqual(new[] { 15, 30 }, releasedOn);
        }

        [Test]
        public void StopsAtTwoAlive_AndResumesWhenOneDies()
        {
            var spawner = new Spawner(Cell);
            var first = Rounds(spawner, Spawner.RoundsPerRelease);
            var second = Rounds(spawner, Spawner.RoundsPerRelease);
            Assert.IsNotNull(first);
            Assert.IsNotNull(second);

            Assert.IsNull(Rounds(spawner, Spawner.RoundsPerRelease), "Two alive: no third.");
            Assert.AreEqual(Spawner.MaxAlive, spawner.AliveCount);

            first.Die();
            Assert.IsNotNull(Rounds(spawner, Spawner.RoundsPerRelease), "One died: a new one.");
        }

        [Test]
        public void ABlockedCell_SkipsThatRelease()
        {
            var spawner = new Spawner(Cell);
            for (var round = 1; round < Spawner.RoundsPerRelease; round++)
            {
                spawner.OnSlimeRound(true, Body);
            }

            Assert.IsNull(spawner.OnSlimeRound(false, Body));
            Assert.AreEqual(0, spawner.AliveCount);
        }

        [TestCase(1, false)]
        [TestCase(2, false)]
        [TestCase(3, true)]
        [TestCase(20, true)]
        public void ALevelHasASpawnerFromLevelThree(int level, bool expected)
        {
            for (var seed = 0; seed < 5; seed++)
            {
                var layout = LevelGenerator.Generate(level, Difficulty.Normal, new SystemRng(seed));
                Assert.AreEqual(expected, layout.SpawnerCell != null, $"seed {seed}");
                if (layout.SpawnerCell == null)
                {
                    continue;
                }

                var cell = layout.SpawnerCell.Value;
                Assert.IsTrue(layout.World.IsTerrainWalkable(cell));
                Assert.IsFalse(layout.Rooms[0].Contains(cell), "Not in the entrance room.");
                var exitRoom = layout.Rooms[layout.Rooms.Count - 1];
                Assert.IsFalse(exitRoom.Contains(cell), "Not in the exit room.");
                CollectionAssert.DoesNotContain(layout.EnemyCells, cell);
            }
        }

        private Creature Rounds(Spawner spawner, int count)
        {
            Creature released = null;
            for (var round = 0; round < count; round++)
            {
                released = spawner.OnSlimeRound(true, Body) ?? released;
            }

            return released;
        }
    }
}
