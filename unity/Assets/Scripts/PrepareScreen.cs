#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using SizzleStreet.Core;
using UnityEngine;
using UnityEngine.UI;

namespace SizzleStreet.Game
{
    /// <summary>Before a shift: its three goals, and the boosters the player may add. Opens over the start screen.</summary>
    internal sealed class PrepareScreen
    {
        private readonly Ui _ui;
        private readonly GameObject _root;
        private readonly Image[] _goalIcons;
        private readonly Text[] _goalTexts;
        private readonly Text _coins;
        private readonly Card[] _cards;

        public PrepareScreen(Ui ui, Transform parent, Action<Booster> onBooster, Action onStart, Action onClose)
        {
            _ui = ui;
            var shade = ui.Block(parent, "Prepare", 0, 0, 4000, 3000, new Color(0.15f, 0.07f, 0.05f, 0.65f));
            shade.raycastTarget = true; // nothing behind it can be tapped
            _root = shade.gameObject;
            var panel = ui.Picture(_root.transform, "panel", 0, -30, 1560, 960).transform;
            ui.Label(panel, "Goals for this shift", 0, 400, 900, 90, 74, Ui.Ink);
            var close = ui.TextButton(panel, "btn_orange", "", 690, 400, 110, 110, 10, onClose, out _);
            close.name = "Close";
            ui.Picture(close.transform, "close", 0, 5, 70, 70);

            var rows = Enumerable.Range(0, ShiftGoals.PerShift).Select(i => ui.Group(panel, "Goal", (i - 1) * 470, 245, 450, 160)).ToArray();
            _goalIcons = rows.Select(row => ui.Picture(row, "coin", -160, 0, 110, 110)).ToArray();
            _goalTexts = rows.Select(row => ui.Label(row, "", 60, 16, 310, 80, 46, Ui.Ink)).ToArray();
            foreach (var row in rows)
            {
                ui.Picture(row, "star_on", 10, -46, 46, 46);
                ui.Label(row, "+" + ShiftGoals.StarCoins + " coins", 115, -46, 150, 44, 34, Ui.Ink);
            }

            ui.Label(panel, "Need a little help? Only if you like, for this shift:", 0, 118, 1300, 56, 40, Ui.Ink);
            _cards = new[]
            {
                new Card(ui, panel, -470, Booster.ExtraTime, "boost_time", "Extra Time", "+" + Boosters.ExtraSeconds + " seconds", onBooster),
                new Card(ui, panel, 0, Booster.CoolStove, "boost_cool", "Cool Stove", "Nothing burns", onBooster),
                new Card(ui, panel, 470, Booster.Cookies, "boost_cookies", "Cookies", "Tap once: guests\nare patient again", onBooster),
            };

            ui.Picture(panel, "coin", -560, -385, 72, 72);
            _coins = ui.Label(panel, "", -425, -385, 180, 80, 54, Ui.Ink);
            ui.TextButton(panel, "btn_green", "Start!", 120, -385, 520, 150, 78, onStart, out _).name = "StartShift";
            SetVisible(false);
        }

        public bool Visible => _root.activeSelf;

        public void SetVisible(bool visible) => _root.SetActive(visible);

        public void Show(PlayerProgress progress, ICollection<Booster> chosen)
        {
            var goals = progress.NextGoals;
            for (var i = 0; i < goals.Count; i++)
            {
                _goalIcons[i].sprite = _ui.Art.Get(GoalText.Icon(goals[i]));
                _goalTexts[i].text = GoalText.Long(goals[i]);
            }
            var left = progress.Wallet.Coins - chosen.Sum(Boosters.PriceOf);
            _coins.text = left.ToString();
            foreach (var card in _cards) card.Show(_ui, chosen.Contains(card.Booster), progress.Needs(card.Booster), left);
        }

        private sealed class Card
        {
            private readonly Image _button;
            private readonly Text _price;
            private readonly GameObject _coin, _tick;

            public Card(Ui ui, Transform parent, float x, Booster booster, string icon, string name, string effect, Action<Booster> onTap)
            {
                Booster = booster;
                var panel = ui.Picture(parent, "panel_wood", x, -110, 440, 370);
                panel.name = icon;
                ui.MakeButton(panel, () => onTap(booster));
                ui.Picture(panel.transform, icon, -110, 55, 170, 170);
                ui.Label(panel.transform, name, 95, 105, 200, 60, 42, Color.white, outlined: true);
                ui.Label(panel.transform, effect, 95, 28, 200, 96, 32, Color.white, outlined: true);
                _button = ui.Picture(panel.transform, "btn_orange", 0, -105, 330, 115);
                _price = ui.Label(_button.transform, "", 0, 6, 270, 80, 46, Color.white, outlined: true);
                _coin = ui.Picture(_button.transform, "coin", -80, 6, 62, 62).gameObject;
                _tick = ui.Picture(panel.transform, "tick", -185, 150, 84, 84).gameObject;
            }

            public Booster Booster { get; }

            /// <param name="coinsLeft">What the player still has after paying for the chosen boosters.</param>
            public void Show(Ui ui, bool chosen, bool needed, int coinsLeft)
            {
                var price = Boosters.PriceOf(Booster);
                _tick.SetActive(chosen);
                _coin.SetActive(needed && !chosen);
                _price.text = chosen ? "Added" : needed ? "    " + price : "Not needed";
                _button.sprite = ui.Art.Get(chosen ? "btn_green" : needed && coinsLeft >= price ? "btn_orange" : "btn_grey");
            }
        }
    }
}
