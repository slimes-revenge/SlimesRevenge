using NUnit.Framework;

namespace SlimesRevenge.Tests
{
    /// <summary>
    /// Softcore is the main mode; Iron Man is chosen at a new game and kept for the run
    /// (docs/design/vision.md). A duel is a sandbox that ends on a defeat.
    /// </summary>
    public class RunModeTests
    {
        [TearDown]
        public void TearDown()
        {
            RunConfig.DropStaticForTests();
        }

        [Test]
        public void ANewCampaign_IsSoftcoreUnlessIronManIsPicked()
        {
            RunConfig.SetCampaign(Difficulty.Normal);
            Assert.IsTrue(RunConfig.TryPeek(out var run));
            Assert.AreEqual(GameMode.Softcore, run.Mode);
        }

        [TestCase(GameMode.Softcore)]
        [TestCase(GameMode.IronMan)]
        public void ThePickedMode_SurvivesTheEditorReload(GameMode mode)
        {
            RunConfig.SetCampaign(Difficulty.Hard, mode);
            Assert.IsTrue(RunConfig.TryExportPending(out var payload));

            RunConfig.DropStaticForTests();
            RunConfig.ImportPending(payload);

            Assert.IsTrue(RunConfig.TryPeek(out var run));
            Assert.AreEqual(mode, run.Mode);
            Assert.AreEqual(Difficulty.Hard, run.Difficulty);
        }

        [Test]
        public void ADuel_EndsOnADefeat()
        {
            RunConfig.SetDuel(CreatureKind.Bat, RunConfig.DefaultWaterLoadout());
            Assert.IsTrue(RunConfig.TryExportPending(out var payload));
            RunConfig.ImportPending(payload);

            Assert.IsTrue(RunConfig.TryPeek(out var run));
            Assert.AreEqual(GameMode.IronMan, run.Mode);
        }
    }
}
