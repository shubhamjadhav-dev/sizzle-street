#nullable enable
using System;
using SizzleStreet.Core;
using UnityEngine;
using UnityEngine.UI;

namespace SizzleStreet.Game
{
    /// <summary>A plate for one dish, or a cup that gets filled where it stands. While empty it shows faintly what belongs there.</summary>
    internal sealed class TrayView
    {
        private const float PourSeconds = 0.8f;

        private readonly Ui _ui;
        private readonly Image _food;
        private readonly Image? _cup, _liquid, _stream; // only for drinks: the empty cup, what is in it and what runs into it
        private readonly float _size, _tap;
        private int _shown = -1;
        private float _time, _pop, _hold, _poured = 1;
        private bool _dirty;

        /// <param name="tap">For drinks: how far above the middle of the cup the liquid comes from, as a part of its size.</param>
        public TrayView(Ui ui, Transform parent, string dishId, float x, float y, float width, float height, Action onTap, float drinkSize = 0, float tap = 0, Color liquid = default)
        {
            _ui = ui;
            var root = ui.Block(parent, "tray_" + dishId, x, y, width, height, Color.clear); // the whole place can be tapped, not only the plate
            ui.MakeButton(root, onTap);
            if (drinkSize > 0)
            {
                _size = drinkSize;
                _tap = tap;
                _liquid = ui.Picture(root.transform, "fill_" + dishId, 0, 14, drinkSize, drinkSize);
                _liquid.type = Image.Type.Filled;
                _liquid.fillMethod = Image.FillMethod.Vertical;
                _liquid.fillOrigin = (int)Image.OriginVertical.Bottom;
                _stream = ui.Pill(root.transform, "Stream", 0, 0, 14, 40, liquid);
                _stream.type = Image.Type.Simple;
                _stream.preserveAspect = false;
                _cup = ui.Picture(root.transform, "cup_" + dishId, 0, 14, drinkSize, drinkSize);
                _food = ui.Picture(root.transform, "dish_" + dishId, 0, 14, drinkSize, drinkSize);
                return;
            }
            ui.Picture(root.transform, "plate", 0, -4, Mathf.Min(width - 6, 168), 108);
            _food = ui.Picture(root.transform, "dish_" + dishId, 0, 18, 132, 132);
        }

        /// <summary>Where the food sits, for things flying to or from it.</summary>
        public Transform Food => _food.transform;

        /// <summary>Waits before showing what was added, while its picture flies here.</summary>
        public void Hold(float seconds) => _hold = Mathf.Max(_hold, seconds);

        /// <param name="wanted">A waiting customer ordered this dish, so it wobbles to say "tap me" when finished.</param>
        public void Show(ServingTray tray, bool wanted, float deltaSeconds)
        {
            var count = tray.Items.Count;
            _hold -= deltaSeconds;
            _dirty |= count != _shown;
            if (_dirty && (_hold <= 0 || count < _shown))
            {
                _dirty = false;
                _hold = 0;
                _poured = count > _shown && _shown >= 0 ? 0 : 1;
                _pop = _poured < 1 && _cup == null ? 1 : 0;
                _shown = count;
                _food.sprite = _ui.Art.Get(count == 0 || tray.IsFinished ? "dish_" + tray.Dish.Id : KitchenScreen.SpriteOfPart(tray.Items[0]));
                _food.color = count == 0 ? new Color(1, 1, 1, 0.22f) : Color.white;
            }
            _time += deltaSeconds;
            _pop = Mathf.Max(0, _pop - deltaSeconds * 4);
            if (_cup != null) Pour(deltaSeconds);
            var wobble = tray.IsFinished && wanted && !_dirty && _poured >= 1 ? 0.05f * (1 + Mathf.Sin(_time * 7)) : 0;
            var scale = _shown == 0 && _cup == null ? 0.6f : 1 + 0.3f * _pop + wobble; // what belongs here fits inside the empty plate
            _food.transform.localScale = new Vector3(scale, scale, 1);
        }

        /// <summary>The drink rises in the cup while more runs in from above. A full cup turns into the finished drink.</summary>
        private void Pour(float deltaSeconds)
        {
            var before = _poured;
            _poured = Mathf.Min(1, _poured + deltaSeconds / PourSeconds);
            if (before < 1 && _poured >= 1) _pop = 0.6f;
            var pouring = _shown > 0 && _poured < 1;
            var filled = Mathf.Lerp(0.05f, 0.62f, _poured); // the part of the picture that is the inside of the cup
            _food.gameObject.SetActive(_shown > 0 && !pouring);
            _cup!.gameObject.SetActive(_shown <= 0 || pouring);
            _liquid!.gameObject.SetActive(pouring);
            _liquid.fillAmount = filled;
            _stream!.gameObject.SetActive(pouring);
            var top = 14 + _size * _tap;
            var level = 14 + _size * (filled - 0.5f);
            _stream.rectTransform.sizeDelta = new Vector2(12 + 3 * Mathf.Sin(_time * 40), top - level + 6);
            _stream.rectTransform.anchoredPosition = new Vector2(0, (top + level) / 2);
        }
    }
}
