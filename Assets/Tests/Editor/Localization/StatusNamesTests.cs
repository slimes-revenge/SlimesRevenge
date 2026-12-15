using System.Linq;
using NUnit.Framework;

namespace SlimesRevenge.Tests
{
    /// <summary>
    /// Status names go into "{0} gains {1}" / "{0} получает {1}", so they must read as nouns,
    /// and a status must not share its name with the liquid that applies it.
    /// </summary>
    public class StatusNamesTests
    {
        private static readonly string[] AdjectiveEndings =
        {
            "ый",
            "ий",
            "ой",
            "ен",
            "ён",
            "ан",
            "ший",
        };

        private static string[] StatusNameKeys =>
            TextKey
                .All.Where(key =>
                    key.StartsWith("status.")
                    && !key.EndsWith(".desc")
                    && key != TextKey.StatusTimer
                    && key != TextKey.StatusForever
                )
                .ToArray();

        [TearDown]
        public void TearDown()
        {
            I18n.Use(I18n.English);
        }

        [Test]
        public void Russian_StatusNames_AreNouns()
        {
            I18n.Use(I18n.Russian);

            foreach (var key in StatusNameKeys)
            {
                var lastWord = I18n.Get(key).Split(' ').Last();
                Assert.IsFalse(
                    AdjectiveEndings.Any(ending => lastWord.EndsWith(ending)),
                    $"'{I18n.Get(key)}' ({key}) reads as an adjective in «получает …»."
                );
            }
        }

        [TestCase(I18n.English)]
        [TestCase(I18n.Russian)]
        public void StatusNames_DifferFromTheLiquidsThatApplyThem(string locale)
        {
            I18n.Use(locale);

            Assert.AreNotEqual(I18n.Get(TextKey.SubstancePoison), I18n.Get(TextKey.StatusPoisoned));
            Assert.AreNotEqual(I18n.Get(TextKey.SubstanceAcid), I18n.Get(TextKey.StatusCorroding));
        }
    }
}
