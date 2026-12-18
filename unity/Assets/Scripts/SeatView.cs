#nullable enable
using System;
using System.Collections.Generic;
using SizzleStreet.Core;
using UnityEngine;
using UnityEngine.UI;

namespace SizzleStreet.Game
{
    /// <summary>
    /// One place at the counter: the customer, a card with every dish they ordered, and their patience.
    /// Customers rise into view, blink and breathe, get cross when they wait too long, and leave happy or in a huff.
    /// </summary>
    internal sealed class SeatView
    {
        private const int LookCount = 6;
        private const float RowHeight = 104;
        private const float EnterSeconds = 0.5f, LeaveSeconds = 0.9f, LeaveAfter = 0.45f;

        private static readonly Color Red = new Color(0.89f, 0.25f, 0.23f);
        private static readonly Color Amber = new Color(1f, 0.76f, 0.18f);
        private static readonly Color Green = new Color(0.35f, 0.76f, 0.33f);

        private readonly Ui _ui;
        private readonly Fx _fx;
        private readonly RectTransform _root, _card, _barBack, _body;
        private readonly Image _person, _bar, _anger;
        private readonly CanvasGroup _group;
        private readonly List<Image> _dishes = new List<Image>();
        private readonly List<GameObject> _ticks = new List<GameObject>();
        private readonly List<bool> _arrived = new List<bool>();
        private Customer? _shown, _leaving;
        private int _look;
        private float _age, _barHeight, _leaveAge, _nextBlink, _blink;

        public SeatView(Ui ui, Fx fx, Transform parent, float x, Action onTap)
        {
            _ui = ui;
            _fx = fx;
            _root = ui.Group(parent, "Seat", x, 205, 600, 430);
            var hit = _root.gameObject.AddComponent<Image>();
            hit.color = Color.clear;
            ui.MakeButton(hit, onTap);
            _group = _root.gameObject.AddComponent<CanvasGroup>();
            _body = ui.Group(_root, "Body", -110, -215, 367, 420);
            _body.pivot = new Vector2(0.5f, 0f); // grows upwards from behind the counter
            _person = ui.Picture(_body, "customer0_happy", 0, 0, 367, 420);
            _anger = ui.Picture(_body, "anger", 120, 170, 84, 84);
            _card = ui.Picture(_root, "panel_order", 165, 20, 230, 180).rectTransform;
            ui.Picture(_card, "tail", -132, -10, 50, 58);
            _barBack = ui.Pill(_card, "BarBack", -76, 0, 30, 100, Ui.Ink).rectTransform;
            _bar = ui.Pill(_barBack, "Bar", 0, 0, 20, 90, Green);
            _bar.rectTransform.pivot = new Vector2(0.5f, 0f);
            _root.gameObject.SetActive(false);
        }

        public Vector3 Position => _root.localPosition;

        /// <summary>Where the picture of a dish on the order card is, for food flying to it.</summary>
        public Transform DishSlot(int index) => index < _dishes.Count ? _dishes[index].transform : _card;

        /// <summary>A dish reached the customer: tick it off with a little bounce.</summary>
        public void Arrived(Customer customer, int index)
        {
            var current = _leaving ?? _shown;
            if (customer != current || index >= _arrived.Count || _arrived[index]) return;
            _arrived[index] = true;
            Fx.Punch(_ticks[index].transform, 0.6f);
            _fx.Burst("sparkle", _fx.Local(_dishes[index].transform), 5, 46, 420, 0.5f, -300);
        }

        public void Show(Customer? customer, int look, float deltaSeconds)
        {
            if (customer != _shown) Change(customer, look);
            if (_leaving != null)
            {
                Leave(deltaSeconds);
                return;
            }
            if (customer == null) return;

            _age += deltaSeconds;
            var ratio = (float)customer.PatienceRatio;

            // Rise into view with a little overshoot, then breathe.
            var rise = Mathf.Clamp01(_age / EnterSeconds);
            var lift = (1 - BackOut(rise)) * -260;
            var breathe = 1 + 0.015f * Mathf.Sin(_age * 2.4f);
            var shake = ratio < 0.15f ? 5 * Mathf.Sin(_age * 55) : 0;
            _body.anchoredPosition = new Vector2(-110 + shake, -215 + lift);
            _body.localScale = new Vector3(1, breathe, 1);
            var card = BackOut(Mathf.Clamp01((_age - 0.2f) / 0.35f));
            _card.localScale = new Vector3(card, card, 1);

            ShowDishes(customer);
            var mood = ratio > 0.6f ? "happy" : ratio > 0.3f ? "neutral" : "angry";
            _person.sprite = _ui.Art.Get("customer" + _look + "_" + mood + (Blinking(deltaSeconds) && mood != "angry" ? "_blink" : ""));
            _anger.gameObject.SetActive(ratio < 0.3f);
            var throb = 1 + 0.15f * Mathf.Abs(Mathf.Sin(_age * 6));
            _anger.transform.localScale = new Vector3(throb, throb, 1);

            _bar.rectTransform.sizeDelta = new Vector2(20, _barHeight * ratio);
            _bar.color = ratio > 0.5f ? Color.Lerp(Amber, Green, (ratio - 0.5f) * 2) : Color.Lerp(Red, Amber, ratio * 2);
        }

