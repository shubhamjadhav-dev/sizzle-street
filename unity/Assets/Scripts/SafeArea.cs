#nullable enable
using UnityEngine;

namespace SizzleStreet.Game
{
    /// <summary>Keeps its contents clear of phone notches and rounded corners.</summary>
    internal sealed class SafeArea : MonoBehaviour
    {
        private Rect _applied;

        private void Update()
        {
            var safe = Screen.safeArea;
            if (safe == _applied || Screen.width <= 0 || Screen.height <= 0) return;
            _applied = safe;
            var rect = (RectTransform)transform;
            rect.anchorMin = new Vector2(safe.xMin / Screen.width, safe.yMin / Screen.height);
            rect.anchorMax = new Vector2(safe.xMax / Screen.width, safe.yMax / Screen.height);
        }
    }
}
