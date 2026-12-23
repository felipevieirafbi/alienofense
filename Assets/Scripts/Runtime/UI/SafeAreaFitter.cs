using UnityEngine;

namespace ChronoCoalition.Runtime
{
    [RequireComponent(typeof(RectTransform))]
    public class SafeAreaFitter : MonoBehaviour
    {
        public float MinPaddingPx = 12f;

        private RectTransform _rect;
        private Rect _lastSafeArea;
        private Vector2Int _lastScreenSize;

        private void Awake()
        {
            _rect = GetComponent<RectTransform>();
            Apply();
        }

        private void Update()
        {
            if (_lastSafeArea != Screen.safeArea ||
                _lastScreenSize.x != Screen.width ||
                _lastScreenSize.y != Screen.height)
            {
                Apply();
            }
        }

        public void Apply()
        {
            if (_rect == null)
            {
                _rect = GetComponent<RectTransform>();
            }

            int width = Mathf.Max(1, Screen.width);
            int height = Mathf.Max(1, Screen.height);
            Rect safe = Screen.safeArea;

            _lastSafeArea = safe;
            _lastScreenSize = new Vector2Int(width, height);

            Vector2 anchorMin = new Vector2(Mathf.Clamp01(safe.xMin / width), Mathf.Clamp01(safe.yMin / height));
            Vector2 anchorMax = new Vector2(Mathf.Clamp01(safe.xMax / width), Mathf.Clamp01(safe.yMax / height));

            _rect.anchorMin = anchorMin;
            _rect.anchorMax = anchorMax;
            _rect.offsetMin = new Vector2(MinPaddingPx, MinPaddingPx);
            _rect.offsetMax = new Vector2(-MinPaddingPx, -MinPaddingPx);
        }
    }
}
