using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace SlimesRevenge.Tests
{
    /// <summary>
    /// The river gives 6 Water at the exit of every level; levels 1–2 also hold one flask of
    /// Water (docs/design/level-generator.md#things-placed-on-the-floor).
    /// </summary>
    public class RiverAndFlaskTests
    {
        [TestCase(1)]
        [TestCase(2)]
        [TestCase(3)]
        [TestCase(12)]
        public void EveryLevel_HasTheRiverByTheExit(int level)
        {
            for (var seed = 0; seed < 8; seed++)
            {
                var layout = LevelGenerator.Generate(level, Difficulty.Normal, new SystemRng(seed));
                var river = layout.World.Floor.GetFountain(layout.Exit + Vector2Int.left);

                Assert.IsNotNull(river, $"seed {seed}");
                Assert.AreEqual(LevelGenerator.RiverWater, river.Drinks);
                Assert.IsInstanceOf<Water>(river.Next);
                var exitRoom = layout.Rooms[layout.Rooms.Count - 1];
                Assert.IsTrue(exitRoom.Contains(layout.Exit + Vector2Int.left));
            }
        }

        [TestCase(1, 1)]
        [TestCase(2, 1)]
        [TestCase(3, 0)]
        [TestCase(20, 0)]
        public void Flasks_OnlyOnTheFirstTwoLevels(int level, int flasks)
        {
            for (var seed = 0; seed < 8; seed++)
            {
                var layout = LevelGenerator.Generate(level, Difficulty.Hard, new SystemRng(seed));
                var found = Flasks(layout);

                Assert.AreEqual(flasks, found.Count, $"seed {seed}");
                foreach (var cell in found)
                {
                    Assert.IsFalse(layout.Rooms[0].Contains(cell), "Not in the entrance room.");
                    Assert.IsFalse(
                        layout.Rooms[layout.Rooms.Count - 1].Contains(cell),
                        "Not in the exit room."
                    );
                    CollectionAssert.DoesNotContain(layout.EnemyCells, cell);
                    Assert.IsInstanceOf<Water>(layout.World.Floor.GetFountain(cell).Next);
                }
            }
        }

        private static List<Vector2Int> Flasks(LevelLayout layout)
        {
            var cells = new List<Vector2Int>();
            for (var y = 0; y < layout.World.Height; y++)
            {
                for (var x = 0; x < layout.World.Width; x++)
                {
                    var cell = new Vector2Int(x, y);
                    var fountain = layout.World.Floor.GetFountain(cell);
                    if (fountain != null && fountain.Drinks == 1)
                    {
                        cells.Add(cell);
                    }
                }
            }

            return cells;
        }
    }
}
