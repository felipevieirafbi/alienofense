using UnityEngine;

namespace ChronoCoalition.Runtime.Combat
{
    public class WorldHealthBar : MonoBehaviour
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int ColorId = Shader.PropertyToID("_Color");

        [SerializeField] private Transform _fillPivot;
        [SerializeField] private Renderer _fillRenderer;
        [SerializeField] private Renderer[] _allRenderers;
        [SerializeField] private Color _fillColor = new Color(1f, 0.44f, 0.26f, 1f);
        [SerializeField] private bool _hideWhenFull = true;
        [SerializeField] private bool _hideWhenEmpty = true;

        private Camera _cachedCam;
        private MaterialPropertyBlock _mpb;
        private float _currentRatio = 1f;
        private bool _forceHidden;
        private bool _hasVisibilityState;
        private bool _lastVisible;

        public bool HideWhenFull
        {
            get => _hideWhenFull;
            set
            {
                _hideWhenFull = value;
                UpdateVisibility();
            }
        }

        public Color FillColor
        {
            get => _fillColor;
            set
            {
                _fillColor = value;
                ApplyFillColor();
            }
        }

        public float CurrentRatio => _currentRatio;

        private void Awake()
        {
            CacheReferencesIfNeeded();
            ApplyFillColor();
            SetRatio(_currentRatio);
        }

        private void OnEnable()
        {
            _hasVisibilityState = false;
            UpdateVisibility();
        }

        private void LateUpdate()
        {
            if (_forceHidden)
            {
                return;
            }

            if (_hasVisibilityState && !_lastVisible)
            {
                return;
            }

            if (_cachedCam == null || !_cachedCam.isActiveAndEnabled)
            {
                _cachedCam = Camera.main;
            }

            if (_cachedCam != null)
            {
                transform.rotation = _cachedCam.transform.rotation;
            }
        }

        public void Configure(
            Transform fillPivot,
            Renderer fillRenderer,
            Renderer[] allRenderers,
            Color fillColor,
            bool hideWhenFull)
        {
            _fillPivot = fillPivot;
            _fillRenderer = fillRenderer;
            _allRenderers = allRenderers;
            _fillColor = fillColor;
            _hideWhenFull = hideWhenFull;
            _hasVisibilityState = false;
            ApplyFillColor();
            SetRatio(_currentRatio);
        }

        public void SetRatio(float ratio01)
        {
            if (float.IsNaN(ratio01) || float.IsInfinity(ratio01))
            {
                ratio01 = 0f;
            }

            _currentRatio = Mathf.Clamp01(ratio01);
            if (_fillPivot != null)
            {
                Vector3 s = _fillPivot.localScale;
                s.x = _currentRatio;
                _fillPivot.localScale = s;
            }

            UpdateVisibility();
        }

        public void SetHidden(bool hidden)
        {
            _forceHidden = hidden;
            UpdateVisibility();
        }

        private void CacheReferencesIfNeeded()
        {
            if (_fillPivot == null)
            {
                _fillPivot = transform.Find("FillPivot");
            }

            if (_fillRenderer == null && _fillPivot != null)
            {
                Transform fill = _fillPivot.Find("Fill");
                if (fill != null)
                {
                    _fillRenderer = fill.GetComponent<Renderer>();
                }
            }

            if (_allRenderers == null || _allRenderers.Length == 0)
            {
                _allRenderers = GetComponentsInChildren<Renderer>(true);
            }
        }

        private void ApplyFillColor()
        {
            if (_fillRenderer == null)
            {
                return;
            }

            if (_mpb == null)
            {
                _mpb = new MaterialPropertyBlock();
            }

            _fillRenderer.GetPropertyBlock(_mpb);
            _mpb.SetColor(BaseColorId, _fillColor);
            _mpb.SetColor(ColorId, _fillColor);
            _fillRenderer.SetPropertyBlock(_mpb);
        }

        private void UpdateVisibility()
        {
            bool visible = !_forceHidden;
            if (visible && _hideWhenFull && _currentRatio >= 0.999f)
            {
                visible = false;
            }

            if (visible && _hideWhenEmpty && _currentRatio <= 0.001f)
            {
                visible = false;
            }

            if (_hasVisibilityState && _lastVisible == visible)
            {
                return;
            }

            _hasVisibilityState = true;
            _lastVisible = visible;

            if (_allRenderers == null || _allRenderers.Length == 0)
            {
                CacheReferencesIfNeeded();
            }

            if (_allRenderers == null)
            {
                return;
            }

            for (int i = 0; i < _allRenderers.Length; i++)
            {
                Renderer r = _allRenderers[i];
                if (r != null)
                {
                    r.enabled = visible;
                }
            }
        }
    }
}
