using NUnit.Framework;
using UnityEngine;

namespace SlimesRevenge.Tests
{
    /// <summary>
    /// Gather takes one unit per action from a puddle, a flask (one drink) or a tank (several
    /// drinks, one or more liquids) (docs/design/actions.md#gather, growth.md#fountains).
    /// </summary>
    public class FountainTests : SpawnFixture
    {
        private static readonly Vector2Int Here = new Vector2Int(2, 2);

        private World world;
        private Slime slime;
        private TurnManager turns;

        [SetUp]
        public void SetUp()
        {
            world = World.CreateGrass(5);
            slime = SpawnSlime(Here);
            slime.Volume.Clear();
            slime.Volume.Add(new Water());
            turns = SpawnObject("Turns").AddComponent<TurnManager>();
            turns.Rng = new FixedRng();
            turns.Bind(world, slime);
        }

        [Test]
        public void AFlask_GivesOneDrink_ThenIsGone()
        {
            Assert.IsTrue(world.Floor.TryPlaceFountain(Here, Fountain.Flask(new Lava())));

            Assert.IsTrue(turns.TryCollectPuddle());

            Assert.AreEqual(2, slime.Volume.UnitCount);
            Assert.IsInstanceOf<Lava>(slime.Volume.Units[1].Substance);
            Assert.IsNull(world.Floor.GetFountain(Here));
            Assert.IsFalse(turns.TryCollectPuddle(), "Nothing left to gather.");
        }

        [Test]
        public void ATank_GivesOneDrinkPerAction_InOrder()
        {
            var tank = Fountain.Tank(new Water(), new Acid(), new Water());
            Assert.IsTrue(world.Floor.TryPlaceFountain(Here, tank));

            Assert.IsTrue(turns.TryCollectPuddle());
            Assert.AreEqual(2, tank.Drinks);
            Assert.IsInstanceOf<Acid>(tank.Next);

            Assert.IsTrue(turns.TryCollectPuddle());
            Assert.IsTrue(turns.TryCollectPuddle());

            Assert.AreEqual(4, slime.Volume.UnitCount);
            Assert.IsInstanceOf<Acid>(slime.Volume.Units[2].Substance);
            Assert.IsNull(world.Floor.GetFountain(Here), "An empty tank is removed.");
        }

        [Test]
        public void APuddleOnTheSameCell_IsGatheredFirst()
        {
            Assert.IsTrue(world.Floor.TryPlaceFountain(Here, Fountain.Flask(new Lava())));
            Assert.IsTrue(world.Floor.TryPlacePuddle(Here, new Poison()));

            Assert.IsTrue(turns.TryCollectPuddle());

            Assert.IsInstanceOf<Poison>(slime.Volume.Units[1].Substance);
            Assert.IsNotNull(world.Floor.GetFountain(Here));
        }

        [Test]
        public void AFullBody_CannotGather()
        {
            Assert.IsTrue(world.Floor.TryPlaceFountain(Here, Fountain.Flask(new Lava())));
            while (slime.Volume.UnitCount < Volume.Capacity)
            {
                slime.Volume.Add(new Water());
            }

            Assert.IsFalse(turns.TryCollectPuddle());
            Assert.AreEqual(1, world.Floor.GetFountain(Here).Drinks);
        }

        [Test]
        public void OneFountainPerCell_AndNoEmptyOnes()
        {
            Assert.IsTrue(world.Floor.TryPlaceFountain(Here, Fountain.Flask(new Water())));
            Assert.IsFalse(world.Floor.TryPlaceFountain(Here, Fountain.Flask(new Water())));
            Assert.IsFalse(world.Floor.TryPlaceFountain(Vector2Int.zero, Fountain.Tank()));
        }
    }
}
