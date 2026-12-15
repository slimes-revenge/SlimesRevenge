using NUnit.Framework;

namespace SlimesRevenge.Tests
{
    /// <summary>
    /// Text with a count must read right for 1 as well as for many ("1 turns" is wrong).
    /// Until plural forms exist, a count stands after a label: "Turns left: 1".
    /// </summary>
    public class CountTextTests
    {
        [TestCase(1)]
        [TestCase(2)]
        public void StatusTimer_ReadsRightForAnyCount(int remaining)
        {
            I18n.Use(I18n.English);

            var text = I18n.Format(TextKey.StatusTimer, remaining);

            StringAssert.DoesNotContain("1 turns", text);
            StringAssert.EndsWith($": {remaining}", text);
        }
    }
}
