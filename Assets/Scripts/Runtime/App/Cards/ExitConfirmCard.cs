using System;
using UnityEngine;
using UnityEngine.UI;

namespace SlimesRevenge
{
    /// <summary>
    /// Asks before leaving a run for the main menu: one stray tap on the HUD button must not end it.
    /// </summary>
    public sealed class ExitConfirmCard : IPopupContent
    {
        private const float ButtonWidth = 140f;
        private const float ButtonHeight = 44f;

        private readonly Action exit;

        public ExitConfirmCard(Action exit)
        {
            this.exit = exit;
        }

        /// <summary>Opens the question over a dim that blocks the world.</summary>
        public static void Open(Action exit)
        {
            var host = PopupHost.Ensure();
            host.Close();
            host.Dim = true;
            host.Push(new ExitConfirmCard(exit));
        }

        public void Build(RectTransform parent, PopupHost host)
        {
            CardUi.AddBodyText(
                parent,
                CardUi.Safe(TextKey.GameExitConfirm, "Exit to the menu? This run will end."),
                18
            );
            var row = CardUi.AddRow(parent);
            AddButton(
                row,
                CardUi.Safe(TextKey.GameExit, "Exit"),
                () =>
                {
                    host.Close();
                    exit();
                }
            );
            AddButton(row, CardUi.Safe(TextKey.GameKeepPlaying, "Keep playing"), host.Close);
        }

        private static void AddButton(RectTransform row, string label, Action action)
        {
            var button = MenuUi.AddFloatingButton(
                row,
                CardUi.Font,
                label,
                Vector2.zero,
                action,
                ButtonWidth,
                ButtonHeight
            );
            var layout = button.gameObject.AddComponent<LayoutElement>();
            layout.preferredWidth = ButtonWidth;
            layout.preferredHeight = ButtonHeight;
        }
    }
}
