#nullable enable
using System;
using SizzleStreet.Core;
using UnityEngine;
using UnityEngine.UI;

namespace SizzleStreet.Game
{
    /// <summary>Between shifts: the title, your coins and chef level, the upgrades, the menu and Open buttons, and the help and sound buttons.</summary>
    internal sealed class ShopScreen
    {
        private readonly Ui _ui;
        private readonly GameObject _root;
        private readonly Text _coins, _next;
        private readonly ChefBar _chef;
        private readonly Image _soundButton, _soundIcon, _musicButton, _musicIcon;
        private readonly Card[] _cards;

        public ShopScreen(Ui ui, Transform parent, Action<string> onBuy, Action onPlay, Action onMenu, Action onHelp, Action onSound, Action onMusic, Action? onCoins)
        {
            _ui = ui;
            _root = ui.Fill(parent, "Shop").gameObject;
            var root = _root.transform;

            var sign = ui.Picture(root, "sign", -40, 350, 860, 248).transform;
            ui.Label(sign, "Sizzle Street", 0, -10, 720, 130, 110, new Color(1f, 0.94f, 0.75f), outlined: true);

            var purse = ui.Picture(root, "panel", onCoins == null ? 760 : 670, 440, 300, 100).transform;
            if (onCoins != null)
            {
                ui.MakeButton(purse.GetComponent<Image>(), onCoins);
                var more = ui.TextButton(root, "btn_green", "", 870, 440, 110, 110, 10, onCoins, out _);
                more.name = "MoreCoins";
                ui.Picture(more.transform, "plus", 0, 5, 66, 66);
            }
            ui.Picture(purse, "coin", -92, 2, 70, 70);
            _coins = ui.Label(purse, "0", 34, 0, 180, 76, 52, Ui.Ink);

            ui.TextButton(root, "btn_orange", "?", -850, 420, 120, 120, 76, onHelp, out _).name = "Help";
            _soundButton = ui.TextButton(root, "btn_orange", "", -715, 420, 120, 120, 10, onSound, out _);
            _soundIcon = ui.Picture(_soundButton.transform, "sound_on", 0, 5, 72, 72);
            _musicButton = ui.TextButton(root, "btn_orange", "", -580, 420, 120, 120, 10, onMusic, out _);
            _musicIcon = ui.Picture(_musicButton.transform, "music_on", 0, 5, 72, 72);

            _chef = new ChefBar(ui, root, 685, 325, 440);
            _next = ui.Label(root, "", 685, 262, 500, 56, 34, Color.white, outlined: true);

            _cards = new[]
            {
                new Card(ui, root, -690, "up_stove", UpgradeIds.FasterStove, "Faster Stove", "Cooks faster", onBuy),
                new Card(ui, root, -230, "up_chair", UpgradeIds.ComfyChairs, "Comfy Chairs", "Guests wait longer", onBuy),
                new Card(ui, root, 230, "up_pan", UpgradeIds.SturdyPans, "Sturdy Pans", "Food burns later", onBuy),
                new Card(ui, root, 690, "up_fresh", UpgradeIds.FreshIngredients, "Fresh Food", "+1 coin per dish", onBuy),
            };

            var menu = ui.TextButton(root, "btn_orange", "Menu", -345, -415, 380, 160, 66, onMenu, out var menuText);
            menuText.rectTransform.anchoredPosition = new Vector2(48, 6);
            menuText.rectTransform.sizeDelta = new Vector2(230, 120);
            ui.Picture(menu.transform, "menu", -110, 6, 100, 100);
            ui.TextButton(root, "btn_green", "Open kitchen", 215, -415, 640, 170, 78, onPlay, out _);
        }

        public void SetVisible(bool visible) => _root.SetActive(visible);

        public void Show(PlayerProgress progress)
        {
            _coins.text = progress.Wallet.Coins.ToString();
            _chef.Show(progress.Xp);
            var next = progress.NextUnlock;
            _next.text = next == null ? "All food unlocked!" : "Level " + next.UnlockLevel + " unlocks " + next.Name;
            foreach (var card in _cards) card.Show(_ui, progress.Shop, progress.Wallet);
        }

        public void ShowSound(bool soundOn, bool musicOn)
        {
            _soundButton.sprite = _ui.Art.Get(soundOn ? "btn_orange" : "btn_grey");
            _soundIcon.sprite = _ui.Art.Get(soundOn ? "sound_on" : "sound_off");
            _musicButton.sprite = _ui.Art.Get(musicOn ? "btn_orange" : "btn_grey");
            _musicIcon.sprite = _ui.Art.Get(musicOn ? "music_on" : "music_off");
        }

        private sealed class Card
        {
            private readonly string _id;
            private readonly Text _level, _price;
            private readonly Image _buy, _coin;

            public Card(Ui ui, Transform parent, float x, string icon, string id, string name, string effect, Action<string> onBuy)
            {
                _id = id;
                var panel = ui.Picture(parent, "panel", x, -50, 445, 440).transform;
                ui.Picture(panel, icon, -125, 85, 150, 150);
                ui.Label(panel, name, 66, 140, 226, 64, 44, Ui.Ink);
                ui.Label(panel, effect, 66, 82, 226, 56, 32, Ui.Ink);
                _level = ui.Label(panel, "", 66, 28, 226, 46, 34, new Color(0.79f, 0.26f, 0.23f));
                _buy = ui.TextButton(panel, "btn_orange", "", 0, -115, 350, 135, 60, () => onBuy(id), out _price);
                _buy.name = "buy_" + id;
                _coin = ui.Picture(_buy.transform, "coin", -95, 6, 72, 72);
            }

            public void Show(Ui ui, UpgradeShop shop, Wallet wallet)
            {
                var cost = shop.GetNextCost(_id);
                _level.text = "Level " + shop.GetLevel(_id);
                _price.text = cost.HasValue ? "   " + cost.Value : "MAX";
                _coin.gameObject.SetActive(cost.HasValue);
                _buy.sprite = ui.Art.Get(cost.HasValue && wallet.Coins >= cost.Value ? "btn_orange" : "btn_grey");
            }
        }
    }
}
