#nullable enable
using UnityEngine;
using UnityEngine.EventSystems;

namespace SizzleStreet.Game
{
    /// <summary>Squashes a button a little while the finger is on it, so every tap feels answered.</summary>
    internal sealed class PressEffect : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        private float _target = 1f;

        public void OnPointerDown(PointerEventData eventData) => _target = 0.92f;

        public void OnPointerUp(PointerEventData eventData) => _target = 1f;

        private void OnDisable()
        {
            _target = 1f;
            transform.localScale = Vector3.one;
        }

        private void Update()
        {
            var scale = Mathf.MoveTowards(transform.localScale.x, _target, Time.unscaledDeltaTime * 1.5f);
            transform.localScale = new Vector3(scale, scale, 1f);
        }
    }
}
