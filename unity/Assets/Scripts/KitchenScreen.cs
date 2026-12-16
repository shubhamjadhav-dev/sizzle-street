#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using SizzleStreet.Core;
using UnityEngine;
using UnityEngine.UI;

namespace SizzleStreet.Game
{
    /// <summary>The level itself: customers, stations, serving trays, ingredients and the bar along the top. Draws state, decides nothing.</summary>
    internal sealed class KitchenScreen
    {
        private const float GoalWidth = 420;

        private readonly Ui _ui;
        private readonly GameObject _root, _comboRoot;
        private readonly SeatView[] _seats;
        private readonly StationView[] _stations;
        private readonly TrayView[] _trays;
        private readonly Transform _effects;
        private readonly Text _time, _coins, _combo, _level;
        private readonly Image _goalBar;

        public KitchenScreen(Ui ui, Transform parent, IReadOnlyList<ServingTray> trays, Action<int> onSeat, Action<int> onStation, Action<string> onPantry, Action<int> onTray)
        {
            _ui = ui;
            _root = ui.Fill(parent, "Kitchen").gameObject;
            var root = _root.transform;

            _seats = new[] { -620f, 0f, 620f }.Select((x, i) => new SeatView(ui, root, x, () => onSeat(i))).ToArray();
            // Each kind of food has its own part of the counter: where it cooks, where it waits and what it is made of.
            ui.Picture(root, "panel_steel", -765, -180, 340, 312);
            ui.Picture(root, "panel_wood", -475, -180, 232, 312);
            ui.Picture(root, "panel_wood", -210, -180, 280, 312);
            ui.Picture(root, "panel_wood", 85, -180, 280, 312);
            ui.Picture(root, "panel_steel", 580, -180, 692, 312);
            _stations = new[]
            {
                new StationView(ui, root, "grill", 410, 40, () => onStation(0)),
                new StationView(ui, root, "grill", 750, 40, () => onStation(1)),
                new StationView(ui, root, "fryer", -765, 64, () => onStation(2)),
            };

            var columns = new Dictionary<string, float> { ["fries"] = -475, ["burger"] = -210, ["hotdog"] = 85 };
            _trays = trays.Select((tray, i) =>
            {
                var firstOfItsKind = trays.Take(i).All(t => t.Dish != tray.Dish);
                return new TrayView(ui, root, tray.Dish.Id, columns[tray.Dish.Id], firstOfItsKind ? -116 : -258, () => onTray(i));
            }).ToArray();

            foreach (var (item, name, x) in new[] { ("fries", "Potato", -765f), ("bun", "Bun", -210f), ("roll", "Roll", 85f), ("patty", "Patty", 410f), ("sausage", "Sausage", 750f) })
            {
                var crate = ui.Picture(root, "crate_" + item, x, -442, 234, 184);
                ui.MakeButton(crate, () => onPantry(item));
                ui.Label(crate.transform, name, 0, -48, 200, 54, 40, Color.white, outlined: true);
            }
            ui.Label(root, "Tap finished food to serve it", -475, -442, 230, 120, 34, new Color(1f, 0.95f, 0.82f), outlined: true);

            var hud = ui.Group(root, "Hud", 0, -62, 1840, 96);
            hud.anchorMin = hud.anchorMax = new Vector2(0.5f, 1f);
            var timePanel = ui.Picture(hud, "panel", -770, 0, 280, 96).transform;
            ui.Picture(timePanel, "clock", -82, 2, 66, 66);
            _time = ui.Label(timePanel, "", 34, 0, 150, 70, 50, Ui.Ink);
            var goalPanel = ui.Picture(hud, "panel", -310, 0, 560, 96).transform;
            ui.Picture(goalPanel, "coin", -222, 2, 66, 66);
            ui.Pill(goalPanel, "GoalBack", 40, 0, GoalWidth + 8, 46, Ui.Ink);
            _goalBar = ui.Pill(goalPanel, "Goal", 40 - GoalWidth / 2, 0, GoalWidth, 38, new Color(0.35f, 0.76f, 0.33f));
            _goalBar.rectTransform.pivot = new Vector2(0, 0.5f);
            _coins = ui.Label(goalPanel, "", 40, 0, 400, 44, 36, Color.white, outlined: true);
            var comboPanel = ui.Picture(hud, "panel", 160, 0, 300, 96).transform;
            _comboRoot = comboPanel.gameObject;
            ui.Picture(comboPanel, "flame", -92, 2, 66, 66);
            _combo = ui.Label(comboPanel, "", 34, 0, 180, 70, 42, Ui.Ink);
            var levelPanel = ui.Picture(hud, "panel", 780, 0, 260, 96).transform;
            _level = ui.Label(levelPanel, "", 0, 0, 210, 70, 44, Ui.Ink);

            _effects = ui.Fill(root, "Effects");
        }

        public static string SpriteOfPart(string item) => item == "bun" || item == "roll" ? item : item + "_cooked";

        public void SetVisible(bool visible) => _root.SetActive(visible);

        public void Show(Level level, int levelNumber, Customer?[] seats, int[] looks, CookingStation[] stations, ServingCounter counter, float deltaSeconds)
        {
            for (var i = 0; i < _seats.Length; i++) _seats[i].Show(seats[i], looks[i], deltaSeconds);
            for (var i = 0; i < _stations.Length; i++) _stations[i].Show(stations[i], deltaSeconds);
            for (var i = 0; i < _trays.Length; i++)
            {
                var tray = counter.Trays[i];
                _trays[i].Show(tray, seats.Any(c => c != null && c.Wants(tray.Dish)), deltaSeconds);
            }

            _time.text = Mathf.CeilToInt((float)level.TimeRemaining) + "s";
            _time.color = level.TimeRemaining < 10 ? new Color(0.85f, 0.2f, 0.18f) : Ui.Ink;
            _coins.text = level.EarnedCoins + " / " + level.Config.GoalCoins;
            _goalBar.rectTransform.sizeDelta = new Vector2(GoalWidth * Mathf.Clamp01((float)level.EarnedCoins / level.Config.GoalCoins), 38);
            _comboRoot.SetActive(level.Combo > 1);
            _combo.text = "x" + level.Combo;
            _level.text = levelNumber > 0 ? "Level " + levelNumber : "Practice";
        }

        /// <summary>Where the tutorial hand points, measured from the middle of the screen.</summary>
        public Vector2 PositionOf(string name) => ((RectTransform)_root.transform.Find(name)).anchoredPosition;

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
