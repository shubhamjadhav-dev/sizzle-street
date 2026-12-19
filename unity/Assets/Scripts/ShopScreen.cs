#nullable enable
using System;
using SizzleStreet.Core;
using UnityEngine;
using UnityEngine.UI;

namespace SizzleStreet.Game
{
    /// <summary>Between shifts: the title, what you own and your chef level, normal or elite upgrades, the menu and Open buttons, and the help and sound buttons.</summary>
    internal sealed class ShopScreen
    {
        private const string MachineEffect = "Faster, +1 coin\nfor its food";

        private readonly Ui _ui;
        private readonly GameObject _root;
        private readonly GameObject[] _pages; // normal upgrades, machines, elite upgrades
        private readonly Text _coins, _diamonds, _next, _machinesText, _eliteText;
        private readonly ChefBar _chef;
        private readonly Image _soundButton, _soundIcon, _musicButton, _musicIcon, _machinesIcon, _eliteIcon;
        private readonly Card[] _cards;
        private readonly GameObject _giftWaiting;

        public ShopScreen(Ui ui, Transform parent, Action<string> onBuy, Action onPlay, Action onMenu, Action onMachines, Action onElite, Action onDaily, Action onHelp, Action onSound, Action onMusic, Action? onDiamonds)
        {
            _ui = ui;
            _root = ui.Fill(parent, "Shop").gameObject;
            var root = _root.transform;

            var sign = ui.Picture(root, "sign", -40, 350, 860, 248).transform;
            ui.Label(sign, "Sizzle Street", 0, -10, 720, 130, 110, new Color(1f, 0.94f, 0.75f), outlined: true);

            _coins = Purse("coin", onDiamonds == null ? 800 : 512, 224, out _);
            _diamonds = Purse("diamond", 724, 188, out var diamondPurse);
            diamondPurse.gameObject.SetActive(onDiamonds != null);
            if (onDiamonds != null)
            {
                ui.MakeButton(diamondPurse, onDiamonds);
                var more = ui.TextButton(root, "btn_green", "", 874, 440, 104, 104, 10, onDiamonds, out _);
                more.name = "MoreDiamonds";
                ui.Picture(more.transform, "plus", 0, 5, 62, 62);
            }

            ui.TextButton(root, "btn_orange", "?", -850, 420, 120, 120, 76, onHelp, out _).name = "Help";
            _soundButton = ui.TextButton(root, "btn_orange", "", -715, 420, 120, 120, 10, onSound, out _);
            _soundIcon = ui.Picture(_soundButton.transform, "sound_on", 0, 5, 72, 72);
            _musicButton = ui.TextButton(root, "btn_orange", "", -580, 420, 120, 120, 10, onMusic, out _);
            _musicIcon = ui.Picture(_musicButton.transform, "music_on", 0, 5, 72, 72);

            var daily = ui.TextButton(root, "btn_orange", "Today", -715, 270, 390, 124, 56, onDaily, out var dailyText);
            daily.name = "Today";
            dailyText.rectTransform.anchoredPosition = new Vector2(44, 6);
            dailyText.rectTransform.sizeDelta = new Vector2(230, 90);
            ui.Picture(daily.transform, "gift", -120, 8, 88, 88);
            var badge = ui.Pill(daily.transform, "GiftWaiting", 180, 46, 56, 56, new Color(0.89f, 0.25f, 0.23f));
            ui.Label(badge.transform, "!", 0, 1, 50, 50, 44, Color.white);
            _giftWaiting = badge.gameObject;

            _chef = new ChefBar(ui, root, 685, 325, 440);
            _next = ui.Label(root, "", 685, 262, 500, 56, 34, Color.white, outlined: true);

            var normal = ui.Fill(root, "Normal");
            var machines = ui.Fill(root, "Machines");
            var elite = ui.Fill(root, "Elite");
            _pages = new[] { normal.gameObject, machines.gameObject, elite.gameObject };
            _cards = new[]
            {
                new Card(ui, normal, -690, "up_stove", UpgradeIds.FasterStove, "Faster Stove", "Cooks faster", onBuy),
                new Card(ui, normal, -230, "up_chair", UpgradeIds.ComfyChairs, "Comfy Chairs", "Guests wait longer", onBuy),
                new Card(ui, normal, 230, "up_pan", UpgradeIds.SturdyPans, "Sturdy Pans", "Food burns later", onBuy),
                new Card(ui, normal, 690, "up_fresh", UpgradeIds.FreshIngredients, "Fresh Food", "+1 coin per dish", onBuy),
                new Card(ui, machines, -690, "grill", UpgradeIds.Machine("grill"), "Grill", MachineEffect, onBuy, tall: true),
                new Card(ui, machines, -230, "fryer", UpgradeIds.Machine("fryer"), "Fryer", MachineEffect, onBuy, tall: true),
                new Card(ui, machines, 230, "blender", UpgradeIds.Machine("blender"), "Blender", MachineEffect, onBuy, tall: true),
                new Card(ui, machines, 690, "oven", UpgradeIds.Machine("oven"), "Oven", MachineEffect, onBuy, tall: true),
                new Card(ui, elite, -690, "up_smart", UpgradeIds.SmartStove, "Smart Stove", "Takes food off,\nnever burns", onBuy, elite: true),
                new Card(ui, elite, -230, "up_double", UpgradeIds.DoubleStove, "Double Stove", "Every cook\nmakes 2", onBuy, elite: true),
                new Card(ui, elite, 230, "up_vip", UpgradeIds.VipLounge, "VIP Lounge", "Guests wait 2x,\ntip 2x", onBuy, elite: true),
                new Card(ui, elite, 690, "up_gold", UpgradeIds.GoldenPlates, "Golden Plates", "50% more\ncoins", onBuy, elite: true),
            };

            // The buttons along the bottom. Without a diamond shop there are no elite upgrades, and the others move together.
            var shift = onDiamonds == null ? 165 : 0;
            PageButton("Menu", "menu", "Menu", -705 + shift, 330, onMenu, out _, out _);
            PageButton("Machines", "oven", "Machines", -315 + shift, 410, onMachines, out _machinesText, out _machinesIcon);
            PageButton("SwitchUpgrades", "diamond", "Elite", 75, 330, onElite, out _eliteText, out _eliteIcon).gameObject.SetActive(onDiamonds != null);
            ui.TextButton(root, "btn_green", "Open kitchen", onDiamonds == null ? 480 : 567, -415, 600, 170, 78, onPlay, out _);
            ShowPage(0);

            Image PageButton(string name, string icon, string text, float x, float width, Action onTap, out Text label, out Image picture)
            {
                var button = ui.TextButton(root, "btn_orange", text, x, -415, width, 160, 56, onTap, out label);
                button.name = name;
                label.rectTransform.anchoredPosition = new Vector2(44, 6);
                label.rectTransform.sizeDelta = new Vector2(width - 140, 120);
                picture = ui.Picture(button.transform, icon, 76 - width / 2, 6, 84, 84);
                return button;
            }

            Text Purse(string icon, float x, float width, out Image panel)
            {
                panel = ui.Picture(root, "panel", x, 440, width, 96);
                ui.Picture(panel.transform, icon, 48 - width / 2, 2, 60, 60);
                return ui.Label(panel.transform, "0", 30, 0, width - 108, 70, 48, Ui.Ink);
            }
        }

