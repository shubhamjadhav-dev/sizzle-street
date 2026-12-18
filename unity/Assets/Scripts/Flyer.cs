#nullable enable
using System;
using UnityEngine;

namespace SizzleStreet.Game
{
    /// <summary>Moves a picture along an arc, then removes it. Made by <see cref="Fx.Fly"/>.</summary>
    internal sealed class Flyer : MonoBehaviour
    {
        private Vector2 _from, _to;
        private float _seconds, _arc, _endScale, _wait, _age;
        private Action? _arrived;
        private RectTransform _rect = null!;

        public void Begin(Vector2 from, Vector2 to, float seconds, float arc, float endScale, float delay, Action? arrived)
        {
            _rect = (RectTransform)transform;
            (_from, _to, _seconds, _arc, _endScale, _wait, _arrived) = (from, to, Mathf.Max(0.05f, seconds), arc, endScale, delay, arrived);
            gameObject.SetActive(true);
            transform.localScale = delay > 0 ? Vector3.zero : Vector3.one;
        }

        private void Update()
        {
            if (_wait > 0)
            {
                _wait -= Time.deltaTime;
                return;
            }
            _age += Time.deltaTime;
            var t = Mathf.Clamp01(_age / _seconds);
            var eased = t * t * (3 - 2 * t);
            _rect.anchoredPosition = Vector2.Lerp(_from, _to, eased) + new Vector2(0, _arc * 4 * t * (1 - t));
            var scale = Mathf.Lerp(1, _endScale, eased) * (1 + 0.15f * Mathf.Sin(t * Mathf.PI));
            transform.localScale = new Vector3(scale, scale, 1);
            if (t < 1) return;
            Destroy(gameObject);
            _arrived?.Invoke();
        }
    }
}
