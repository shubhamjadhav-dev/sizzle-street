#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using SizzleStreet.Core;
using UnityEngine;

namespace SizzleStreet.Game
{
    /// <summary>
    /// The working part of the kitchen: stations, places for dishes, and the ingredients below them.
    /// It shows only what the menu needs, so it grows with it, and shrinks its pieces when the screen gets full.
    /// </summary>
    internal sealed class CounterView
    {
        private const float PanelY = -180, PantryY = -442, PanelHeight = 312, Gap = 15, Margin = 20;

        private readonly Ui _ui;
        private readonly Fx _fx;
        private readonly Dictionary<string, Transform> _crates = new Dictionary<string, Transform>();
        private readonly List<(string dish, Vector2 at)> _served = new List<(string, Vector2)>();
        private StationState[] _lastStates = Array.Empty<StationState>();
        private string?[] _lastItems = Array.Empty<string?>();
        private List<string>[] _lastTrays = Array.Empty<List<string>>();
        private bool[] _lastFinished = Array.Empty<bool>();
        private readonly Transform _root;
        private readonly RectTransform _panels, _pantry;
        private readonly List<StationView> _stations = new List<StationView>();
        private readonly List<TrayView> _trays = new List<TrayView>();
        private readonly Action<int> _onStation, _onTray;
        private readonly Action<string> _onPantry;
        private float _left;

        public CounterView(Ui ui, Fx fx, RectTransform root, Kitchen kitchen, Action<int> onStation, Action<string> onPantry, Action<int> onTray)
        {
            _ui = ui;
            _fx = fx;
            _root = root;
            _onStation = onStation;
            _onPantry = onPantry;
            _onTray = onTray;
            _panels = ui.Group(root, "Counter", 0, PanelY, 0, 0);
            _pantry = ui.Group(root, "Pantry", 0, PantryY, 0, 0);

            // Each kind of food has its own part: where it is prepared, where it waits and what it is made of.
            var dishes = kitchen.Menu.Select(d => d.Id).ToList();
            var stations = kitchen.Stations.Select(s => s.Id).ToList();
            var stationViews = new StationView[stations.Count];
            var trayViews = new TrayView[kitchen.Counter.Trays.Count];

            if (dishes.Contains("cola")) Place("cola", 250, ("cola", "Cola"));
            if (stations.Contains("fryer"))
            {
                var fries = dishes.Contains("fries");
                Station("fryer", 340, fries ? ("fries", "Potato") : ("onion", "Onion"));
                if (fries) Hint(Place("fries", 232, null), !dishes.Contains("onionrings"));
                if (dishes.Contains("onionrings")) Place("onionrings", 250, fries ? ("onion", "Onion") : ((string, string)?)null);
            }
            if (dishes.Contains("burger")) Place("burger", 280, ("bun", "Bun"));
            if (dishes.Contains("hotdog")) Place("hotdog", 280, ("roll", "Roll"));
            if (dishes.Contains("taco")) Place("taco", 280, ("shell", "Shell"));
            if (stations.Contains("grill-1")) Grills();
            if (stations.Contains("oven"))
            {
                Station("oven", 340, ("pizza", "Pizza"));
                Place("pizza", 250, null);
            }
            if (dishes.Contains("smoothie"))
            {
                Station("blender", 300, ("fruit", "Fruit"));
                Place("smoothie", 232, null);
            }

            var width = _left - Gap;
            var scale = Mathf.Min(1, (root.rect.width - 2 * Margin) / width);
            foreach (var row in new[] { _panels, _pantry })
            {
                row.localScale = new Vector3(scale, scale, 1);
                row.anchoredPosition = new Vector2(-width / 2 * scale, row.anchoredPosition.y);
            }
            _stations.AddRange(stationViews);
            _trays.AddRange(trayViews);
            Remember(kitchen);

            float Panel(string sprite, float panelWidth)
            {
                var x = _left + panelWidth / 2;
                _ui.Picture(_panels, sprite, x, 0, panelWidth, PanelHeight);
                _left += panelWidth + Gap;
                return x;
            }

            float Place(string dish, float panelWidth, (string item, string name)? crate)
            {
                var x = Panel("panel_wood", panelWidth);
                var y = 64f;
                for (var i = 0; i < trayViews.Length; i++)
                {
                    if (kitchen.Counter.Trays[i].Dish.Id != dish) continue;
                    var index = i;
                    trayViews[i] = new TrayView(_ui, _panels, dish, x, y, () => _onTray(index));
                    y -= 142;
                }
                if (crate.HasValue) Crate(crate.Value.item, crate.Value.name, x);
                return x;
            }

            void Station(string id, float panelWidth, (string item, string name) crate)
            {
                var x = Panel("panel_steel", panelWidth);
                var index = stations.IndexOf(id);
                stationViews[index] = new StationView(_ui, _panels, id, x, () => _onStation(index));
                Crate(crate.item, crate.name, x);
            }

            void Hint(float x, bool show)
            {
                if (show) ui.Label(_pantry, "Tap finished food to serve it", x, 0, 230, 120, 34, new Color(1f, 0.95f, 0.82f), outlined: true);
            }

            void Grills()
            {
                var x = Panel("panel_steel", 692);
                foreach (var (id, offset) in new[] { ("grill-1", -170f), ("grill-2", 170f) })
                {
                    var index = stations.IndexOf(id);
                    stationViews[index] = new StationView(_ui, _panels, "grill", x + offset, () => _onStation(index));
                }
                var meats = new[] { ("burger", "patty", "Patty"), ("hotdog", "sausage", "Sausage"), ("taco", "chicken", "Chicken") }.Where(m => dishes.Contains(m.Item1)).ToList();
                var step = meats.Count == 3 ? 236 : 340;
                for (var i = 0; i < meats.Count; i++) Crate(meats[i].Item2, meats[i].Item3, x + (i - (meats.Count - 1) / 2f) * step);
            }
        }

