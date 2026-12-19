#nullable enable
using System;
using SizzleStreet.Core;
using UnityEngine;
using UnityEngine.UI;

namespace SizzleStreet.Game
{
    /// <summary>Drawn over the kitchen during the practice round: what to do, a hand that points at it, and the last tips.</summary>
    internal sealed class TutorialView
    {
        private const float Tilt = 35;

        private readonly GameObject _root, _tips;
        private readonly Transform _panel;
        private readonly Text _hint, _done;
        private readonly RectTransform _hand;
        private readonly KitchenScreen _kitchen;
        private Vector2 _crate, _grill, _bun, _tray;
        private float _time, _attention;

        public TutorialView(Ui ui, Transform parent, KitchenScreen kitchen, Action onSkip, Action onDone)
        {
            _root = ui.Fill(parent, "Tutorial").gameObject;
            var root = _root.transform;
            _kitchen = kitchen;

            _panel = ui.Picture(root, "panel", 330, 235, 960, 230).transform;
            _hint = ui.Label(_panel, "", 0, 0, 840, 170, 54, Ui.Ink);
            ui.TextButton(root, "btn_grey", "Skip", 780, 30, 240, 110, 50, onSkip, out _);

            _hand = ui.Picture(root, "hand", 0, 0, 150, 200).rectTransform;
            _hand.pivot = new Vector2(0.5f, 0.97f); // the fingertip

            var shade = ui.Block(root, "Tips", 0, 0, 4000, 3000, new Color(0.15f, 0.07f, 0.05f, 0.6f));
            shade.raycastTarget = true; // nothing behind the card can be tapped
            _tips = shade.gameObject;
            var card = ui.Picture(_tips.transform, "panel", 0, 0, 1240, 900).transform;
            ui.Label(card, "You can cook!", 0, 350, 1000, 120, 88, Ui.Ink);
            Tip(ui, card, 205, "patty_burnt", "Take food off when it says READY!\nLeave it too long and it burns.");
            Tip(ui, card, 35, "dish_fries", "Big order? Serve each dish as soon as it is ready.\nThey pay for every dish.");
            Tip(ui, card, -135, "star_on", "Coins buy a better kitchen. Cooking raises your\nchef level, which unlocks new food.");
            ui.TextButton(card, "btn_green", "", 0, -325, 560, 150, 66, onDone, out _done);
            SetVisible(false);
        }

        public void SetVisible(bool visible) => _root.SetActive(visible);

        /// <summary>Call after the kitchen was built, because the hand points at its parts.</summary>
        public void Begin(string doneText)
        {
            _crate = _kitchen.PositionOf("crate_patty") + new Vector2(30, 45);
            _bun = _kitchen.PositionOf("crate_bun") + new Vector2(30, 45);
            _grill = _kitchen.PositionOf("grill") + new Vector2(20, 30);
            _tray = _kitchen.PositionOf("tray_burger") + new Vector2(25, 10);
            _done.text = doneText;
            _tips.SetActive(false);
            _panel.gameObject.SetActive(true);
            _attention = 0;
            SetVisible(true);
        }

        /// <summary>The player tapped something else: shake the hint.</summary>
        public void DrawAttention() => _attention = 0.5f;

        public void ShowTips() => _tips.SetActive(true);

        public void Show(TutorialStep step, float deltaSeconds)
        {
            _time += deltaSeconds;
            _attention = Mathf.Max(0, _attention - deltaSeconds);
            var scale = 1 + 0.12f * _attention * Mathf.Abs(Mathf.Sin(_time * 18)) * 2;
            _panel.localScale = new Vector3(scale, scale, 1);

            _hint.text = step switch
            {
                TutorialStep.CookPatty => "This customer wants a burger.\nTap the patties to cook one.",
                TutorialStep.WaitUntilReady => "It is cooking.\nWait until it says READY!",
                TutorialStep.TakePatty => "Ready! Tap the patty.\nIt goes to a burger plate.",
                TutorialStep.AddBun => "Now tap the buns to add one.",
                TutorialStep.Serve => "The burger is done!\nTap it to serve the customer.",
                _ => "Well done!",
            };

            _hand.gameObject.SetActive(step != TutorialStep.WaitUntilReady && step != TutorialStep.Finished);
            var crate = step == TutorialStep.CookPatty || step == TutorialStep.AddBun;
            var target = step == TutorialStep.CookPatty ? _crate : step == TutorialStep.AddBun ? _bun : step == TutorialStep.TakePatty ? _grill : _tray;
            // Crates are at the bottom of the screen, so there the hand comes from above.
            _hand.localRotation = Quaternion.Euler(0, 0, crate ? 180 - Tilt : Tilt);
            _hand.anchoredPosition = target - (Vector2)_hand.up * (14 + 14 * Mathf.Sin(_time * 6));
        }

        private static void Tip(Ui ui, Transform card, float y, string picture, string text)
        {
            ui.Picture(card, picture, -450, y, 140, 140);
            ui.Label(card, text, 90, y, 900, 130, 44, Ui.Ink);
        }
    }
}
