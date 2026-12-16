#nullable enable
using System;
using SizzleStreet.Core;
using UnityEngine;
using UnityEngine.UI;

namespace SizzleStreet.Game
{
    /// <summary>Between levels: the title, your coins, the two upgrades, the Play button and the help and sound buttons.</summary>
    internal sealed class ShopScreen
    {
        private readonly Ui _ui;
        private readonly GameObject _root;
        private readonly Text _coins, _play;
        private readonly Image _soundButton, _soundIcon, _musicButton, _musicIcon;
        private readonly Card _stove, _chairs;

        public ShopScreen(Ui ui, Transform parent, Action<string> onBuy, Action onPlay, Action onHelp, Action onSound, Action onMusic, Action? onCoins)
        {
            _ui = ui;
            _root = ui.Fill(parent, "Shop").gameObject;
            var root = _root.transform;

            var sign = ui.Picture(root, "sign", 0, 350, 860, 248).transform;
            ui.Label(sign, "Sizzle Street", 0, -10, 720, 130, 110, new Color(1f, 0.94f, 0.75f), outlined: true);

            var purse = ui.Picture(root, "panel", onCoins == null ? 770 : 670, 420, 300, 100).transform;
            if (onCoins != null)
            {
                ui.MakeButton(purse.GetComponent<Image>(), onCoins);
                var more = ui.TextButton(root, "btn_green", "", 870, 420, 110, 110, 10, onCoins, out _);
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

            _stove = new Card(ui, root, -300, "up_stove", "Faster Stove", "Cooks 25% faster", () => onBuy(UpgradeIds.FasterStove));
            _chairs = new Card(ui, root, 300, "up_chair", "Comfy Chairs", "Guests wait 20% longer", () => onBuy(UpgradeIds.ComfyChairs));

            ui.TextButton(root, "btn_green", "", 0, -400, 620, 170, 78, onPlay, out _play);
        }

        public void SetVisible(bool visible) => _root.SetActive(visible);

        public void Show(UpgradeShop shop, Wallet wallet, int levelNumber)
        {
            _coins.text = wallet.Coins.ToString();
            _play.text = "Play level " + levelNumber;
            _stove.Show(_ui, shop, wallet, UpgradeIds.FasterStove);
            _chairs.Show(_ui, shop, wallet, UpgradeIds.ComfyChairs);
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
            private readonly Text _level, _price;
            private readonly Image _buy, _coin;

            public Card(Ui ui, Transform parent, float x, string icon, string name, string effect, Action onBuy)
            {
                var panel = ui.Picture(parent, "panel", x, -55, 560, 480).transform;
                ui.Picture(panel, icon, -150, 95, 190, 190);
                ui.Label(panel, name, 95, 150, 290, 70, 50, Ui.Ink);
                ui.Label(panel, effect, 95, 85, 290, 80, 34, Ui.Ink);
                _level = ui.Label(panel, "", 95, 25, 290, 50, 36, new Color(0.79f, 0.26f, 0.23f));
                _buy = ui.TextButton(panel, "btn_orange", "", 0, -130, 400, 140, 62, onBuy, out _price);
                _coin = ui.Picture(_buy.transform, "coin", -105, 6, 74, 74);
            }

            public void Show(Ui ui, UpgradeShop shop, Wallet wallet, string id)
            {
                var cost = shop.GetNextCost(id);
                _level.text = "Level " + shop.GetLevel(id);
                _price.text = cost.HasValue ? "   " + cost.Value : "MAX";
                _coin.gameObject.SetActive(cost.HasValue);
                _buy.sprite = ui.Art.Get(cost.HasValue && wallet.Coins >= cost.Value ? "btn_orange" : "btn_grey");
            }
        }
    }
}
