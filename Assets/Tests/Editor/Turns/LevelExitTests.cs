using NUnit.Framework;
using UnityEngine;

namespace SlimesRevenge.Tests
{
    /// <summary>
    /// A level ends when the slime reaches its exit; the last level ends the run.
    /// </summary>
    public class LevelExitTests : SpawnFixture
    {
        private TurnManager turns;
        private Slime slime;
        private int reached;

        [SetUp]
        public void SetUp()
        {
            reached = 0;
            var world = World.CreateGrass(5);
            slime = SpawnSlime(new Vector2Int(1, 2));
            turns = SpawnObject("Turns").AddComponent<TurnManager>();
            turns.Rng = new FixedRng();
            turns.Bind(world, slime);
            turns.ExitReached += () => reached++;
        }

        [Test]
        public void SteppingOntoTheExit_ReachesIt()
        {
            turns.ExitCell = new Vector2Int(2, 2);

            Assert.IsTrue(turns.TryStep(Vector2Int.right));

            Assert.AreEqual(1, reached);
        }

        [Test]
        public void SteppingElsewhere_DoesNotReachIt()
        {
            turns.ExitCell = new Vector2Int(3, 2);

            Assert.IsTrue(turns.TryStep(Vector2Int.right));

            Assert.AreEqual(0, reached);
        }

        [Test]
        public void ABoardWithoutAnExit_NeverReachesOne()
        {
            Assert.IsTrue(turns.TryStep(Vector2Int.right));

            Assert.AreEqual(0, reached);
        }

        [Test]
        public void MovingToTheNextLevel_PulsesTheSlimesStatusesOnce()
        {
            var wet = new Wet(5);
            Assert.IsTrue(slime.AddStatus(wet));
            turns.ExitCell = new Vector2Int(2, 2);
            turns.ExitReached += () => turns.Bind(World.CreateGrass(5), slime, openingTurn: false);
            var before = wet.Remaining;

            Assert.IsTrue(turns.TryStep(Vector2Int.right));

            Assert.AreEqual(1, reached);
            Assert.AreEqual(before - 1, wet.Remaining, "One round, one pulse.");
        }

        [TearDown]
        public void TearDownEventSystem()
        {
            // GameOverScreen creates a root EventSystem the fixture does not track.
            foreach (
                var system in Object.FindObjectsByType<UnityEngine.EventSystems.EventSystem>(
                    FindObjectsSortMode.None
                )
            )
            {
                Object.DestroyImmediate(system.gameObject);
            }
        }

        [Test]
        public void CompletingTheRun_StopsInput()
        {
            turns.CompleteRun();

            Assert.IsTrue(turns.IsGameOver);
            Assert.IsFalse(turns.IsWaitingForInput);
            Assert.IsFalse(turns.TryStep(Vector2Int.right), "No moves after the run is over.");
        }
    }
}
