using System;
using System.Collections.Generic;
using ChronoCoalition.Core;
using UnityEngine;

namespace ChronoCoalition.Runtime
{
    public enum BaseStationActionType
    {
        TemporalAnchor = 0,
        RaceSelect = 1,
        Armory = 2,
        Ranking = 3,
        TrainingDummy = 4
    }

    public class BaseStationTrigger : MonoBehaviour
    {
        public string StationId = "ancora_temporal";
        public string StationTitle = "Âncora Temporal";
        public string StationSubtitle = "Ponto de retorno seguro e acesso às Eras.";
        public BaseStationActionType ActionType = BaseStationActionType.TemporalAnchor;
        public float InteractRadius = 4.2f;
        public Renderer HighlightRenderer;

        public bool IsPlayerInRange { get; private set; }

        public static event Action<BaseStationTrigger> OnStationInteracted;

        private MaterialPropertyBlock _mpb;
        private Color _highlightColor;
        private GreyTestController _player;
        private float _currentIntensity;

        private void Awake()
        {
            _mpb = new MaterialPropertyBlock();
            _highlightColor = ResolveAccentColor(ActionType);
        }

        private void Update()
        {
            if (_player == null)
            {
                _player = FindFirstObjectByType<GreyTestController>();
            }

            if (_player != null)
            {
                Vector3 a = _player.transform.position;
                Vector3 b = transform.position;
                float dx = a.x - b.x;
                float dz = a.z - b.z;
                IsPlayerInRange = (dx * dx + dz * dz) <= (InteractRadius * InteractRadius);
            }
            else
            {
                IsPlayerInRange = false;
            }

            UpdateHighlight();
        }

        public void Interact()
        {
            GameApp app = GameApp.Instance;
            if (app != null && app.Telemetry != null)
            {
                Dictionary<string, object> payload = new Dictionary<string, object>
                {
                    { "station_id", string.IsNullOrEmpty(StationId) ? "unknown_station" : StationId },
                    { "action", ActionType.ToString().ToLowerInvariant() },
                    { "weapon_id", "luva_de_pulso" }
                };
                app.Telemetry.Track("base_station_interacted", payload);
            }

            if (OnStationInteracted != null)
            {
                OnStationInteracted.Invoke(this);
            }
        }

        private void UpdateHighlight()
        {
            if (HighlightRenderer == null)
            {
                return;
            }

            float target = IsPlayerInRange ? (1.1f + 0.35f * Mathf.Sin(Time.time * 4.2f)) : 0.2f;
            _currentIntensity = Mathf.Lerp(_currentIntensity, target, Time.deltaTime * 8f);

            HighlightRenderer.GetPropertyBlock(_mpb);
            _mpb.SetColor("_EmissionColor", _highlightColor * _currentIntensity);
            HighlightRenderer.SetPropertyBlock(_mpb);
        }

        private static Color ResolveAccentColor(BaseStationActionType action)
        {
            string hex;
            switch (action)
            {
                case BaseStationActionType.RaceSelect:
                    hex = BiblePalette.TemporalVioletHex;
                    break;
                case BaseStationActionType.Armory:
                    hex = BiblePalette.GoldRewardHex;
                    break;
                case BaseStationActionType.Ranking:
                    hex = BiblePalette.ArcturianoHex;
                    break;
                case BaseStationActionType.TrainingDummy:
                    hex = BiblePalette.DangerOrangeHex;
                    break;
                default:
                    hex = BiblePalette.GreyHex;
                    break;
            }

            float r;
            float g;
            float b;
            BiblePalette.HexToRgb(hex, out r, out g, out b);
            return new Color(r, g, b, 1f);
        }
    }
}
