#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using SizzleStreet.Core;
using UnityEngine;
using UnityEngine.UI;

namespace SizzleStreet.Game
{
    /// <summary>
    /// One deep counter seen from above: machines built into it, a mat with a plate for every dish in the middle,
    /// and a tray for every ingredient in front. It shows only what the menu needs, and gets smaller when the screen is full.
    /// </summary>
    internal sealed class CounterView
    {
        private const float Back = -10, MachineY = -190, Edge = -560, CrateY = -450, Gap = 14, Margin = 52;
        private const float MatEdge = 24, RowStep = 102, NarrowPlace = 150, WidePlace = 270, DrinkWidth = 250, NarrowCrate = 170, WideCrate = 258;
        private const float CrateShape = 0.655f; // height of a tray compared with its width

        /// <summary>The ingredients and the dish each one is for, in the order the trays are in.</summary>
        private static readonly (string item, string dish)[] Ingredients =
        {
            ("fries", "fries"), ("onion", "onionrings"), ("bun", "burger"), ("roll", "hotdog"), ("shell", "taco"),
            ("patty", "burger"), ("sausage", "hotdog"), ("chicken", "taco"), ("pizza", "pizza"), ("fruit", "smoothie"),
        };

        /// <summary>The order of the dishes on the mat: each one close to the machine that makes it. Drinks wait at their own machine instead.</summary>
        private static readonly string[] DishOrder = { "fries", "onionrings", "burger", "hotdog", "taco", "pizza" };

        private readonly Ui _ui;
        private readonly Fx _fx;
        private readonly Dictionary<string, Transform> _crates = new Dictionary<string, Transform>();
        private readonly List<(string dish, Vector2 at)> _served = new List<(string, Vector2)>();
        private StationState[] _lastStates = Array.Empty<StationState>();
        private string?[] _lastItems = Array.Empty<string?>();
        private List<string>[] _lastTrays = Array.Empty<List<string>>();
        private bool[] _lastFinished = Array.Empty<bool>();
        private readonly Transform _root;
        private readonly RectTransform _back, _panels, _pantry;
        private readonly List<StationView> _stations = new List<StationView>();
        private readonly List<TrayView> _trays = new List<TrayView>();
        private readonly Action<int> _onStation, _onTray;
        private readonly Action<string> _onPantry;
        private Transform? _machine; // the cola machine

