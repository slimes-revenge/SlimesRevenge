using System;
using NUnit.Framework;
using Unity.Behavior;

namespace SlimesRevenge.Tests
{
    /// <summary>
    /// Graphs are built by reflection on Unity.Behavior internals. A member the package no
    /// longer has must fail loudly with its name, not leave the mobs without a graph.
    /// </summary>
    public class CreaturePolicyGraphsReflectionTests
    {
        [Test]
        public void MissingType_ThrowsWithItsName()
        {
            var error = Assert.Throws<InvalidOperationException>(() =>
                CreaturePolicyGraphs.RequireType("Unity.Behavior.NoSuchComposite")
            );
            StringAssert.Contains("Unity.Behavior.NoSuchComposite", error.Message);
        }

        [Test]
        public void MissingField_ThrowsWithItsName()
        {
            var error = Assert.Throws<InvalidOperationException>(() =>
                CreaturePolicyGraphs.RequireField(typeof(BehaviorGraph), "NoSuchField")
            );
            StringAssert.Contains("BehaviorGraph.NoSuchField", error.Message);
        }

        [Test]
        public void MissingProperty_ThrowsWithItsName()
        {
            var error = Assert.Throws<InvalidOperationException>(() =>
                CreaturePolicyGraphs.RequireProperty(typeof(Condition), "NoSuchProperty")
            );
            StringAssert.Contains("Condition.NoSuchProperty", error.Message);
        }

        [Test]
        public void MissingMethod_ThrowsWithItsName()
        {
            var error = Assert.Throws<InvalidOperationException>(() =>
                CreaturePolicyGraphs.RequireMethod(typeof(Condition), "NoSuchMethod")
            );
            StringAssert.Contains("Condition.NoSuchMethod", error.Message);
        }

        [TestCase(CreaturePersonality.Aggressive)]
        [TestCase(CreaturePersonality.Cowardly)]
        [TestCase(CreaturePersonality.Passive)]
        public void EveryPersonality_BuildsAGraph_WithTheInstalledPackage(
            CreaturePersonality personality
        )
        {
            Assert.IsNotNull(CreaturePolicyGraphs.For(personality));
        }
    }
}
