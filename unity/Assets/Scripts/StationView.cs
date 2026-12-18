#nullable enable
using System;
using SizzleStreet.Core;
using UnityEngine;
using UnityEngine.UI;

namespace SizzleStreet.Game
{
    /// <summary>A grill, fryer or blender: shows the food changing from raw to cooked to burnt.</summary>
    internal sealed class StationView
    {
        private const float BarWidth = 220;

        private readonly Ui _ui;
        private readonly Image _food, _steam, _smoke, _bar;
        private readonly GameObject _barRoot;
        private readonly Text _status;
        private readonly bool _hot;
        private float _time;

        public StationView(Ui ui, Transform parent, string sprite, float x, Action onTap)
        {
            _ui = ui;
            _hot = sprite != "blender";
            var foodY = sprite == "fryer" ? 64 : sprite == "grill" ? 40 : 34;
            var foodSize = _hot ? 160 : 118; // fits inside the jar
            var root = ui.Picture(parent, sprite, x, 0, 336, 252);
            ui.MakeButton(root, onTap);
            _food = ui.Picture(root.transform, "patty_raw", 0, foodY, foodSize, foodSize);
            _steam = ui.Picture(root.transform, "steam", 0, foodY + 60, 110, 110);
            _smoke = ui.Picture(root.transform, "smoke", 0, foodY + 60, 170, 136);
            var back = ui.Pill(root.transform, "BarBack", 0, -112, BarWidth + 10, 30, Ui.Ink);
            _barRoot = back.gameObject;
            _bar = ui.Pill(back.transform, "Bar", -BarWidth / 2, 0, BarWidth, 20, new Color(1f, 0.62f, 0.18f));
            _bar.rectTransform.pivot = new Vector2(0, 0.5f);
            _status = ui.Label(root.transform, "", 0, -108, 340, 60, 42, Color.white, outlined: true);
        }

        public void Show(CookingStation station, float deltaSeconds)
        {
            _time += deltaSeconds;
            var state = station.State;
            var wave = Mathf.Sin(_time * 7f);

            _food.gameObject.SetActive(state != StationState.Empty);
            if (station.Item != null)
            {
                var stage = state == StationState.Cooking ? "raw" : state == StationState.Ready ? "cooked" : "burnt";
                _food.sprite = _ui.Art.Get(station.Item + "_" + stage);
            }
            var foodScale = state == StationState.Ready ? 1.08f + 0.08f * wave : 1f;
            _food.transform.localScale = new Vector3(foodScale, foodScale, 1);
            var shake = !_hot && state == StationState.Cooking ? 4 * Mathf.Sin(_time * 60) : 0;
            _food.rectTransform.anchoredPosition = new Vector2(shake, _food.rectTransform.anchoredPosition.y);

            _steam.gameObject.SetActive(_hot && (state == StationState.Cooking || state == StationState.Ready));
            _steam.color = new Color(1, 1, 1, 0.55f + 0.25f * wave);
            _smoke.gameObject.SetActive(state == StationState.Burnt);

            _barRoot.SetActive(state == StationState.Cooking);
            _bar.rectTransform.sizeDelta = new Vector2(BarWidth * (float)station.Progress, 20);

            _status.text = state == StationState.Ready ? "READY!" : state == StationState.Burnt ? "BURNT! Tap to bin" : "";
            _status.color = state == StationState.Ready ? new Color(0.72f, 1f, 0.55f) : new Color(1f, 0.6f, 0.5f);
        }
    }
}
