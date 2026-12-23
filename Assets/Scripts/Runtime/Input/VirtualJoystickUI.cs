using ChronoCoalition.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ChronoCoalition.Runtime
{
    public class VirtualJoystickUI : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private RectTransform _ringRect;
        [SerializeField] private RectTransform _knobRect;
        [SerializeField] private float _maxRadius = 64f;

        private Vector2 _value;
        private bool _isActive;
        private bool _syntheticOverride;
        private Vector2 _syntheticValue;
        private bool _syntheticVisible;
        private int _activePointerId = int.MinValue;
        private UnityEngine.Camera _uiCamera;

        public Vector2 Value => _syntheticOverride ? _syntheticValue : _value;
        public bool IsActive => _syntheticOverride ? _syntheticVisible : _isActive;
        public bool HasSyntheticOverride => _syntheticOverride;
        public bool SyntheticVisible => _syntheticVisible;

        private void Awake()
        {
            BuildVisualsIfNeeded(BibleThemeAssets.Load());
            Canvas parentCanvas = GetComponentInParent<Canvas>();
            if (parentCanvas != null && parentCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
            {
                _uiCamera = parentCanvas.worldCamera;
            }
        }

        public void BuildVisualsIfNeeded(BibleThemeAssets theme)
        {
            if (_ringRect != null && _knobRect != null)
            {
                return;
            }

            RectTransform rootRect = GetComponent<RectTransform>();
            if (rootRect == null)
            {
                rootRect = gameObject.AddComponent<RectTransform>();
            }
            rootRect.sizeDelta = new Vector2(180f, 180f);

            Sprite circle = theme != null ? theme.CircleSprite : null;

            Image hitImg = GetComponent<Image>();
            if (hitImg == null)
            {
                hitImg = gameObject.AddComponent<Image>();
            }
            hitImg.sprite = circle;
            hitImg.color = new Color(0f, 0f, 0f, 0.01f);
            hitImg.raycastTarget = true;

            // Outer rim (#38B6FF)
            GameObject rimGo = new GameObject("JoystickRim");
            rimGo.transform.SetParent(transform, false);
            RectTransform rimRect = rimGo.AddComponent<RectTransform>();
            rimRect.anchorMin = new Vector2(0.5f, 0.5f);
            rimRect.anchorMax = new Vector2(0.5f, 0.5f);
            rimRect.sizeDelta = new Vector2(158f, 158f);
            Image rimImg = rimGo.AddComponent<Image>();
            rimImg.sprite = circle;
            rimImg.color = HexColor(BiblePalette.GreyHex, 0.72f);
            rimImg.raycastTarget = false;

            // Inner ring (#151B3D)
            GameObject ringGo = new GameObject("JoystickRing");
            ringGo.transform.SetParent(transform, false);
            _ringRect = ringGo.AddComponent<RectTransform>();
            _ringRect.anchorMin = new Vector2(0.5f, 0.5f);
            _ringRect.anchorMax = new Vector2(0.5f, 0.5f);
            _ringRect.sizeDelta = new Vector2(146f, 146f);
            Image ringImg = ringGo.AddComponent<Image>();
            ringImg.sprite = circle;
            ringImg.color = HexColor(BiblePalette.PanelNavyHex, 0.78f);
            ringImg.raycastTarget = false;

            // Inner accent ring
            GameObject guideGo = new GameObject("JoystickGuide");
            guideGo.transform.SetParent(_ringRect, false);
            RectTransform guideRect = guideGo.AddComponent<RectTransform>();
            guideRect.anchorMin = new Vector2(0.5f, 0.5f);
            guideRect.anchorMax = new Vector2(0.5f, 0.5f);
            guideRect.sizeDelta = new Vector2(68f, 68f);
            Image guideImg = guideGo.AddComponent<Image>();
            guideImg.sprite = circle;
            guideImg.color = HexColor(BiblePalette.BorderSlateHex, 0.55f);
            guideImg.raycastTarget = false;

            // Handle knob (#FFC94D)
            GameObject knobGo = new GameObject("JoystickKnob");
            knobGo.transform.SetParent(_ringRect, false);
            _knobRect = knobGo.AddComponent<RectTransform>();
            _knobRect.anchorMin = new Vector2(0.5f, 0.5f);
            _knobRect.anchorMax = new Vector2(0.5f, 0.5f);
            _knobRect.sizeDelta = new Vector2(64f, 64f);
            Image knobImg = knobGo.AddComponent<Image>();
            knobImg.sprite = circle;
            knobImg.color = HexColor(BiblePalette.GoldRewardHex, 0.95f);
            knobImg.raycastTarget = false;

            // Highlight dot inside knob
            GameObject coreGo = new GameObject("JoystickKnobCore");
            coreGo.transform.SetParent(_knobRect, false);
            RectTransform coreRect = coreGo.AddComponent<RectTransform>();
            coreRect.anchorMin = new Vector2(0.5f, 0.5f);
            coreRect.anchorMax = new Vector2(0.5f, 0.5f);
            coreRect.sizeDelta = new Vector2(28f, 28f);
            Image coreImg = coreGo.AddComponent<Image>();
            coreImg.sprite = circle;
            coreImg.color = HexColor(BiblePalette.TextPrimaryHex, 0.85f);
            coreImg.raycastTarget = false;
        }

        public void SetSyntheticVisual(Vector2 value, bool visible)
        {
            _syntheticOverride = visible;
            _syntheticVisible = visible;
            _syntheticValue = Vector2.ClampMagnitude(value, 1f);

            gameObject.SetActive(visible);
            ApplyKnobOffset(visible ? _syntheticValue : Vector2.zero);
        }

        public void ClearSyntheticVisual()
        {
            _syntheticOverride = false;
            _syntheticVisible = false;
            _syntheticValue = Vector2.zero;
            ApplyKnobOffset(_value);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_syntheticOverride)
            {
                return;
            }

            if (_activePointerId != int.MinValue && _activePointerId != eventData.pointerId)
            {
                return;
            }

            _activePointerId = eventData.pointerId;
            _isActive = true;
            UpdateFromPointer(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (_syntheticOverride || eventData.pointerId != _activePointerId)
            {
                return;
            }

            UpdateFromPointer(eventData);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.pointerId != _activePointerId)
            {
                return;
            }

            _activePointerId = int.MinValue;
            _isActive = false;
            _value = Vector2.zero;
            ApplyKnobOffset(Vector2.zero);
        }

        private void OnDisable()
        {
            if (!_syntheticOverride)
            {
                _activePointerId = int.MinValue;
                _isActive = false;
                _value = Vector2.zero;
                ApplyKnobOffset(Vector2.zero);
            }
        }

        private void UpdateFromPointer(PointerEventData eventData)
        {
            if (_ringRect == null)
            {
                return;
            }

            Vector2 localPoint;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(_ringRect, eventData.position, _uiCamera, out localPoint))
            {
                return;
            }

            float radius = Mathf.Max(10f, _maxRadius);
            Vector2 normalized = localPoint / radius;
            if (normalized.sqrMagnitude > 1f)
            {
                normalized.Normalize();
            }

            _value = normalized;
            ApplyKnobOffset(_value);
        }

        private void ApplyKnobOffset(Vector2 normalized)
        {
            if (_knobRect != null)
            {
                _knobRect.anchoredPosition = normalized * _maxRadius;
            }
        }

        private static Color HexColor(string hex, float alpha)
        {
            float r;
            float g;
            float b;
            BiblePalette.HexToRgb(hex, out r, out g, out b);
            return new Color(r, g, b, alpha);
        }
    }
}
