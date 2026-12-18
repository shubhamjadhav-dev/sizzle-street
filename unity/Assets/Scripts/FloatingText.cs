#nullable enable
using UnityEngine;

namespace SizzleStreet.Game
{
    /// <summary>Pops up, rises, fades out and removes itself. Used for "+15" when a customer pays.</summary>
    internal sealed class FloatingText : MonoBehaviour
    {
        private const float Seconds = 1.2f;
        private CanvasGroup? _group;
        private float _age;

        /// <summary>Seconds to wait, hidden, before it appears.</summary>
        public float Delay { get; set; }

        private void Awake()
        {
            _group = gameObject.AddComponent<CanvasGroup>();
            _group.blocksRaycasts = false;
            _group.alpha = 0;
        }

        private void Update()
        {
            if (Delay > 0)
            {
                Delay -= Time.deltaTime;
                return;
            }
            _age += Time.deltaTime;
            transform.localPosition += new Vector3(0, 120 * Time.deltaTime, 0);
            var pop = _age < 0.18f ? Mathf.Lerp(0.4f, 1.2f, _age / 0.18f) : Mathf.Lerp(1.2f, 1f, Mathf.Clamp01((_age - 0.18f) / 0.15f));
            transform.localScale = new Vector3(pop, pop, 1);
            if (_group != null) _group.alpha = Mathf.Clamp01(2f * (1f - _age / Seconds));
            if (_age >= Seconds) Destroy(gameObject);
        }
    }
}