        private void Change(Customer? customer, int look)
        {
            // The old customer is done: let them leave first, unless someone new needs the place right away.
            if (_shown != null && (_shown.IsServed || _shown.HasLeft) && customer == null)
            {
                _leaving = _shown;
                _leaveAge = 0;
                _shown = null;
                return;
            }
            _leaving = null;
            _shown = customer;
            _root.gameObject.SetActive(customer != null);
            if (customer == null) return;
            _look = look % LookCount;
            _age = 0;
            _nextBlink = 1.5f + UnityEngine.Random.value * 2;
            _group.alpha = 1;
            _body.localRotation = Quaternion.identity;
            ShowOrder(customer);
        }

        private void Leave(float deltaSeconds)
        {
            var customer = _leaving!;
            var happy = customer.IsServed;
            var before = _leaveAge;
            _leaveAge += deltaSeconds;
            ShowDishes(customer);
            _anger.gameObject.SetActive(!happy);
            _person.sprite = _ui.Art.Get("customer" + _look + "_" + (happy ? "love" : "angry"));
            if (before < LeaveAfter && _leaveAge >= LeaveAfter)
            {
                for (var i = 0; i < _arrived.Count; i++) _arrived[i] |= customer.IsDelivered(i);
                var head = _fx.Local(_person.transform) + new Vector2(0, 120);
                if (happy) _fx.Burst("heart", head, 4, 70, 380, 0.9f, -150);
                else _fx.Burst("puff", head + new Vector2(0, -160), 5, 110, 260, 0.7f, 0);
            }
            var t = Mathf.Clamp01((_leaveAge - LeaveAfter) / (LeaveSeconds - LeaveAfter));
            var y = happy ? 60 * Mathf.Sin(Mathf.Min(_leaveAge, LeaveAfter) / LeaveAfter * Mathf.PI) - 300 * t * t : -300 * t;
            var x = happy ? 0 : 8 * Mathf.Sin(_leaveAge * 50) * (1 - t);
            _body.anchoredPosition = new Vector2(-110 + x, -215 + y);
            _group.alpha = 1 - t;
            if (t < 1) return;
            _leaving = null;
            _root.gameObject.SetActive(false);
        }

        private bool Blinking(float deltaSeconds)
        {
            _nextBlink -= deltaSeconds;
            if (_nextBlink <= 0)
            {
                _blink = 0.13f;
                _nextBlink = 2.2f + UnityEngine.Random.value * 2.5f;
            }
            _blink -= deltaSeconds;
            return _blink > 0;
        }

        private void ShowDishes(Customer customer)
        {
            for (var i = 0; i < _dishes.Count; i++)
            {
                // A dish served while no food was seen flying (the tutorial, or a very fast tap) still gets ticked.
                if (customer.IsDelivered(i) && !_arrived[i] && LateTick(i)) _arrived[i] = true;
                _ticks[i].SetActive(_arrived[i]);
                _dishes[i].color = new Color(1, 1, 1, _arrived[i] ? 0.3f : 1);
            }
        }

        private readonly Dictionary<int, float> _waiting = new Dictionary<int, float>();

        /// <summary>True when a delivered dish has waited too long for its flying picture.</summary>
        private bool LateTick(int index)
        {
            _waiting.TryGetValue(index, out var since);
            _waiting[index] = since + Time.deltaTime;
            return since > 0.8f;
        }

        private void ShowOrder(Customer customer)
        {
            foreach (var dish in _dishes) UnityEngine.Object.Destroy(dish.gameObject);
            _dishes.Clear();
            _ticks.Clear();
            _arrived.Clear();
            _waiting.Clear();

            var count = customer.Order.Count;
            var height = 50 + RowHeight * Mathf.Max(count, 1.3f);
            _card.sizeDelta = new Vector2(230, height);
            _barHeight = height - 60;
            _barBack.sizeDelta = new Vector2(30, _barHeight + 10);
            _bar.rectTransform.anchoredPosition = new Vector2(0, -_barHeight / 2);
            for (var i = 0; i < count; i++)
            {
                var dish = _ui.Picture(_card, "dish_" + customer.Order[i].Id, 22, ((count - 1) / 2f - i) * RowHeight, 116, 116);
                _dishes.Add(dish);
                _ticks.Add(_ui.Picture(dish.transform, "tick", 34, -22, 58, 58).gameObject);
                _arrived.Add(customer.IsDelivered(i));
            }
        }

        /// <summary>Eases in with a small overshoot, like something springing into place.</summary>
        private static float BackOut(float t)
        {
            const float s = 1.7f;
            t -= 1;
            return t * t * ((s + 1) * t + s) + 1;
        }
    }
}
