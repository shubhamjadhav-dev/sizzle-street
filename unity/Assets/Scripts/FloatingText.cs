#nullable enable
using UnityEngine;

namespace SizzleStreet.Game
{
    /// <summary>Rises, fades out and removes itself. Used for "+15" when a customer pays.</summary>
    internal sealed class FloatingText : MonoBehaviour
    {
        private const float Seconds = 1.2f;
        private CanvasGroup? _group;
        private float _age;

        private void Awake()
        {
            _group = gameObject.AddComponent<CanvasGroup>();
            _group.blocksRaycasts = false;
        }

        private void Update()
        {
            _age += Time.deltaTime;
            transform.localPosition += new Vector3(0, 120 * Time.deltaTime, 0);
            if (_group != null) _group.alpha = Mathf.Clamp01(2f * (1f - _age / Seconds));
            if (_age >= Seconds) Destroy(gameObject);
        }
    }
}
