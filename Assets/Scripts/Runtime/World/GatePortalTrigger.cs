using ChronoCoalition.Core;
using UnityEngine;

namespace ChronoCoalition.Runtime
{
    public class GatePortalTrigger : MonoBehaviour
    {
        public string TargetSceneName = SceneNames.Era01Primitiva;
        public string TargetEraId = "era_01_primitiva";
        public Renderer PortalGlowRenderer;
        public float TriggerHalfWidth = MapCatalog.GateZeroHalfWidth;
        public float TriggerDepth = 2.4f;

        private bool _triggered;
        private MaterialPropertyBlock _mpb;
        private Color _baseGlowColor;
        private GreyTestController _player;
        private float _armedTime;

        private void Awake()
        {
            _mpb = new MaterialPropertyBlock();
            float r;
            float g;
            float b;
            BiblePalette.HexToRgb(BiblePalette.GreyHex, out r, out g, out b);
            _baseGlowColor = new Color(r, g, b, 1f);
            _armedTime = Time.time + 0.5f;
        }

        private void Update()
        {
            UpdateGlowPulse();

            if (_triggered || Time.time < _armedTime)
            {
                return;
            }

            if (_player == null)
            {
                _player = FindFirstObjectByType<GreyTestController>();
            }

            if (_player != null)
            {
                Vector3 localDelta = _player.transform.position - transform.position;
                if (Mathf.Abs(localDelta.x) <= TriggerHalfWidth && Mathf.Abs(localDelta.z) <= TriggerDepth * 0.5f)
                {
                    TriggerPortal(_player);
                }
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_triggered || Time.time < _armedTime)
            {
                return;
            }

            GreyTestController player = other.GetComponentInParent<GreyTestController>();
            if (player != null)
            {
                TriggerPortal(player);
            }
        }

        public void TriggerPortal(GreyTestController player)
        {
            if (_triggered)
            {
                return;
            }

            _triggered = true;
            if (player != null)
            {
                player.SetFrozen(true);
            }

            GameApp app = GameApp.Instance;
            if (app != null)
            {
                app.BeginEraRun(TargetEraId);
                if (app.Flow != null)
                {
                    app.Flow.LoadScene(TargetSceneName);
                }
            }
        }

        private void UpdateGlowPulse()
        {
            if (PortalGlowRenderer == null)
            {
                return;
            }

            float pulse = 0.72f + 0.28f * Mathf.Sin(Time.time * 3.0f);
            Color emission = _baseGlowColor * (pulse * 1.4f);

            PortalGlowRenderer.GetPropertyBlock(_mpb);
            _mpb.SetColor("_EmissionColor", emission);
            PortalGlowRenderer.SetPropertyBlock(_mpb);
        }
    }
}
