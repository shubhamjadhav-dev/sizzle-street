#nullable enable
using System;
using System.Linq;
using SizzleStreet.Core;
using UnityEngine;
using UnityEngine.UI;

namespace SizzleStreet.Game
{
    /// <summary>End of a level: stars, coins and why it was won or lost.</summary>
    internal sealed class ResultsScreen
    {
        private readonly Ui _ui;
        private readonly GameObject _root;
        private readonly Text _title, _coins, _detail;
        private readonly Image[] _stars;

        public ResultsScreen(Ui ui, Transform parent, Action onContinue)
        {
            _ui = ui;
            _root = ui.Fill(parent, "Results").gameObject;
            var panel = ui.Picture(_root.transform, "panel", 0, 0, 980, 860).transform;
            _title = ui.Label(panel, "", 0, 320, 820, 120, 88, Ui.Ink);
            _stars = new[] { -230f, 0f, 230f }.Select(x => ui.Picture(panel, "star_off", x, x == 0 ? 170 : 140, 210, 210)).ToArray();
            ui.Picture(panel, "coin", -190, -45, 100, 100);
            _coins = ui.Label(panel, "", 60, -45, 400, 100, 72, Ui.Ink);
            _detail = ui.Label(panel, "", 0, -150, 800, 110, 42, Ui.Ink);
            ui.TextButton(panel, "btn_green", "Continue", 0, -300, 480, 150, 70, onContinue, out _);
        }

        public void SetVisible(bool visible) => _root.SetActive(visible);

        public void Show(Level level)
        {
            var won = level.Status == LevelStatus.Won;
            _title.text = won ? "Level complete!" : "Not this time";
            for (var i = 0; i < _stars.Length; i++) _stars[i].sprite = _ui.Art.Get(i < level.Stars ? "star_on" : "star_off");
            _coins.text = level.EarnedCoins + " / " + level.Config.GoalCoins;
            var lost = level.LostCustomers == 0 ? "No customers lost." : "Customers who left: " + level.LostCustomers + ".";
            _detail.text = won ? lost : "You needed " + (level.Config.GoalCoins - level.EarnedCoins) + " more coins. " + lost;
        }
    }
}
