using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace SlimesRevenge.Tests
{
    /// <summary>
    /// The HUD "Menu" button must not end a run on one tap: it asks first.
    /// </summary>
    public class ExitConfirmTests
    {
        private int exits;

        [SetUp]
        public void SetUp()
        {
            exits = 0;
        }

        [TearDown]
        public void TearDown()
        {
            if (PopupHost.Instance != null)
            {
                PopupHost.Instance.Close();
                Object.DestroyImmediate(PopupHost.Instance.gameObject);
            }
        }

        [Test]
        public void Open_AsksWithoutLeaving_AndBlocksTheWorld()
        {
            ExitConfirmCard.Open(() => exits++);

            Assert.AreEqual(0, exits, "Opening the question must not leave the run.");
            Assert.IsTrue(PopupHost.Instance.IsOpen);
            Assert.AreEqual(typeof(ExitConfirmCard), PopupHost.Instance.PeekType);
            Assert.IsTrue(PopupHost.Instance.BlocksInput, "The world must not take taps under it.");
        }

        [Test]
        public void KeepPlaying_ClosesAndStays()
        {
            ExitConfirmCard.Open(() => exits++);

            Click(I18n.Get(TextKey.GameKeepPlaying));

            Assert.AreEqual(0, exits);
            Assert.IsFalse(PopupHost.Instance.IsOpen);
            Assert.IsFalse(PopupHost.Instance.BlocksInput, "Closing must give input back.");
        }

        [Test]
        public void Exit_Leaves()
        {
            ExitConfirmCard.Open(() => exits++);

            Click(I18n.Get(TextKey.GameExit));

            Assert.AreEqual(1, exits);
            Assert.IsFalse(PopupHost.Instance.IsOpen);
            Assert.IsFalse(PopupHost.Instance.BlocksInput);
        }

        [Test]
        public void Back_ClosesWithoutLeaving_AndDoesNotKeepTheDim()
        {
            ExitConfirmCard.Open(() => exits++);

            PopupHost.Instance.Back();

            Assert.AreEqual(0, exits);
            Assert.IsFalse(PopupHost.Instance.IsOpen);
            Assert.IsFalse(PopupHost.Instance.Dim, "A later info card must not open dimmed.");
        }

        private static void Click(string label)
        {
            var button = PopupHost
                .Instance.GetComponentsInChildren<Button>(true)
                .FirstOrDefault(b => b.GetComponentInChildren<Text>(true)?.text == label);
            Assert.IsNotNull(button, $"No button '{label}' in the confirm card.");
            button.onClick.Invoke();
        }
    }
}
