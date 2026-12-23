using TMPro;
using UnityEngine;

namespace ChronoCoalition.Runtime
{
    public class WorldLabelFade : MonoBehaviour
    {
        public float MaxVisibleDistance = 42f;
        public bool IgnoreDistanceLimit = false;
        public bool AlignToCameraPitch = true;
        public bool HideBehindHudZones = true;
        public float TopSafeViewportY = 0.87f;
        public float BottomSafeViewportY = 0.05f;

        private TextMeshPro _tmpLabel;
        private Renderer[] _renderers;
        private Transform _badgeBg;
        private bool _hasAppliedState;
        private bool _lastVisible;

        private void Awake()
        {
            CacheComponents();
        }

        private void OnEnable()
        {
            if (_renderers == null || _renderers.Length == 0 || _tmpLabel == null)
            {
                CacheComponents();
            }

            _hasAppliedState = false;
        }

        private void CacheComponents()
        {
            _tmpLabel = GetComponentInChildren<TextMeshPro>(true);
            _renderers = GetComponentsInChildren<Renderer>(true);
            _badgeBg = transform.Find("BadgeBg");
        }

        private void LateUpdate()
        {
            UnityEngine.Camera cam = UnityEngine.Camera.main;
            if (cam == null)
            {
                return;
            }

            if (AlignToCameraPitch)
            {
                transform.rotation = cam.transform.rotation;
            }

            Vector3 center = transform.position;
            Vector3 vp = cam.WorldToViewportPoint(center);
            bool visible = vp.z > 0.15f;

            if (visible)
            {
                float halfW = _badgeBg != null ? Mathf.Abs(_badgeBg.localScale.x * transform.lossyScale.x) * 0.5f : 1.4f;
                float halfH = _badgeBg != null ? Mathf.Abs(_badgeBg.localScale.y * transform.lossyScale.y) * 0.5f : 0.36f;

                Vector3 rOff = cam.transform.right * halfW;
                Vector3 uOff = cam.transform.up * halfH;
                Vector3 vpL = cam.WorldToViewportPoint(center - rOff);
                Vector3 vpR = cam.WorldToViewportPoint(center + rOff);
                Vector3 vpB = cam.WorldToViewportPoint(center - uOff);
                Vector3 vpT = cam.WorldToViewportPoint(center + uOff);

                float minX = Mathf.Min(vpL.x, vpR.x);
                float maxX = Mathf.Max(vpL.x, vpR.x);
                float minY = Mathf.Min(vpB.y, vpT.y);
                float maxY = Mathf.Max(vpB.y, vpT.y);

                // Keep entire badge strictly inside viewport (never half-clipped off screen edges!)
                float safeBottom = Mathf.Max(BottomSafeViewportY, 0.05f);
                float safeTop = Mathf.Min(TopSafeViewportY, 0.87f);
                visible = minX > 0.02f
                    && maxX < 0.98f
                    && minY > safeBottom
                    && maxY < safeTop;

                if (visible && HideBehindHudZones)
                {
                    // Top-left HUD block
                    if (minX < 0.37f && maxY > 0.80f)
                    {
                        visible = false;
                    }
                    // Top-right HUD block
                    else if (maxX > 0.52f && maxY > 0.82f)
                    {
                        visible = false;
                    }
                    // Bottom-right 6-gem legend strip (Era 1 only; in Base the 6-gem bar sits at Top-Center)
                    else if (CorridorHudController.IsBottomRightLegendOccupied && maxX > 0.64f && minY < 0.12f)
                    {
                        visible = false;
                    }
                }
            }

            if (visible && !IgnoreDistanceLimit)
            {
                float maxDist = Mathf.Max(0.1f, MaxVisibleDistance);
                if ((cam.transform.position - transform.position).sqrMagnitude > maxDist * maxDist)
                {
                    visible = false;
                }
            }

            SetVisualVisible(visible);
        }

        public void SetVisualVisible(bool visible)
        {
            if (_hasAppliedState && _lastVisible == visible)
            {
                return;
            }

            _hasAppliedState = true;
            _lastVisible = visible;

            if (_renderers == null || _renderers.Length == 0)
            {
                CacheComponents();
            }

            if (_renderers == null)
            {
                return;
            }

            for (int i = 0; i < _renderers.Length; i++)
            {
                Renderer r = _renderers[i];
                if (r != null)
                {
                    r.enabled = visible;
                }
            }
        }
    }
}
