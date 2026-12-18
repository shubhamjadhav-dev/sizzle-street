#nullable enable
using System;
using SizzleStreet.Core;
using UnityEngine;
using UnityEngine.UI;

namespace SizzleStreet.Game
{
    /// <summary>One place for a finished dish. While empty it shows faintly what belongs there.</summary>
    internal sealed class TrayView
    {
        private readonly Ui _ui;
        private readonly Image _food;
        private int _shown = -1;
        private float _time, _pop, _hold;
        private bool _dirty;

        public TrayView(Ui ui, Transform parent, string dishId, float x, float y, Action onTap)
        {
            _ui = ui;
            var root = ui.Picture(parent, "tray_" + dishId, x, y, 236, 134);
            ui.MakeButton(root, onTap);
            _food = ui.Picture(root.transform, "dish_" + dishId, 0, 32, 138, 138);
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
                _pop = count > _shown && _shown >= 0 ? 1 : 0;
                _shown = count;
                _food.sprite = _ui.Art.Get(count == 0 || tray.IsFinished ? "dish_" + tray.Dish.Id : KitchenScreen.SpriteOfPart(tray.Items[0]));
                _food.color = count == 0 ? new Color(1, 1, 1, 0.22f) : Color.white;
            }
            _time += deltaSeconds;
            _pop = Mathf.Max(0, _pop - deltaSeconds * 4);
            var wobble = tray.IsFinished && wanted && !_dirty ? 0.05f * (1 + Mathf.Sin(_time * 7)) : 0;
            var scale = 1 + 0.3f * _pop + wobble;
            _food.transform.localScale = new Vector3(scale, scale, 1);
        }
    }
}
