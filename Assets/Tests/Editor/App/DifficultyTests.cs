using NUnit.Framework;
using UnityEngine;

namespace SlimesRevenge.Tests
{
    /// <summary>
    /// The chosen difficulty reaches the run and changes how far enemies see (2 / 3 / 4).
    /// </summary>
    public class DifficultyTests : SpawnFixture
    {
        [TearDown]
        public void TearDownRun()
        {
            RunConfig.DropStaticForTests();
        }

        [TestCase(Difficulty.Easy, 2)]
        [TestCase(Difficulty.Normal, 3)]
        [TestCase(Difficulty.Hard, 4)]
        public void Enemy_SeesTheSlimeOnlyWithinTheDifficultysVision(
            Difficulty difficulty,
            int vision
        )
        {
            var enemy = Aggressive(Vector2Int.zero);
            DifficultyRules.ApplyTo(enemy, difficulty);
            var near = SpawnSlime(new Vector2Int(vision, 0));

            Assert.IsTrue(CreatureMoves.CanSee(enemy, near), "At the vision edge.");

            near.PlaceOn(new Vector2Int(vision + 1, 0));
            Assert.IsFalse(CreatureMoves.CanSee(enemy, near), "One cell past the edge.");
        }

        [TestCase(Difficulty.Easy)]
        [TestCase(Difficulty.Hard)]
        public void CampaignDifficulty_SurvivesTheEditorReload(Difficulty difficulty)
        {
            RunConfig.SetCampaign(difficulty);
            Assert.IsTrue(RunConfig.TryExportPending(out var payload));

            RunConfig.DropStaticForTests();
            RunConfig.ImportPending(payload);

            Assert.IsTrue(RunConfig.TryPeek(out var run));
            Assert.AreEqual(RunKind.Campaign, run.Kind);
            Assert.AreEqual(difficulty, run.Difficulty);
        }

        [Test]
        public void Duel_KeepsNormalAndItsLoadout()
        {
            RunConfig.SetDuel(CreatureKind.Bat, RunConfig.DefaultWaterLoadout());
            Assert.IsTrue(RunConfig.TryExportPending(out var payload));

            RunConfig.ImportPending(payload);

            Assert.IsTrue(RunConfig.TryPeek(out var run));
            Assert.AreEqual(Difficulty.Normal, run.Difficulty);
            Assert.AreEqual(RunConfig.LoadoutSlots, run.Loadout.Length);
        }
    }
}
