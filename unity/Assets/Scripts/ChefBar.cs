#nullable enable
using SizzleStreet.Core;
using UnityEngine;
using UnityEngine.UI;

namespace SizzleStreet.Game
{
    /// <summary>A star with the chef level, and a bar that fills up to the next one.</summary>
    internal sealed class ChefBar
    {
        private const float Height = 44;

        private readonly float _width;
        private readonly Text _text;
        private readonly Image _bar;

        public ChefBar(Ui ui, Transform parent, float x, float y, float width)
        {
            _width = width;
            var back = ui.Pill(parent, "ChefBack", x, y, width + 8, Height + 8, Ui.Ink).transform;
            _bar = ui.Pill(back, "Chef", -width / 2, 0, width, Height, new Color(0.35f, 0.76f, 0.33f));
            _bar.rectTransform.pivot = new Vector2(0, 0.5f);
            _text = ui.Label(back, "", 14, 1, width - 60, Height, 34, Color.white, outlined: true);
            ui.Picture(back, "star_on", -width / 2, 3, 84, 84);
        }

        public void Show(int xp)
        {
            _text.text = "Chef level " + ChefLevel.FromXp(xp);
            var filled = _width * (float)ChefLevel.Progress(xp);
            _bar.enabled = filled > 1;
            _bar.rectTransform.sizeDelta = new Vector2(Mathf.Max(filled, Height), Height); // a pill cannot be narrower than it is high
        }
    }
}
