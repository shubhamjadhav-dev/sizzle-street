#nullable enable
using System;
using System.Collections.Generic;
using SizzleStreet.Core;
using UnityEngine;
using UnityEngine.UI;

namespace SizzleStreet.Game
{
    /// <summary>One place at the counter: the customer, their order bubble and their patience bar.</summary>
    internal sealed class SeatView
    {
        private const int LookCount = 4;
        private const float BarWidth = 190;

        private static readonly Color Red = new Color(0.89f, 0.25f, 0.23f);
        private static readonly Color Amber = new Color(1f, 0.76f, 0.18f);
        private static readonly Color Green = new Color(0.35f, 0.76f, 0.33f);

        private readonly Ui _ui;
        private readonly RectTransform _root;
        private readonly Image _person, _dish, _bar;
        private readonly RectTransform _ingredients;
        private readonly List<GameObject> _icons = new List<GameObject>();
        private Customer? _shown;
        private int _look;
        private float _age;

        public SeatView(Ui ui, Transform parent, float x, Action onTap)
        {
            _ui = ui;
            _root = ui.Group(parent, "Seat", x, 205, 600, 430);
            var hit = _root.gameObject.AddComponent<Image>();
            hit.color = Color.clear;
            ui.MakeButton(hit, onTap);
            _person = ui.Picture(_root, "customer0_happy", -120, -215, 376, 430);
            _person.rectTransform.pivot = new Vector2(0.5f, 0f); // grow upwards from behind the counter
            var bubble = ui.Picture(_root, "bubble", 150, 40, 288, 270).transform;
            _dish = ui.Picture(bubble, "dish_burger", 18, 42, 150, 150);
            _ingredients = ui.Group(bubble, "Ingredients", 18, -52, 200, 60);
            ui.Block(bubble, "BarBack", 18, -100, BarWidth + 8, 24, Ui.Ink);
            _bar = ui.Block(bubble, "Bar", 18 - BarWidth / 2, -100, BarWidth, 16, Green);
            _bar.rectTransform.pivot = new Vector2(0, 0.5f);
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
                if (customer != null) ShowOrder(customer.Order);
            }
            if (customer == null) return;

            _age += deltaSeconds;
            var pop = Mathf.SmoothStep(0.6f, 1f, _age / 0.25f);
            _person.transform.localScale = new Vector3(pop, pop, 1);

            var ratio = (float)customer.PatienceRatio;
            var mood = ratio > 0.6f ? "happy" : ratio > 0.3f ? "neutral" : "angry";
            _person.sprite = _ui.Art.Get("customer" + _look + "_" + mood);
            _bar.rectTransform.sizeDelta = new Vector2(BarWidth * ratio, 16);
            _bar.color = ratio > 0.5f ? Color.Lerp(Amber, Green, (ratio - 0.5f) * 2) : Color.Lerp(Red, Amber, ratio * 2);
        }

        private void ShowOrder(Recipe order)
        {
            _dish.sprite = _ui.Art.Get("dish_" + order.Id);
            foreach (var icon in _icons) UnityEngine.Object.Destroy(icon);
            _icons.Clear();
            var count = order.Ingredients.Count;
            for (var i = 0; i < count; i++)
            {
                var x = (i - (count - 1) / 2f) * 62;
                _icons.Add(_ui.Picture(_ingredients, KitchenScreen.SpriteOnPlate(order.Ingredients[i]), x, 0, 58, 58).gameObject);
            }
        }
    }
}
