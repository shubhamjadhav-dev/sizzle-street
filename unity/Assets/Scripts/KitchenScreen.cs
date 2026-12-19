#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using SizzleStreet.Core;
using UnityEngine;
using UnityEngine.UI;

namespace SizzleStreet.Game
{
    /// <summary>A shift in the kitchen: customers, the counter and the bar along the top. Draws state and animates it, decides nothing.</summary>
    internal sealed class KitchenScreen
    {
        private static readonly Color Gold = new Color(1f, 0.85f, 0.3f);

        private readonly Ui _ui;
        private readonly Fx _fx;
        private readonly GameObject _root, _comboRoot;
        private readonly SeatView[] _seats;
        private readonly RectTransform _counterRoot, _effects;
        private readonly Transform _timePanel, _coinPanel, _coinIcon;
        private readonly Action<int> _onStation, _onTray;
        private readonly Action<string> _onPantry;
        private readonly Text _time, _coins, _combo;
        private readonly ChefBar _chef;
        private readonly GoalBar _goalBar;
        private readonly GameObject _cookies;
        private readonly Customer?[] _watched;
        private readonly bool[][] _delivered;
        private CounterView? _counter;
        private IReadOnlyList<ShiftGoal> _goals = Array.Empty<ShiftGoal>();
        private float _shownCoins;
        private int _lastCombo, _lastSecond;

        public KitchenScreen(Ui ui, Transform parent, Action<int> onSeat, Action<int> onStation, Action<string> onPantry, Action<int> onTray, Action onCookies)
        {
            _ui = ui;
            _onStation = onStation;
            _onPantry = onPantry;
            _onTray = onTray;
            _root = ui.Fill(parent, "Kitchen").gameObject;
            var root = _root.transform;
            _effects = ui.Fill(root, "Effects");
            _fx = new Fx(ui, _effects);

            _seats = new[] { -620f, 0f, 620f }.Select((x, i) => new SeatView(ui, _fx, root, x, () => onSeat(i))).ToArray();
            _watched = new Customer?[_seats.Length];
            _delivered = new bool[_seats.Length][];
            _counterRoot = ui.Fill(root, "CounterRoot");

            var hud = ui.Group(root, "Hud", 0, -62, 1840, 96);
            hud.anchorMin = hud.anchorMax = new Vector2(0.5f, 1f);
            _timePanel = ui.Picture(hud, "panel", -770, 0, 280, 96).transform;
            ui.Picture(_timePanel, "clock", -82, 2, 66, 66);
            _time = ui.Label(_timePanel, "", 34, 0, 150, 70, 50, Ui.Ink);
            _coinPanel = ui.Picture(hud, "panel", -460, 0, 300, 96).transform;
            _coinIcon = ui.Picture(_coinPanel, "coin", -92, 2, 66, 66).transform;
            _coins = ui.Label(_coinPanel, "", 34, 0, 170, 70, 50, Ui.Ink);
            var comboPanel = ui.Picture(hud, "panel", -130, 0, 300, 96).transform;
            _comboRoot = comboPanel.gameObject;
            ui.Picture(comboPanel, "flame", -92, 2, 66, 66);
            _combo = ui.Label(comboPanel, "", 34, 0, 180, 70, 42, Ui.Ink);
            _goalBar = new GoalBar(ui, _fx, hud, 214);
            _chef = new ChefBar(ui, hud, 605, 0, 290);
            var cookies = ui.Picture(hud, "btn_orange", 850, -4, 136, 124);
            cookies.name = "Cookies";
            ui.MakeButton(cookies, onCookies);
            ui.Picture(cookies.transform, "boost_cookies", 0, 6, 100, 100);
            _cookies = cookies.gameObject;

            _effects.SetAsLastSibling(); // flying things are drawn above everything else
        }

        public static string SpriteOfPart(string item) => item == "bun" || item == "roll" || item == "shell" ? item : item + "_cooked";

        public void SetVisible(bool visible) => _root.SetActive(visible);

        /// <summary>Draws the counter for this kitchen. Call it at the start of every shift.</summary>
        /// <param name="goals">Empty in the practice round.</param>
        public void Build(Kitchen kitchen, IReadOnlyList<ShiftGoal> goals)
        {
            _goals = goals;
            _goalBar.Begin(goals);
            _counter?.Remove();
            _counter = new CounterView(_ui, _fx, _counterRoot, kitchen, _onStation, _onPantry, _onTray);
            for (var i = 0; i < _watched.Length; i++) _watched[i] = null;
            foreach (Transform effect in _effects) UnityEngine.Object.Destroy(effect.gameObject);
            _shownCoins = 0;
            _lastCombo = 0;
            _lastSecond = int.MaxValue;
        }

