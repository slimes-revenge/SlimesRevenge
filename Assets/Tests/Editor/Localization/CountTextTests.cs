using NUnit.Framework;

namespace SlimesRevenge.Tests
{
    /// <summary>
    /// Text with a count must read right for 1 as well as for many ("1 turns" is wrong).
    /// Until plural forms exist (#68), a count stands after a label: "Turns left: 1".
    /// </summary>
    public class CountTextTests
    {
        [SetUp]
        public void SetUp()
        {
            I18n.Use(I18n.English);
        }

        [TearDown]
        public void TearDown()
        {
            I18n.Use(I18n.English);
        }

        [TestCase(1)]
        [TestCase(2)]
        public void StatusTimer_ReadsRightForAnyCount(int remaining)
        {
            var text = I18n.Format(TextKey.StatusTimer, remaining);

            StringAssert.DoesNotContain("turns", text.Substring(text.IndexOf(':') + 1));
            StringAssert.EndsWith($": {remaining}", text);
        }

        [Test]
        public void CorpseChoice_ReadsRightForOneTurnAndOneUnit()
        {
            var text = I18n.Format(TextKey.MenuCorpseChoice, "Bat", 1, 1, 1);

            StringAssert.DoesNotContain("1 vol", text);
            StringAssert.DoesNotContain("1 turns", text);
            StringAssert.Contains("Volume 1", text);
            StringAssert.Contains("Decay 1/1", text);
        }
    }
}
