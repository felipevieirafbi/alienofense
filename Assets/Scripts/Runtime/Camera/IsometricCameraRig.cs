using ChronoCoalition.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ChronoCoalition.Runtime
{
    [RequireComponent(typeof(UnityEngine.Camera))]
    public class IsometricCameraRig : MonoBehaviour
    {
        private const float ChokeBlendMarginMeters = 6f;
        private const float ChokePitchDeg = 53f;
        private const float ChokeDistance = 15.7f;
        private const float ChokeLookAheadDistance = 0.85f;

        public static IsometricCameraRig ActiveInstance { get; private set; }

        public Transform Target;
        public float MinX = MapCatalog.BaseMinX;
        public float MaxX = MapCatalog.BaseMaxX;
        public float MinZ = MapCatalog.BaseMinZ;
        public float MaxZ = MapCatalog.BaseMaxZ;
        public bool UseBounds = true;
        public bool UseMobaCloseFraming = true;

        private UnityEngine.Camera _camera;
        private GreyTestController _targetPlayer;
        private CameraRigSettings _settings;
        private CameraRigState _state;
        private bool _snapped;
        private bool _hasFixedLook;
        private bool _isEra1Scene;
        private Vector3 _fixedLookTarget;
        private float _temporaryYawDeg;
        private float _effectivePitchDeg;
        private float _effectiveDistance;
        private float _shakeAmplitude;
        private float _shakeDuration;
        private float _shakeTimer;
        private float _shakeSeed;

        public float CurrentEffectivePitchDeg => _effectivePitchDeg;
        public float CurrentEffectiveDistance => _effectiveDistance;

        private void Awake()
        {
            ActiveInstance = this;
            _camera = GetComponent<UnityEngine.Camera>();
            _settings = GetActiveDefaultSettings();
            _effectivePitchDeg = _settings.PitchDeg;
            _effectiveDistance = _settings.Distance;
            _isEra1Scene = SceneManager.GetActiveScene().name == SceneNames.Era01Primitiva;
            _camera.fieldOfView = _settings.FovDeg;
        }

        private void OnEnable()
        {
            ActiveInstance = this;
            _isEra1Scene = SceneManager.GetActiveScene().name == SceneNames.Era01Primitiva;
        }

        private void OnDisable()
        {
            if (ActiveInstance == this)
            {
                ActiveInstance = null;
            }
        }

        private void OnDestroy()
        {
            if (ActiveInstance == this)
            {
                ActiveInstance = null;
            }
        }

        // Micro-shake amortecido aplicado apenas no offset final de ApplyTransform().
        public void AddShake(float amplitude, float duration)
        {
            if (_hasFixedLook || amplitude <= 0f || duration <= 0f)
            {
                return;
            }

            if (GameApp.HasInstance && GameApp.Instance.Settings != null && GameApp.Instance.Settings.ReducedFlash)
            {
                amplitude *= 0.25f;
            }

            float currentRemaining = _shakeDuration > 0.0001f ? _shakeAmplitude * (_shakeTimer / _shakeDuration) : 0f;
            if (amplitude >= currentRemaining)
            {
                _shakeAmplitude = amplitude;
                _shakeDuration = duration;
                _shakeTimer = duration;
                _shakeSeed = Time.unscaledTime * 37.3f;
            }
            else
            {
                _shakeTimer = Mathf.Max(_shakeTimer, duration * 0.5f);
            }
        }

        public void SetTemporaryFraming(float pitchDeg, float distance, float fovDeg, Vector3? fixedLookTarget = null, float yawDeg = 0f)
        {
            _settings.PitchDeg = pitchDeg;
            _settings.Distance = distance;
            _settings.FovDeg = fovDeg;
            _hasFixedLook = fixedLookTarget.HasValue;
            _fixedLookTarget = fixedLookTarget.HasValue ? fixedLookTarget.Value : Vector3.zero;
            _temporaryYawDeg = yawDeg;
            if (_hasFixedLook)
            {
                _shakeTimer = 0f;
                _shakeAmplitude = 0f;
            }
            SnapToActiveTarget();
        }

        public void ClearTemporaryFraming()
        {
            _settings = GetActiveDefaultSettings();
            _hasFixedLook = false;
            _temporaryYawDeg = 0f;
            SnapToTarget();
        }

        private CameraRigSettings GetActiveDefaultSettings()
        {
            CameraRigSettings s = CameraRigSettings.Default;
            if (UseMobaCloseFraming)
            {
                s.PitchDeg = MapCatalog.MobaGameplayPitchDeg;
                s.Distance = MapCatalog.MobaGameplayDistance;
                s.FovDeg = MapCatalog.MobaGameplayFovDeg;
                s.SmoothTime = 0.14f;
                s.LookAheadDistance = 1.45f;
            }
            else
            {
                s.PitchDeg = MapCatalog.CameraPitchDeg;
                s.Distance = MapCatalog.CameraDistance;
                s.FovDeg = MapCatalog.CameraFovDeg;
            }

            return s;
        }

        private void SnapToActiveTarget()
        {
            if (_hasFixedLook)
            {
                CameraBounds openBounds = new CameraBounds(-10000f, 10000f, -10000f, 10000f);
                _effectivePitchDeg = _settings.PitchDeg;
                _effectiveDistance = _settings.Distance;
                CameraRigStepper.Snap(ref _state, _fixedLookTarget.x, _fixedLookTarget.y, _fixedLookTarget.z, in openBounds, in _settings);
                if (Mathf.Abs(_temporaryYawDeg) > 0.001f)
                {
                    float horiz = -(_state.PosZ - _state.LookZ);
                    float yawRad = _temporaryYawDeg * Mathf.Deg2Rad;
                    _state.PosX = _state.LookX + Mathf.Sin(yawRad) * horiz;
                    _state.PosZ = _state.LookZ - Mathf.Cos(yawRad) * horiz;
                }
                ApplyTransform();
                _snapped = true;
                return;
            }

            SnapToTarget();
        }

        private void Start()
        {
            FindTargetIfNeeded();
            if (Target != null)
            {
                SnapToTarget();
            }
        }

        public void SetBounds(float minX, float maxX, float minZ, float maxZ, bool useBounds = true)
        {
            MinX = minX;
            MaxX = maxX;
            MinZ = minZ;
            MaxZ = maxZ;
            UseBounds = useBounds;
        }

        public void SnapToTarget()
        {
            FindTargetIfNeeded();
            if (Target == null)
            {
                return;
            }

            CameraBounds bounds = BuildActiveBounds();
            Vector3 p = Target.position;
            CameraRigSettings effective = BuildEffectiveSettings(p.z);
            CameraRigStepper.Snap(ref _state, p.x, p.y, p.z, in bounds, in effective);
            ApplyTransform();
            _snapped = true;
        }

        private void LateUpdate()
        {
            if (_hasFixedLook)
            {
                ApplyTransform();
                return;
            }

            if (Target == null)
            {
                FindTargetIfNeeded();
                if (Target == null)
                {
                    return;
                }
            }

            if (!_snapped)
            {
                SnapToTarget();
                return;
            }

            float dt = Time.deltaTime;
            if (dt <= 0f)
            {
                return;
            }

            if (_shakeTimer > 0f)
            {
                _shakeTimer = Mathf.Max(0f, _shakeTimer - dt);
            }

            Vector2 moveDir = _targetPlayer != null ? _targetPlayer.CurrentMoveDirection : Vector2.zero;
            CameraBounds bounds = BuildActiveBounds();
            Vector3 p = Target.position;
            CameraRigSettings effective = BuildEffectiveSettings(p.z);
            CameraRigStepper.Step(ref _state, p.x, p.y, p.z, moveDir.x, moveDir.y, dt, in bounds, in effective);
            ApplyTransform();
        }

        private CameraRigSettings BuildEffectiveSettings(float targetZ)
        {
            CameraRigSettings s = _settings;
            if (!_hasFixedLook && UseMobaCloseFraming && _isEra1Scene)
            {
                float chokeT = ComputeChokepointBlend(targetZ);
                s.PitchDeg = Mathf.Lerp(_settings.PitchDeg, ChokePitchDeg, chokeT);
                s.Distance = Mathf.Lerp(_settings.Distance, ChokeDistance, chokeT);
                s.LookAheadDistance = Mathf.Lerp(_settings.LookAheadDistance, ChokeLookAheadDistance, chokeT);
            }

            _effectivePitchDeg = s.PitchDeg;
            _effectiveDistance = s.Distance;
            return s;
        }

        private static float ComputeChokepointBlend(float z)
        {
            float startZ = MapCatalog.ChokepointStartZ;
            float endZ = MapCatalog.ChokepointEndZ;
            float enterStart = startZ - ChokeBlendMarginMeters;
            float exitEnd = endZ + ChokeBlendMarginMeters;

            if (z <= enterStart || z >= exitEnd)
            {
                return 0f;
            }

            if (z < startZ)
            {
                return Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(enterStart, startZ, z));
            }

            if (z <= endZ)
            {
                return 1f;
            }

            return Mathf.SmoothStep(1f, 0f, Mathf.InverseLerp(endZ, exitEnd, z));
        }

        private void FindTargetIfNeeded()
        {
            if (Target == null)
            {
                GreyTestController player = FindFirstObjectByType<GreyTestController>();
                if (player != null)
                {
                    Target = player.transform;
                    _targetPlayer = player;
                }
            }
            else if (_targetPlayer == null)
            {
                _targetPlayer = Target.GetComponent<GreyTestController>();
            }
        }

        private CameraBounds BuildActiveBounds()
        {
            if (UseBounds)
            {
                return new CameraBounds(MinX, MaxX, MinZ, MaxZ);
            }

            return new CameraBounds(-10000f, 10000f, -10000f, 10000f);
        }

        private void ApplyTransform()
        {
            Vector3 pos = new Vector3(_state.PosX, _state.PosY, _state.PosZ);
            Vector3 look = new Vector3(_state.LookX, _state.LookY, _state.LookZ);

            if (!_hasFixedLook && _shakeTimer > 0f && _shakeDuration > 0.0001f)
            {
                float norm = Mathf.Clamp01(_shakeTimer / _shakeDuration);
                float damped = _shakeAmplitude * norm * norm;
                float t = (_shakeDuration - _shakeTimer) * 48f + _shakeSeed;
                float ox = Mathf.Sin(t * 1.13f) * damped;
                float oy = Mathf.Cos(t * 1.71f) * (damped * 0.45f);
                float oz = Mathf.Sin(t * 2.09f) * (damped * 0.65f);
                pos.x += ox;
                pos.y += oy;
                pos.z += oz;
                look.x += ox * 0.6f;
                look.z += oz * 0.6f;
            }

            transform.position = pos;

            Vector3 dir = look - pos;
            if (dir.sqrMagnitude > 0.0001f)
            {
                transform.rotation = Quaternion.LookRotation(dir.normalized, Vector3.up);
            }

            if (_camera != null && Mathf.Abs(_camera.fieldOfView - _settings.FovDeg) > 0.01f)
            {
                _camera.fieldOfView = _settings.FovDeg;
            }
        }
    }
}