        /// <param name="xp">Experience before this shift.</param>
        public void Show(Shift shift, int xp, Customer?[] seats, int[] looks, Kitchen kitchen, float deltaSeconds)
        {
            _counter?.Show(kitchen, seats, deltaSeconds);
            SendServedFood(seats);
            for (var i = 0; i < _seats.Length; i++) _seats[i].Show(seats[i], looks[i], deltaSeconds);

            var second = Mathf.CeilToInt((float)shift.TimeRemaining);
            _time.text = second + "s";
            _time.color = shift.TimeRemaining < 10 ? new Color(0.85f, 0.2f, 0.18f) : Ui.Ink;
            if (second < _lastSecond && second <= 10 && second > 0) Fx.Punch(_timePanel, 0.18f);
            _lastSecond = second;

            // The number counts up as the coins land, instead of jumping.
            _shownCoins = Mathf.MoveTowards(_shownCoins, shift.EarnedCoins, Mathf.Max(25, (shift.EarnedCoins - _shownCoins) * 3) * deltaSeconds);
            _coins.text = Mathf.FloorToInt(_shownCoins).ToString();
            _chef.Show(xp + shift.EarnedXp);

            _goalBar.Show(_goals, shift, kitchen);
            _cookies.SetActive(shift.CookiePlates > 0);

            _comboRoot.SetActive(shift.Combo > 1);
            _combo.text = "x" + shift.Combo;
            if (shift.Combo > _lastCombo && shift.Combo > 1)
            {
                Fx.Punch(_comboRoot.transform, 0.35f);
                _fx.Text("Combo x" + shift.Combo + "!", new Vector2(0, 60), 76, new Color(1f, 0.62f, 0.18f), 0.3f);
            }
            _lastCombo = shift.Combo;
        }

        /// <summary>Where the tutorial hand points, measured from the middle of the screen.</summary>
        public Vector2 PositionOf(string name) => _counter!.PositionOf(name);

        /// <summary>Cookies fly to everyone who is waiting.</summary>
        public void OfferCookies(Customer?[] seats)
        {
            for (var i = 0; i < _seats.Length; i++)
            {
                if (seats[i] == null) continue;
                var at = (Vector2)_seats[i].Position + new Vector2(-110, 40);
                _fx.Fly("boost_cookies", _fx.Local(_cookies.transform), at, 130, 0.5f, 100, 0.8f, i * 0.08f, () => _fx.Burst("heart", at, 5, 52));
            }
        }

        /// <summary>The customer pays: "+15" pops up and coins fly to the coins at the top.</summary>
        public void Celebrate(int seat, int coins)
        {
            var from = (Vector2)_seats[seat].Position + new Vector2(160, -40);
            _fx.Text("+" + coins, from + new Vector2(0, 60), 84, Gold, 0.35f);
            var target = _fx.Local(_coinIcon);
            var count = Mathf.Clamp(coins / 4, 3, 7);
            for (var i = 0; i < count; i++)
            {
                var start = from + new Vector2(UnityEngine.Random.Range(-60f, 60f), UnityEngine.Random.Range(-30f, 30f));
                _fx.Fly("coin", start, target, 64, 0.55f, 160, 0.8f, 0.35f + i * 0.06f, () => Fx.Punch(_coinPanel, 0.12f));
            }
        }

        /// <summary>Food that left the counter flies to the customer who got it; the dish is ticked off when it lands.</summary>
        private void SendServedFood(Customer?[] seats)
        {
            var served = _counter?.TakeServed();
            for (var s = 0; s < _seats.Length; s++)
            {
                var customer = _watched[s];
                if (customer != null && _delivered[s] != null)
                {
                    for (var k = 0; k < customer.Order.Count; k++)
                    {
                        if (_delivered[s][k] || !customer.IsDelivered(k)) continue;
                        _delivered[s][k] = true;
                        var from = served?.FirstOrDefault(p => p.dish == customer.Order[k].Id);
                        if (from?.dish == null) continue; // nothing seen leaving: the seat ticks it off by itself
                        served!.Remove(from.Value);
                        var (seat, index, guest) = (_seats[s], k, customer);
                        _fx.Fly("dish_" + from.Value.dish, from.Value.at, _fx.Local(seat.DishSlot(k)), 150, 0.4f, 140, 0.75f, 0, () => seat.Arrived(guest, index));
                    }
                }
                if (seats[s] != null && seats[s] != customer)
                {
                    _watched[s] = seats[s];
                    _delivered[s] = Enumerable.Range(0, seats[s]!.Order.Count).Select(seats[s]!.IsDelivered).ToArray();
                }
            }
        }
    }
}
