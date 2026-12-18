#nullable enable
using UnityEngine;

namespace SizzleStreet.Game
{
    /// <summary>A quick springy bounce in size. Made by <see cref="Fx.Punch"/>.</summary>
    internal sealed class Punch : MonoBehaviour
    {
        private const float Seconds = 0.45f;
        private float _amount, _age = Seconds;

        public void Begin(float amount)
        {
            _amount = amount;
            _age = 0;
        }

        private void OnDisable()
        {
            _age = Seconds;
            transform.localScale = Vector3.one;
        }

        private void Update()
        {
            if (_age >= Seconds) return;
            _age += Time.deltaTime;
            var scale = _age >= Seconds ? 1 : 1 + _amount * Mathf.Sin(_age * 22) * Mathf.Exp(-_age * 7);
            transform.localScale = new Vector3(scale, scale, 1);
        }
    }
}
