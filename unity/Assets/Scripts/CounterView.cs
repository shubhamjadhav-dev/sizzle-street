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
        private readonly Transform _root;
        private readonly RectTransform _panels, _pantry;
        private readonly List<StationView> _stations = new List<StationView>();
        private readonly List<TrayView> _trays = new List<TrayView>();
        private readonly Action<int> _onStation, _onTray;
        private readonly Action<string> _onPantry;
        private float _left;

        public CounterView(Ui ui, RectTransform root, Kitchen kitchen, Action<int> onStation, Action<string> onPantry, Action<int> onTray)
        {
            _ui = ui;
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
            if (dishes.Contains("fries"))
            {
                Station("fryer", 340, ("fries", "Potato"));
                var x = Place("fries", 232, null);
                ui.Label(_pantry, "Tap finished food to serve it", x, 0, 230, 120, 34, new Color(1f, 0.95f, 0.82f), outlined: true);
            }
            if (dishes.Contains("burger")) Place("burger", 280, ("bun", "Bun"));
            if (dishes.Contains("hotdog")) Place("hotdog", 280, ("roll", "Roll"));
            if (stations.Contains("grill-1")) Grills(dishes.Contains("burger"), dishes.Contains("hotdog"));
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

            void Grills(bool patties, bool sausages)
            {
                var x = Panel("panel_steel", 692);
                foreach (var (id, offset) in new[] { ("grill-1", -170f), ("grill-2", 170f) })
                {
                    var index = stations.IndexOf(id);
                    stationViews[index] = new StationView(_ui, _panels, "grill", x + offset, () => _onStation(index));
                }
                if (patties) Crate("patty", "Patty", sausages ? x - 170 : x);
                if (sausages) Crate("sausage", "Sausage", patties ? x + 170 : x);
            }
        }

        public void Show(Kitchen kitchen, Customer?[] seats, float deltaSeconds)
        {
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

        private void Crate(string item, string name, float x)
        {
            var crate = _ui.Picture(_pantry, "crate_" + item, x, 0, 234, 184);
            _ui.MakeButton(crate, () => _onPantry(item));
            _ui.Label(crate.transform, name, 0, -48, 200, 54, 40, Color.white, outlined: true);
        }
    }
}
