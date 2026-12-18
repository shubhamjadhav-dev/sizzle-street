#nullable enable
using UnityEngine;
using UnityEngine.UI;

namespace SizzleStreet.Game
{
    /// <summary>One piece of a burst: flies off, spins, shrinks and fades. Made by <see cref="Fx.Burst"/>.</summary>
    internal sealed class Particle : MonoBehaviour
    {
        private Vector2 _velocity;
        private float _gravity, _seconds, _age, _spin;
        private Image _image = null!;
        private RectTransform _rect = null!;

        public void Begin(Vector2 velocity, float gravity, float seconds)
        {
            (_velocity, _gravity, _seconds) = (velocity, gravity, seconds);
            _spin = Random.Range(-360f, 360f);
            _image = GetComponent<Image>();
            _rect = (RectTransform)transform;
        }

        private void Update()
        {
            var dt = Time.deltaTime;
            _age += dt;
            _velocity.y += _gravity * dt;
            _rect.anchoredPosition += _velocity * dt;
            transform.Rotate(0, 0, _spin * dt);
            var left = 1 - _age / _seconds;
            transform.localScale = Vector3.one * Mathf.Max(0, 0.4f + 0.6f * left);
            _image.color = new Color(1, 1, 1, Mathf.Clamp01(left * 2));
            if (left <= 0) Destroy(gameObject);
        }
    }
}
