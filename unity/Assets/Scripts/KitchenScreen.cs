#nullable enable
using System;
using System.Linq;
using SizzleStreet.Core;
using UnityEngine;
using UnityEngine.UI;

namespace SizzleStreet.Game
{
    /// <summary>A shift in the kitchen: customers, the counter and the bar along the top. Draws state, decides nothing.</summary>
    internal sealed class KitchenScreen
    {
        private readonly Ui _ui;
        private readonly GameObject _root, _comboRoot;
        private readonly SeatView[] _seats;
        private readonly RectTransform _counterRoot;
        private readonly Action<int> _onStation, _onTray;
        private readonly Action<string> _onPantry;
        private readonly Transform _effects;
        private readonly Text _time, _coins, _combo;
        private readonly ChefBar _chef;
        private CounterView? _counter;

        public KitchenScreen(Ui ui, Transform parent, Action<int> onSeat, Action<int> onStation, Action<string> onPantry, Action<int> onTray)
        {
            _ui = ui;
            _onStation = onStation;
            _onPantry = onPantry;
            _onTray = onTray;
            _root = ui.Fill(parent, "Kitchen").gameObject;
            var root = _root.transform;

            _seats = new[] { -620f, 0f, 620f }.Select((x, i) => new SeatView(ui, root, x, () => onSeat(i))).ToArray();
            _counterRoot = ui.Fill(root, "CounterRoot");

            var hud = ui.Group(root, "Hud", 0, -62, 1840, 96);
            hud.anchorMin = hud.anchorMax = new Vector2(0.5f, 1f);
            var timePanel = ui.Picture(hud, "panel", -770, 0, 280, 96).transform;
            ui.Picture(timePanel, "clock", -82, 2, 66, 66);
            _time = ui.Label(timePanel, "", 34, 0, 150, 70, 50, Ui.Ink);
            var coinPanel = ui.Picture(hud, "panel", -460, 0, 300, 96).transform;
            ui.Picture(coinPanel, "coin", -92, 2, 66, 66);
            _coins = ui.Label(coinPanel, "", 34, 0, 170, 70, 50, Ui.Ink);
            var comboPanel = ui.Picture(hud, "panel", -130, 0, 300, 96).transform;
            _comboRoot = comboPanel.gameObject;
            ui.Picture(comboPanel, "flame", -92, 2, 66, 66);
            _combo = ui.Label(comboPanel, "", 34, 0, 180, 70, 42, Ui.Ink);
            _chef = new ChefBar(ui, hud, 660, 0, 440);

            _effects = ui.Fill(root, "Effects");
        }

        public static string SpriteOfPart(string item) => item == "bun" || item == "roll" ? item : item + "_cooked";

        public void SetVisible(bool visible) => _root.SetActive(visible);

        /// <summary>Draws the counter for this kitchen. Call it at the start of every shift.</summary>
        public void Build(Kitchen kitchen)
        {
            _counter?.Remove();
            _counter = new CounterView(_ui, _counterRoot, kitchen, _onStation, _onPantry, _onTray);
        }

        /// <param name="xp">Experience before this shift.</param>
        public void Show(Shift shift, int xp, Customer?[] seats, int[] looks, Kitchen kitchen, float deltaSeconds)
        {
            for (var i = 0; i < _seats.Length; i++) _seats[i].Show(seats[i], looks[i], deltaSeconds);
            _counter?.Show(kitchen, seats, deltaSeconds);

            _time.text = Mathf.CeilToInt((float)shift.TimeRemaining) + "s";
            _time.color = shift.TimeRemaining < 10 ? new Color(0.85f, 0.2f, 0.18f) : Ui.Ink;
            _coins.text = shift.EarnedCoins.ToString();
            _chef.Show(xp + shift.EarnedXp);
            _comboRoot.SetActive(shift.Combo > 1);
            _combo.text = "x" + shift.Combo;
        }

        /// <summary>Where the tutorial hand points, measured from the middle of the screen.</summary>
        public Vector2 PositionOf(string name) => _counter!.PositionOf(name);

        public void Celebrate(int seat, int coins)
        {
            var position = _seats[seat].Position;
            var root = _ui.Group(_effects, "Coins", position.x, position.y - 120, 300, 110);
            _ui.Picture(root, "coin", -70, 0, 96, 96);
            _ui.Label(root, "+" + coins, 50, 0, 200, 110, 84, new Color(1f, 0.85f, 0.3f), outlined: true);
            root.gameObject.AddComponent<FloatingText>();
        }
    }
}
