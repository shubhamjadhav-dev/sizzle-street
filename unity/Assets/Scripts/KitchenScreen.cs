#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using SizzleStreet.Core;
using UnityEngine;
using UnityEngine.UI;

namespace SizzleStreet.Game
{
    /// <summary>The level itself: customers, stations, plate, pantry and the bar along the top. Draws state, decides nothing.</summary>
    internal sealed class KitchenScreen
    {
        private const float GoalWidth = 420;

        private readonly Ui _ui;
        private readonly IReadOnlyList<Recipe> _menu;
        private readonly GameObject _root, _comboRoot;
        private readonly SeatView[] _seats;
        private readonly StationView[] _stations;
        private readonly Transform _plateItems, _effects;
        private readonly List<GameObject> _plateIcons = new List<GameObject>();
        private readonly Text _time, _coins, _combo, _level;
        private readonly Image _goalBar;
        private string _plateShown = "";

        public KitchenScreen(Ui ui, Transform parent, IReadOnlyList<Recipe> menu, Action<int> onSeat, Action<int> onStation, Action<string> onPantry, Action onTrash)
        {
            _ui = ui;
            _menu = menu;
            _root = ui.Fill(parent, "Kitchen").gameObject;
            var root = _root.transform;

            _seats = new[] { -620f, 0f, 620f }.Select((x, i) => new SeatView(ui, root, x, () => onSeat(i))).ToArray();
            _stations = new[]
            {
                new StationView(ui, root, "grill", -740, 42, () => onStation(0)),
                new StationView(ui, root, "grill", -360, 42, () => onStation(1)),
                new StationView(ui, root, "fryer", 20, 72, () => onStation(2)),
            };

            ui.Picture(root, "plate", 600, -185, 470, 225);
            _plateItems = ui.Group(root, "PlateItems", 600, -150, 400, 200);

            var pantry = new[] { ("patty", "Patty"), ("sausage", "Sausage"), ("fries", "Potato"), ("bun", "Bun") };
            for (var i = 0; i < pantry.Length; i++)
            {
                var (item, name) = pantry[i];
                var crate = ui.Picture(root, "crate_" + item, -740 + i * 300, -420, 260, 204);
                ui.MakeButton(crate, () => onPantry(item));
                ui.Label(crate.transform, name, 0, -52, 220, 56, 40, Color.white, outlined: true);
            }

            var bin = ui.Picture(root, "bin", 780, -420, 180, 196);
            ui.MakeButton(bin, onTrash);
            ui.Label(bin.transform, "Clear plate", 0, -66, 240, 50, 34, Color.white, outlined: true);
            ui.Label(root, "Tap a customer to serve the plate", 510, -420, 300, 110, 34, new Color(1f, 0.95f, 0.82f), outlined: true);

            var hud = ui.Group(root, "Hud", 0, -62, 1840, 96);
            hud.anchorMin = hud.anchorMax = new Vector2(0.5f, 1f);
            var timePanel = ui.Picture(hud, "panel", -770, 0, 280, 96).transform;
            ui.Picture(timePanel, "clock", -82, 2, 66, 66);
            _time = ui.Label(timePanel, "", 34, 0, 150, 70, 50, Ui.Ink);
            var goalPanel = ui.Picture(hud, "panel", -310, 0, 560, 96).transform;
            ui.Picture(goalPanel, "coin", -222, 2, 66, 66);
            ui.Block(goalPanel, "GoalBack", 40, 0, GoalWidth + 8, 46, Ui.Ink);
            _goalBar = ui.Block(goalPanel, "Goal", 40 - GoalWidth / 2, 0, GoalWidth, 38, new Color(0.35f, 0.76f, 0.33f));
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

        public static string SpriteOnPlate(string item) => item == "bun" ? "bun" : item + "_cooked";

        public void SetVisible(bool visible) => _root.SetActive(visible);

        public void Show(Level level, int levelNumber, Customer?[] seats, int[] looks, CookingStation[] stations, Plate plate, float deltaSeconds)
        {
            for (var i = 0; i < _seats.Length; i++) _seats[i].Show(seats[i], looks[i], deltaSeconds);
            for (var i = 0; i < _stations.Length; i++) _stations[i].Show(stations[i], deltaSeconds);
            ShowPlate(plate);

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
            var root = _ui.Group(_effects, "Coins", position.x, position.y, 300, 110);
            _ui.Picture(root, "coin", -70, 0, 96, 96);
            _ui.Label(root, "+" + coins, 50, 0, 200, 110, 84, new Color(1f, 0.85f, 0.3f), outlined: true);
            root.gameObject.AddComponent<FloatingText>();
        }

        private void ShowPlate(Plate plate)
        {
            var key = string.Join("+", plate.Items);
            if (key == _plateShown) return;
            _plateShown = key;
            foreach (var icon in _plateIcons) UnityEngine.Object.Destroy(icon);
            _plateIcons.Clear();

            var dish = _menu.FirstOrDefault(plate.Matches);
            if (dish != null)
            {
                _plateIcons.Add(_ui.Picture(_plateItems, "dish_" + dish.Id, 0, 10, 200, 200).gameObject);
                return;
            }
            var count = plate.Items.Count;
            var gap = Mathf.Min(120f, 300f / Mathf.Max(1, count - 1));
            for (var i = 0; i < count; i++)
                _plateIcons.Add(_ui.Picture(_plateItems, SpriteOnPlate(plate.Items[i]), (i - (count - 1) / 2f) * gap, 0, 150, 150).gameObject);
        }
    }
}
