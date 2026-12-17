#nullable enable
using System;
using System.Linq;
using SizzleStreet.Core;
using UnityEngine;
using UnityEngine.UI;

namespace SizzleStreet.Game
{
    /// <summary>What the restaurant sells: every dish is on sale, switched off or still locked. Opens over the start screen.</summary>
    internal sealed class MenuScreen
    {
        private readonly GameObject _root;
        private readonly Card[] _cards;

        public MenuScreen(Ui ui, Transform parent, Action<string> onDish, Action onClose)
        {
            var shade = ui.Block(parent, "Menu", 0, 0, 4000, 3000, new Color(0.15f, 0.07f, 0.05f, 0.65f));
            shade.raycastTarget = true; // nothing behind it can be tapped
            _root = shade.gameObject;
            var panel = ui.Picture(_root.transform, "panel", 0, 0, 1800, 860).transform;
            ui.Label(panel, "Your menu", 0, 335, 900, 110, 88, Ui.Ink);
            ui.Label(panel, "Customers only order what is on sale. Tap a dish to change it.", 0, 255, 1300, 60, 40, Ui.Ink);
            var close = ui.TextButton(panel, "btn_orange", "", 795, 335, 120, 120, 10, onClose, out _);
            close.name = "Close";
            ui.Picture(close.transform, "close", 0, 5, 76, 76);

            var dishes = KitchenRules.Dishes;
            const float step = 340;
            _cards = dishes.Select((dish, i) => new Card(ui, panel, (i - (dishes.Count - 1) / 2f) * step, dish, () => onDish(dish.Id))).ToArray();
            SetVisible(false);
        }

        public void SetVisible(bool visible) => _root.SetActive(visible);

        public void Show(PlayerProgress progress)
        {
            var menu = progress.Menu;
            foreach (var card in _cards) card.Show(progress.IsUnlocked(card.Dish), menu.Contains(card.Dish));
        }

        private sealed class Card
        {
            private readonly Ui _ui;
            private readonly Image _picture, _state;
            private readonly GameObject _lock, _price;
            private readonly Text _stateText;

            public Card(Ui ui, Transform parent, float x, Recipe dish, Action onTap)
            {
                _ui = ui;
                Dish = dish;
                var panel = ui.Picture(parent, "panel_wood", x, -85, 320, 560);
                panel.name = "dish_card_" + dish.Id;
                ui.MakeButton(panel, onTap);
                ui.Label(panel.transform, dish.Name, 0, 215, 270, 70, 48, Color.white, outlined: true);
                _picture = ui.Picture(panel.transform, "dish_" + dish.Id, 0, 80, 210, 210);
                _lock = ui.Picture(panel.transform, "lock", 0, 70, 120, 120).gameObject;
                var price = ui.Group(panel.transform, "Price", 0, -75, 200, 70);
                _price = price.gameObject;
                ui.Picture(price, "coin", -45, 0, 64, 64);
                ui.Label(price, dish.Price.ToString(), 35, 0, 90, 70, 54, Color.white, outlined: true);
                _state = ui.Picture(panel.transform, "btn_green", 0, -190, 270, 120);
                _stateText = ui.Label(_state.transform, "", 0, 6, 220, 90, 42, Color.white, outlined: true);
            }

            public Recipe Dish { get; }

            public void Show(bool unlocked, bool onSale)
            {
                _lock.SetActive(!unlocked);
                _price.SetActive(unlocked);
                _picture.color = onSale ? Color.white : unlocked ? new Color(1, 1, 1, 0.45f) : new Color(0.2f, 0.1f, 0.1f, 0.35f);
                _state.sprite = _ui.Art.Get(onSale ? "btn_green" : "btn_grey");
                _stateText.text = onSale ? "On sale" : unlocked ? "Not on sale" : "Chef level " + Dish.UnlockLevel;
            }
        }
    }
}