        public CounterView(Ui ui, Fx fx, RectTransform root, Kitchen kitchen, Action<int> onStation, Action<string> onPantry, Action<int> onTray)
        {
            _ui = ui;
            _fx = fx;
            _root = root;
            _onStation = onStation;
            _onPantry = onPantry;
            _onTray = onTray;

            // Tall screens have room to spare, so the rows move apart a little.
            var extra = Mathf.Max(0, (root.rect.height - 1080) / 2);
            var edge = Edge - extra * 0.5f;
            var bottom = -root.rect.height / 2 - 120; // past the bottom of the screen
            var wide = root.rect.width + 600;
            _back = ui.Group(root, "Back", 0, 0, 0, 0);
            ui.Picture(_back, "counter_front", 0, (edge + bottom) / 2, wide, edge - bottom).preserveAspect = false;
            ui.Picture(_back, "counter_top", 0, (Back + edge) / 2, wide, Back - edge).preserveAspect = false;
            _panels = ui.Group(root, "Counter", 0, MachineY - extra * 0.25f, 0, 0);
            _pantry = ui.Group(root, "Pantry", 0, CrateY - extra * 0.5f, 0, 0);

            var dishes = DishOrder.Where(id => kitchen.Menu.Any(d => d.Id == id)).ToList();
            var crates = Ingredients.Where(i => kitchen.Menu.Any(d => d.Id == i.dish)).Select(i => i.item).ToList();
            var stations = kitchen.Stations.Select(s => s.Id).ToList();
            var machines = new[] { "fryer", "grill-1", "grill-2", "oven", "blender" }.Where(stations.Contains).ToList();

            var cola = kitchen.Menu.Any(d => d.Id == "cola");

            // The machines have a fixed size; the mat takes what is left.
            var room = root.rect.width - 2 * Margin;
            var taken = machines.Sum(WidthOf) + Gap * machines.Count(id => id != "grill-2") + (cola ? DrinkWidth + Gap : 0) + (dishes.Count > 0 ? 2 * MatEdge : -Gap);
            var place = Mathf.Clamp((room - taken) / Mathf.Max(1, dishes.Count), NarrowPlace, WidePlace);
            var width = Mathf.Max(taken + place * dishes.Count, crates.Count * NarrowCrate + 2 * MatEdge);
            var scale = Mathf.Min(1, room / width);
            _panels.localScale = _pantry.localScale = new Vector3(scale, scale, 1);

            var stationViews = new StationView[stations.Count];
            var trayViews = new TrayView[kitchen.Counter.Trays.Count];
            var left = -(taken + place * dishes.Count) / 2;
            if (cola) ColaMachine();
            if (machines.Contains("fryer")) Machine("fryer");
            if (dishes.Count > 0) Mat();
            foreach (var id in machines.Where(id => id != "fryer")) Machine(id);
            Crates();
            Decorate();
            _stations.AddRange(stationViews);
            _trays.AddRange(trayViews);
            Remember(kitchen);

            void Machine(string id)
            {
                var index = stations.IndexOf(id);
                var machineWidth = WidthOf(id);
                if (id == "blender") _ui.Picture(_panels, "drip_tray", left + machineWidth / 2, -134, machineWidth - 10, 74);
                stationViews[index] = new StationView(_ui, _panels, KindOf(id), left + machineWidth / 2, () => _onStation(index));
                if (id == "blender") Cups("smoothie", left + machineWidth / 2, machineWidth / 3, -118, 96, 130, 0.5f, new Color(1f, 0.55f, 0.5f));
                left += machineWidth + (id == "grill-1" ? 0 : Gap); // the two halves of the grill touch
            }

            // The cups stand under the taps and are filled there.
            void ColaMachine()
            {
                _machine = _ui.Picture(_panels, "top_cola", left + DrinkWidth / 2, 0, DrinkWidth, StationView.Height).transform;
                var taps = _ui.Block(_panels, "crate_cola", left + DrinkWidth / 2, 82, DrinkWidth, 180, Color.clear);
                _crates["cola"] = taps.transform;
                _ui.MakeButton(taps, () => _onPantry("cola"));
                Cups("cola", left + DrinkWidth / 2 + 17, 61, -82, 130, 118, 0.24f, new Color(0.45f, 0.18f, 0.1f)); // the taps are right of the middle
                left += DrinkWidth + Gap;
            }

            void Cups(string drink, float centre, float step, float y, float height, float size, float tap, Color liquid)
            {
                var x = centre - step;
                for (var i = 0; i < trayViews.Length; i++)
                {
                    if (kitchen.Counter.Trays[i].Dish.Id != drink) continue;
                    var index = i;
                    trayViews[i] = new TrayView(_ui, _panels, drink, x, y, step, height, () => _onTray(FullCup(index)), size, tap, liquid);
                    x += step;
                }
            }

            // The cups are small and close together, so a tap on an empty one means the full one next to it.
            int FullCup(int index)
            {
                var trays = kitchen.Counter.Trays;
                if (trays[index].IsFinished) return index;
                for (var i = 0; i < trays.Count; i++)
                    if (trays[i].IsFinished && trays[i].Dish.Id == trays[index].Dish.Id) return i;
                return index;
            }

            void Mat()
            {
                var matWidth = place * dishes.Count + 2 * MatEdge;
                Lean.Add(_ui.Picture(_panels, "panel_mat", left + matWidth / 2, 0, matWidth, StationView.Height), left + matWidth / 2, narrow: true);
                var rows = new int[dishes.Count];
                for (var i = 0; i < trayViews.Length; i++)
                {
                    var index = i;
                    var dish = kitchen.Counter.Trays[i].Dish.Id;
                    var column = dishes.IndexOf(dish);
                    if (column < 0) continue; // a drink
                    // From back to front, so that food in front covers the plate behind it.
                    var y = RowStep * (1 - rows[column]++);
                    trayViews[i] = new TrayView(_ui, _panels, dish, Lean.At(left + MatEdge + (column + 0.5f) * place, y), y, place * 0.94f, RowStep, () => _onTray(index));
                }
                left += matWidth + Gap;
            }

            void Crates()
            {
                var step = Mathf.Min(WideCrate, (width - 2 * MatEdge) / crates.Count);
                for (var i = 0; i < crates.Count; i++)
                {
                    var item = crates[i];
                    var x = (i - (crates.Count - 1) / 2f) * step;
                    var crate = _ui.Picture(_pantry, "crate_" + item, x, 0, step - 4, (step - 4) * CrateShape);
                    _crates[item] = crate.transform;
                    _ui.MakeButton(crate, () => _onPantry(item));
                }
            }

            // A small kitchen leaves room at both ends; things that belong in a kitchen fill it.
            void Decorate()
            {
                var start = (taken + place * dishes.Count) / 2 * scale;
                var space = root.rect.width / 2 - start;
                if (space < 230) return;
                var two = space > 420;
                Prop("prop_board", -start - (two ? 130 : space / 2), 200);
                Prop("prop_sauces", start + (two ? 130 : space / 2), 200);
                if (!two) return;
                Prop("prop_towel", -start - 320, 150);
                Prop("prop_board", start + 330, 200);
            }

            void Prop(string sprite, float x, float propWidth)
            {
                var prop = _ui.Picture(_back, sprite, x, _panels.anchoredPosition.y, propWidth, 280);
                if (sprite != "prop_sauces") Lean.Add(prop, x); // things that stand upright do not lean
            }
        }

        private static float WidthOf(string station) => station == "blender" ? DrinkWidth : StationView.WidthOf(KindOf(station));

        private static string KindOf(string station) => station.StartsWith("grill") ? "grill" : station;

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
            foreach (var row in new[] { _back, _panels, _pantry })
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
                    if (item == "cola")
                    {
                        if (_machine != null) Fx.Punch(_machine, 0.05f);
                        continue; // poured into the cup, nothing flies
                    }
                    if (item == "fruit")
                    {
                        _trays[k].Hold(0.2f);
                        _fx.Fly("fruit_cooked", _fx.Local(from), _fx.Local(_trays[k].Food) + new Vector2(0, 60), 70, 0.2f, 60, 0.6f);
                        continue;
                    }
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
    }
}