        /// <summary>Dishes that left the counter since the last call, and where they were, for the kitchen to send flying.</summary>
        public List<(string dish, Vector2 at)> TakeServed()
        {
            var served = new List<(string, Vector2)>(_served);
            _served.Clear();
            return served;
        }

        public void Show(Kitchen kitchen, Customer?[] seats, float deltaSeconds)
        {
            Animate(kitchen);
            for (var i = 0; i < _stations.Count; i++) _stations[i].Show(kitchen.Stations[i], deltaSeconds);
            for (var i = 0; i < _trays.Count; i++)
            {
                var tray = kitchen.Counter.Trays[i];
                _trays[i].Show(tray, seats.Any(c => c != null && c.Wants(tray.Dish)), deltaSeconds);
            }
        }

        /// <summary>Where something is, measured from the middle of the screen.</summary>
        public Vector2 PositionOf(string name)
        {
            var found = _panels.Find(name);
            if (found == null) found = _pantry.Find(name);
            return _root.InverseTransformPoint(found.position);
        }

        public void Remove()
        {
            foreach (var row in new[] { _panels, _pantry })
            {
                row.gameObject.SetActive(false);
                UnityEngine.Object.Destroy(row.gameObject);
            }
        }

        /// <summary>Compares the kitchen with how it was, and sends food flying to show what moved where.</summary>
        private void Animate(Kitchen kitchen)
        {
            var emptied = new List<int>(); // stations whose ready food left this frame
            for (var i = 0; i < _stations.Count; i++)
            {
                var station = kitchen.Stations[i];
                var was = _lastStates[i];
                if (was == StationState.Empty && station.State == StationState.Cooking && _crates.TryGetValue(station.Item!, out var crate))
                {
                    _stations[i].Hold(0.25f);
                    _fx.Fly(station.Item + "_raw", _fx.Local(crate), _fx.Local(_stations[i].Food), 120, 0.25f, 110);
                }
                else if (was == StationState.Ready && station.State != StationState.Ready) emptied.Add(i);
                else if (was == StationState.Burnt && station.State == StationState.Empty)
                {
                    var at = _fx.Local(_stations[i].Food);
                    _fx.Fly(_lastItems[i] + "_burnt", at, at + new Vector2(0, -420), 130, 0.45f, 120, 0.3f);
                    _fx.Burst("puff", at, 4, 90, 300, 0.5f, 0);
                }
            }

            for (var k = 0; k < _trays.Count; k++)
            {
                var tray = kitchen.Counter.Trays[k];
                if (_lastFinished[k] && tray.Items.Count == 0) _served.Add((tray.Dish.Id, _fx.Local(_trays[k].Food)));
                foreach (var item in Added(_lastTrays[k], tray.Items))
                {
                    var from = emptied.Where(i => _lastItems[i] == item).Select(i => _stations[i].Food).FirstOrDefault()
                        ?? (_crates.TryGetValue(item, out var crate) ? crate : null);
                    if (from == null) continue;
                    _trays[k].Hold(0.28f);
                    _fx.Fly(tray.Dish.Ingredients.Count == 1 ? "dish_" + tray.Dish.Id : KitchenScreen.SpriteOfPart(item), _fx.Local(from), _fx.Local(_trays[k].Food), 120, 0.28f, 90);
                }
            }
            Remember(kitchen);
        }

        private void Remember(Kitchen kitchen)
        {
            _lastStates = kitchen.Stations.Select(s => s.State).ToArray();
            _lastItems = kitchen.Stations.Select(s => s.Item).ToArray();
            _lastTrays = kitchen.Counter.Trays.Select(t => t.Items.ToList()).ToArray();
            _lastFinished = kitchen.Counter.Trays.Select(t => t.IsFinished).ToArray();
        }

        private static IEnumerable<string> Added(List<string> before, IReadOnlyList<string> now)
        {
            var left = new List<string>(before);
            foreach (var item in now)
                if (!left.Remove(item)) yield return item;
        }

        private void Crate(string item, string name, float x)
        {
            var crate = _ui.Picture(_pantry, "crate_" + item, x, 0, 234, 184);
            _crates[item] = crate.transform;
            _ui.MakeButton(crate, () => _onPantry(item));
            _ui.Label(crate.transform, name, 0, -48, 200, 54, 40, Color.white, outlined: true);
        }
    }
}
