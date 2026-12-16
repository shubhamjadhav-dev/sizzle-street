#nullable enable
using System;
using System.Collections.Generic;
using SizzleStreet.Core;
using UnityEngine;
using UnityEngine.UI;

namespace SizzleStreet.Game
{
    /// <summary>One place at the counter: the customer, a card with every dish they ordered, and their patience.</summary>
    internal sealed class SeatView
    {
        private const int LookCount = 6;
        private const float RowHeight = 104;

        private static readonly Color Red = new Color(0.89f, 0.25f, 0.23f);
        private static readonly Color Amber = new Color(1f, 0.76f, 0.18f);
        private static readonly Color Green = new Color(0.35f, 0.76f, 0.33f);

        private readonly Ui _ui;
        private readonly RectTransform _root, _card, _barBack;
        private readonly Image _person, _bar;
        private readonly List<Image> _dishes = new List<Image>();
        private readonly List<GameObject> _ticks = new List<GameObject>();
        private Customer? _shown;
        private int _look;
        private float _age, _barHeight;

        public SeatView(Ui ui, Transform parent, float x, Action onTap)
        {
            _ui = ui;
            _root = ui.Group(parent, "Seat", x, 205, 600, 430);
            var hit = _root.gameObject.AddComponent<Image>();
            hit.color = Color.clear;
            ui.MakeButton(hit, onTap);
            _person = ui.Picture(_root, "customer0_happy", -110, -215, 367, 420);
            _person.rectTransform.pivot = new Vector2(0.5f, 0f); // grow upwards from behind the counter
            _card = ui.Picture(_root, "panel_order", 165, 20, 230, 180).rectTransform;
            ui.Picture(_card, "tail", -132, -10, 50, 58);
            _barBack = ui.Pill(_card, "BarBack", -76, 0, 30, 100, Ui.Ink).rectTransform;
            _bar = ui.Pill(_barBack, "Bar", 0, 0, 20, 90, Green);
            _bar.rectTransform.pivot = new Vector2(0.5f, 0f);
            _root.gameObject.SetActive(false);
        }

        public Vector3 Position => _root.localPosition;

        public void Show(Customer? customer, int look, float deltaSeconds)
        {
            if (customer != _shown)
            {
                _shown = customer;
                _look = look % LookCount;
                _age = 0;
                _root.gameObject.SetActive(customer != null);
                if (customer != null) ShowOrder(customer);
            }
            if (customer == null) return;

            _age += deltaSeconds;
            var pop = Mathf.SmoothStep(0.6f, 1f, _age / 0.25f);
            _person.transform.localScale = new Vector3(pop, pop, 1);

            for (var i = 0; i < _dishes.Count; i++)
            {
                _ticks[i].SetActive(customer.IsDelivered(i));
                _dishes[i].color = new Color(1, 1, 1, customer.IsDelivered(i) ? 0.3f : 1);
            }

            var ratio = (float)customer.PatienceRatio;
            var mood = ratio > 0.6f ? "happy" : ratio > 0.3f ? "neutral" : "angry";
            _person.sprite = _ui.Art.Get("customer" + _look + "_" + mood);
            _bar.rectTransform.sizeDelta = new Vector2(20, _barHeight * ratio);
            _bar.color = ratio > 0.5f ? Color.Lerp(Amber, Green, (ratio - 0.5f) * 2) : Color.Lerp(Red, Amber, ratio * 2);
        }

        private void ShowOrder(Customer customer)
        {
            foreach (var dish in _dishes) UnityEngine.Object.Destroy(dish.gameObject);
            _dishes.Clear();
            _ticks.Clear();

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
            }
        }
    }
}
