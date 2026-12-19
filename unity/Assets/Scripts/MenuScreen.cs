#nullable enable
using System;
using System.Linq;
using SizzleStreet.Core;
using UnityEngine;
using UnityEngine.UI;

namespace SizzleStreet.Game
{
    /// <summary>What the restaurant sells, and how good each recipe is. Opens over the start screen.</summary>
    internal sealed class MenuScreen
    {
        private const int Columns = 4;

        private readonly GameObject _root;
        private readonly Text _count, _coins;
        private readonly Card[] _cards;

        public MenuScreen(Ui ui, Transform parent, Action<string> onDish, Action<string> onUpgrade, Action onClose)
        {
            var shade = ui.Block(parent, "Menu", 0, 0, 4000, 3000, new Color(0.15f, 0.07f, 0.05f, 0.65f));
            shade.raycastTarget = true; // nothing behind it can be tapped
            _root = shade.gameObject;
            var panel = ui.Picture(_root.transform, "panel", 0, 0, 1860, 1050).transform;
            ui.Label(panel, "Your menu", 0, 442, 600, 90, 74, Ui.Ink);
            _count = ui.Label(panel, "", 0, 378, 1200, 50, 36, Ui.Ink);
            ui.Picture(panel, "coin", -800, 430, 70, 70);
            _coins = ui.Label(panel, "", -660, 430, 190, 76, 52, Ui.Ink);
            var close = ui.TextButton(panel, "btn_orange", "", 835, 430, 112, 112, 10, onClose, out _);
            close.name = "Close";
            ui.Picture(close.transform, "close", 0, 5, 70, 70);

            _cards = KitchenRules.Dishes.Select((dish, i) =>
                new Card(ui, panel, (i % Columns - (Columns - 1) / 2f) * 444, i < Columns ? 138 : -282, dish, () => onDish(dish.Id), () => onUpgrade(UpgradeIds.Recipe(dish.Id)))).ToArray();
            SetVisible(false);
        }

        public void SetVisible(bool visible) => _root.SetActive(visible);

        public void Show(PlayerProgress progress)
        {
            var menu = progress.Menu;
            _count.text = "On sale: " + menu.Count + " of " + KitchenRules.MenuSize + ". Customers only order what is on sale.";
            _coins.text = progress.Wallet.Coins.ToString();
            foreach (var card in _cards) card.Show(progress, menu.Contains(card.Dish));
        }

        private sealed class Card
        {
            private readonly Ui _ui;
            private readonly Image _picture, _state, _upgrade;
            private readonly GameObject _lock, _price, _coin;
            private readonly Text _stateText, _priceText, _level, _cost;

            public Card(Ui ui, Transform parent, float x, float y, Recipe dish, Action onTap, Action onUpgrade)
            {
                _ui = ui;
                Dish = dish;
                var panel = ui.Picture(parent, "panel_wood", x, y, 430, 408);
                panel.name = "dish_card_" + dish.Id;
                ui.MakeButton(panel, onTap);
                ui.Label(panel.transform, dish.Name, 0, 152, 360, 56, 42, Color.white, outlined: true);
                _picture = ui.Picture(panel.transform, "dish_" + dish.Id, -95, 46, 170, 170);
                _lock = ui.Picture(panel.transform, "lock", -95, 40, 100, 100).gameObject;
                var price = ui.Group(panel.transform, "Price", 95, 74, 190, 60);
                _price = price.gameObject;
                ui.Picture(price, "coin", -50, 0, 54, 54);
                _priceText = ui.Label(price, "", 30, 0, 100, 60, 46, Color.white, outlined: true);
                _level = ui.Label(panel.transform, "", 92, 12, 166, 46, 34, Color.white, outlined: true);

                _state = ui.Picture(panel.transform, "btn_green", -98, -118, 190, 116);
                _stateText = ui.Label(_state.transform, "", 0, 6, 150, 80, 34, Color.white, outlined: true);
                _upgrade = ui.TextButton(panel.transform, "btn_orange", "", 98, -118, 190, 116, 36, onUpgrade, out _cost);
                _upgrade.name = "buy_" + UpgradeIds.Recipe(dish.Id);
                _coin = ui.Picture(_upgrade.transform, "coin", -56, 6, 46, 46).gameObject;
            }

            public Recipe Dish { get; }

            public void Show(PlayerProgress progress, bool onSale)
            {
                var unlocked = progress.IsUnlocked(Dish);
                var id = UpgradeIds.Recipe(Dish.Id);
                var cost = progress.Shop.GetNextCost(id);
                _lock.SetActive(!unlocked);
                _price.SetActive(unlocked);
                _priceText.text = (Dish.Price + progress.Shop.ExtraFor(Dish) + progress.Shop.ExtraPerDish).ToString();
                _level.text = unlocked ? "Level " + progress.Shop.GetLevel(id) : "Chef level " + Dish.UnlockLevel;
                _picture.color = onSale ? Color.white : unlocked ? new Color(1, 1, 1, 0.45f) : new Color(0.2f, 0.1f, 0.1f, 0.35f);
                _state.gameObject.SetActive(unlocked);
                _state.sprite = _ui.Art.Get(onSale ? "btn_green" : "btn_grey");
                _stateText.text = onSale ? "On sale" : "Not on sale";
                _upgrade.gameObject.SetActive(unlocked);
                _coin.SetActive(cost.HasValue);
                _cost.text = cost.HasValue ? "+" + UpgradeShop.RecipeStep(Dish) + "\n" + cost.Value : "MAX";
                _cost.rectTransform.anchoredPosition = new Vector2(cost.HasValue ? 22 : 0, 6);
                _cost.rectTransform.sizeDelta = new Vector2(cost.HasValue ? 106 : 150, 92);
                _upgrade.sprite = _ui.Art.Get(cost.HasValue && progress.Wallet.Coins >= cost.Value ? "btn_orange" : "btn_grey");
            }
        }
    }
}
