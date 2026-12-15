using NUnit.Framework;

namespace SlimesRevenge.Tests
{
    /// <summary>
    /// A status must not share its name with the liquid that applies it: the log reads
    /// "Rat gains Poisoning" after a Poison strike, not "Rat gains Poison".
    /// </summary>
    public class StatusNamesTests
    {
        [Test]
        public void StatusNames_DifferFromTheLiquidsThatApplyThem()
        {
            I18n.Use(I18n.English);

            Assert.AreNotEqual(I18n.Get(TextKey.SubstancePoison), I18n.Get(TextKey.StatusPoisoned));
            Assert.AreNotEqual(I18n.Get(TextKey.SubstanceAcid), I18n.Get(TextKey.StatusCorroding));
        }
    }
}