        public void SetVisible(bool visible) => _root.SetActive(visible);

        /// <summary>Shows the machines, or the normal upgrades again.</summary>
        public void ToggleMachines() => ShowPage(_pages[1].activeSelf ? 0 : 1);

        /// <summary>Shows the elite upgrades, or the normal ones again.</summary>
        public void ToggleElite() => ShowPage(_pages[2].activeSelf ? 0 : 2);

        private void ShowPage(int page)
        {
            for (var i = 0; i < _pages.Length; i++) _pages[i].SetActive(i == page);
            _machinesText.text = page == 1 ? "Upgrades" : "Machines";
            _machinesIcon.sprite = _ui.Art.Get(page == 1 ? "up_stove" : "oven");
            _eliteText.text = page == 2 ? "Normal" : "Elite";
            _eliteIcon.sprite = _ui.Art.Get(page == 2 ? "coin" : "diamond");
        }

        public void Show(PlayerProgress progress)
        {
            _coins.text = progress.Wallet.Coins.ToString();
            _diamonds.text = progress.Wallet.Diamonds.ToString();
            _chef.Show(progress.Xp);
            _giftWaiting.SetActive(progress.Daily.BonusReady);
            var next = progress.NextUnlock;
            _next.text = next == null ? "All food unlocked!" : "Level " + next.UnlockLevel + " unlocks " + next.Name;
            foreach (var card in _cards) card.Show(_ui, progress);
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
            private readonly bool _elite;
            private readonly Text _level, _price;
            private readonly Image _buy, _coin;

            public Card(Ui ui, Transform parent, float x, string icon, string id, string name, string effect, Action<string> onBuy, bool elite = false, bool tall = false)
            {
                _id = id;
                _elite = elite;
                tall |= elite; // room for two lines about the effect
                var back = ui.Picture(parent, "panel", x, -50, 445, 440);
                if (elite) back.color = new Color(1f, 0.9f, 0.6f);
                var panel = back.transform;
                ui.Picture(panel, icon, -125, 85, 150, 150);
                ui.Label(panel, name, 66, 140, 226, 64, 44, Ui.Ink);
                ui.Label(panel, effect, 66, tall ? 64 : 82, 226, tall ? 92 : 56, 32, Ui.Ink);
                _level = ui.Label(panel, "", 66, tall ? -8 : 28, 226, 46, 34, new Color(0.79f, 0.26f, 0.23f));
                _buy = ui.TextButton(panel, "btn_orange", "", 0, -115, 350, 135, 60, () => onBuy(id), out _price);
                _buy.name = "buy_" + id;
                _coin = ui.Picture(_buy.transform, elite ? "diamond" : "coin", -95, 6, 72, 72);
            }

            public void Show(Ui ui, PlayerProgress progress)
            {
                var cost = progress.Shop.GetNextCost(_id);
                var unlockLevel = progress.UnlockLevelOf(_id);
                var locked = unlockLevel > progress.ChefLevel;
                _level.text = _elite || locked ? "" : "Level " + progress.Shop.GetLevel(_id);
                _price.text = locked ? "Chef level " + unlockLevel : cost.HasValue ? "   " + cost.Value : _elite ? "Yours!" : "MAX";
                _coin.gameObject.SetActive(cost.HasValue && !locked);
                var affordable = cost.HasValue && !locked && (_elite ? progress.Wallet.Diamonds : progress.Wallet.Coins) >= cost.Value;
                _buy.sprite = ui.Art.Get(affordable ? "btn_orange" : "btn_grey");
            }
        }
    }
}
