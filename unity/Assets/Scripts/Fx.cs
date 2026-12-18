#nullable enable
using System;
using UnityEngine;
using UnityEngine.UI;

namespace SizzleStreet.Game
{
    /// <summary>Short animations drawn on one layer above the kitchen: things flying, little bursts and bounces. They never change the game.</summary>
    internal sealed class Fx
    {
        private readonly Ui _ui;
        private readonly RectTransform _layer;

        public Fx(Ui ui, RectTransform layer)
        {
            _ui = ui;
            _layer = layer;
        }

        /// <summary>Where something is on the effects layer.</summary>
        public Vector2 Local(Transform target) => _layer.InverseTransformPoint(target.position);

        /// <summary>A picture that flies along an arc from one place to another, then calls <paramref name="arrived"/>.</summary>
        public void Fly(string sprite, Vector2 from, Vector2 to, float size, float seconds, float arc = 120, float endScale = 1, float delay = 0, Action? arrived = null)
        {
            var image = _ui.Picture(_layer, sprite, from.x, from.y, size, size);
            image.gameObject.AddComponent<Flyer>().Begin(from, to, seconds, arc, endScale, delay, arrived);
        }

        /// <summary>A few small pictures that jump out of one point and fade.</summary>
        public void Burst(string sprite, Vector2 at, int count, float size, float speed = 520, float seconds = 0.6f, float gravity = -900)
        {
            for (var i = 0; i < count; i++)
            {
                var angle = (i + UnityEngine.Random.value * 0.6f) / count * Mathf.PI * 2;
                var velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle) + 0.6f) * speed * (0.6f + 0.5f * UnityEngine.Random.value);
                var image = _ui.Picture(_layer, sprite, at.x, at.y, size, size);
                image.gameObject.AddComponent<Particle>().Begin(velocity, gravity, seconds);
            }
        }

        /// <summary>A short bounce. Use it only on things whose size nothing else changes.</summary>
        public static void Punch(Transform target, float amount = 0.25f)
        {
            var punch = target.GetComponent<Punch>() ?? target.gameObject.AddComponent<Punch>();
            punch.Begin(amount);
        }

        /// <summary>Text that pops up, rises and fades, such as "+15" or "Combo x3!".</summary>
        public void Text(string text, Vector2 at, int size, Color color, float delay = 0)
        {
            var label = _ui.Label(_layer, text, at.x, at.y, 700, size * 1.4f, size, color, outlined: true);
            var floating = label.gameObject.AddComponent<FloatingText>();
            floating.Delay = delay;
        }
    }
}
