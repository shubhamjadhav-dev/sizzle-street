#nullable enable
using System;
using System.Linq;
using SizzleStreet.Core;
using UnityEngine;
using UnityEngine.UI;

namespace SizzleStreet.Game
{
    /// <summary>A grill, fryer, oven or blender: shows the food changing from raw to cooked to burnt.</summary>
    internal sealed class StationView
    {
        public const float Height = 345;
        private const float FrontY = -147; // the front side, below the food

        private readonly Ui _ui;
        private readonly Image _food, _steam, _smoke, _bar, _glow, _warn;
        private readonly Image[] _sparks;
        private readonly GameObject _barRoot;
        private readonly Text _status;
        private readonly bool _hot;
        private readonly float _foodX, _foodY, _barWidth;
        private float _time, _hold, _pop;
        private StationState _last;

        public StationView(Ui ui, Transform parent, string sprite, float x, Action onTap)
        {
            _ui = ui;
            _hot = sprite != "blender";
            var blender = sprite == "blender"; // stands at the back, with the glasses in front of it
            var frontY = blender ? -104 : FrontY;
            _barWidth = blender ? 110 : 150;
            _foodX = blender ? -9 : 0; // the jar is left of the handle
            _foodY = blender ? 14 : sprite == "oven" ? 16 : 25;
            var foodSize = blender ? 90 : sprite == "oven" ? 138 : 140; // fits on the grate and inside the oil, the oven and the jar
            var root = ui.Picture(parent, "top_" + sprite, x, blender ? 70 : 0, WidthOf(sprite), blender ? 250 : Height); // ends above the glasses
            root.name = sprite;
            if (!blender) Lean.Add(root, x);
            var lean = blender ? 0 : Lean.At(x, FrontY) - x; // the front side is further out than the food
            ui.MakeButton(root, onTap);
            _glow = ui.Picture(root.transform, "glow", 0, _foodY, 250, 250);
            _warn = ui.Picture(root.transform, "warn", 0, _foodY, 270, 270);
            _food = ui.Picture(root.transform, "patty_raw", _foodX, _foodY, foodSize, foodSize);
            _steam = ui.Picture(root.transform, "steam", 0, _foodY + 70, 110, 110);
            _smoke = ui.Picture(root.transform, "smoke", 0, _foodY + 70, 170, 136);
            _sparks = new[] { -60f, 10f, 70f }.Select(x => ui.Picture(root.transform, "spark", x, _foodY, 26, 26)).ToArray();
            var back = ui.Pill(root.transform, "BarBack", lean, frontY, _barWidth + 10, 30, Ui.Ink);
            _barRoot = back.gameObject;
            _bar = ui.Pill(back.transform, "Bar", -_barWidth / 2, 0, _barWidth, 20, new Color(1f, 0.62f, 0.18f));
            _bar.rectTransform.pivot = new Vector2(0, 0.5f);
            _status = ui.Label(root.transform, "", lean, frontY, (blender ? 220 : WidthOf(sprite)) - 10, 66, 42, Color.white, outlined: true);
        }

        public static float WidthOf(string sprite) => sprite == "blender" ? 190 : 235;

        /// <summary>Where the food sits, for things flying to or from it.</summary>
        public Transform Food => _food.transform;

        /// <summary>Hides new food while its picture flies here, then lets it land with a bounce.</summary>
        public void Hold(float seconds) => _hold = seconds;

        public void Show(CookingStation station, float deltaSeconds)
        {
            _time += deltaSeconds;
            var state = station.State;
            var wave = Mathf.Sin(_time * 7f);
            if (_hold > 0 && (_hold -= deltaSeconds) <= 0) _pop = 1;
            if (state == StationState.Ready && _last == StationState.Cooking) _pop = 1;
            _last = state;
            _pop = Mathf.Max(0, _pop - deltaSeconds * 4);

            _food.gameObject.SetActive(state != StationState.Empty && _hold <= 0);
            if (station.Item != null)
            {
                var stage = state == StationState.Cooking ? "raw" : state == StationState.Ready ? "cooked" : "burnt";
                _food.sprite = _ui.Art.Get(station.Item + "_" + stage);
            }
            var burn = (float)station.BurnProgress;
            var hurry = state == StationState.Ready && burn > 0.5f;
            var foodScale = (state == StationState.Ready ? 1.08f + (hurry ? 0.14f : 0.08f) * Mathf.Sin(_time * (hurry ? 16 : 7)) : 1f) + 0.35f * _pop;
            _food.transform.localScale = new Vector3(foodScale, foodScale, 1);
            var shake = !_hot && state == StationState.Cooking ? 4 * Mathf.Sin(_time * 60) : hurry ? 3 * Mathf.Sin(_time * 70) * burn : 0;
            _food.rectTransform.anchoredPosition = new Vector2(_foodX + shake, _food.rectTransform.anchoredPosition.y);

            // A warm glow says "take me"; it turns red and flashes faster as the food gets close to burning.
            _glow.gameObject.SetActive(state == StationState.Ready && !hurry);
            _glow.color = new Color(1, 1, 1, 0.55f + 0.3f * wave);
            _warn.gameObject.SetActive(hurry);
            _warn.color = new Color(1, 1, 1, Mathf.Lerp(0.35f, 0.95f, (burn - 0.5f) * 2) * (0.6f + 0.4f * Mathf.Sin(_time * (8 + 14 * burn))));
            _food.color = hurry ? Color.Lerp(Color.white, new Color(1f, 0.72f, 0.6f), (burn - 0.5f) * 2 * (0.5f + 0.5f * Mathf.Sin(_time * 12))) : Color.white;
            for (var i = 0; i < _sparks.Length; i++)
            {
                var life = (_time * 1.6f + i * 0.33f) % 1f;
                var on = _hot && state == StationState.Cooking && _hold <= 0;
                _sparks[i].gameObject.SetActive(on);
                _sparks[i].rectTransform.anchoredPosition = new Vector2(_sparks[i].rectTransform.anchoredPosition.x, _foodY - 40 + 120 * life);
                _sparks[i].color = new Color(1, 1, 1, 1 - life);
            }

            _steam.gameObject.SetActive(_hot && (state == StationState.Cooking || state == StationState.Ready));
            _steam.color = new Color(1, 1, 1, 0.55f + 0.25f * wave);
            _smoke.gameObject.SetActive(state == StationState.Burnt);

            _barRoot.SetActive(state == StationState.Cooking);
            _bar.rectTransform.sizeDelta = new Vector2(_barWidth * (float)station.Progress, 20);

            _status.text = hurry ? "HURRY!" : state == StationState.Ready ? "READY!" : state == StationState.Burnt ? "BURNT!\nTap to bin" : "";
            _status.color = hurry ? new Color(1f, 0.55f, 0.35f) : state == StationState.Ready ? new Color(0.72f, 1f, 0.55f) : new Color(1f, 0.6f, 0.5f);
        }
    }
}
