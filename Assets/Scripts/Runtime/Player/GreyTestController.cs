using ChronoCoalition.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ChronoCoalition.Runtime
{
    [RequireComponent(typeof(CharacterController))]
    public class GreyTestController : MonoBehaviour
    {
        private const float Gravity = -25f;
        private const float GroundedStickVelocity = -2f;

        [SerializeField] private Transform _visualRoot;
        [SerializeField] private Transform _haloRoot;
        [SerializeField] private float _hoverAmplitude = 0.055f;
        [SerializeField] private float _hoverSpeed = 2.6f;
        [SerializeField] private float _haloSpinDegPerSec = 55f;

        private CharacterController _controller;
        private CompositePlayerInput _input;
        private MovementState _moveState;
        private MovementTuning _tuning;
        private float _verticalVelocity;
        private Vector3 _visualBaseLocalPos;
        private bool _hasVisualBase;
        private bool _isFrozen;
        private bool _isEra1Scene;
        private float _baseMoveSpeed;
        private float _moveSpeedMultiplier = 1f;
        private float? _aimOverrideYawDeg;
        private float _currentAimYawDeg;
        private bool _hasAimYawInit;

        public bool IsNearGround { get; private set; }
        public string CurrentZoneName { get; private set; }
        public Vector3 Velocity => new Vector3(_moveState.VelX, _verticalVelocity, _moveState.VelZ);
        public Vector2 CurrentMoveDirection
        {
            get
            {
                Vector2 v = new Vector2(_moveState.VelX, _moveState.VelZ);
                return v.sqrMagnitude > 0.01f ? v.normalized : Vector2.zero;
            }
        }
        public float CurrentSpeed => _moveState.Speed;
        public CompositePlayerInput InputSource => _input;

        public void SetVisualRoots(Transform visualRoot, Transform haloRoot)
        {
            _visualRoot = visualRoot;
            _haloRoot = haloRoot;
            if (_visualRoot != null)
            {
                _visualBaseLocalPos = _visualRoot.localPosition;
                _hasVisualBase = true;
            }
        }

        public void SetFrozen(bool frozen)
        {
            _isFrozen = frozen;
            if (frozen)
            {
                _moveState.VelX = 0f;
                _moveState.VelZ = 0f;
                _moveState.BankPitchDeg = 0f;
                _moveState.BankRollDeg = 0f;
            }
        }

        public void SetMoveSpeedMultiplier(float multiplier)
        {
            if (float.IsNaN(multiplier) || float.IsInfinity(multiplier))
            {
                return;
            }

            _moveSpeedMultiplier = Mathf.Clamp(multiplier, 0.25f, 3.0f);
            if (_baseMoveSpeed > 0.01f)
            {
                _tuning.MaxSpeed = _baseMoveSpeed * _moveSpeedMultiplier;
            }
        }

        public void SetAimOverrideYaw(float? yawDeg)
        {
            if (yawDeg.HasValue && (float.IsNaN(yawDeg.Value) || float.IsInfinity(yawDeg.Value)))
            {
                _aimOverrideYawDeg = null;
                return;
            }

            _aimOverrideYawDeg = yawDeg;
        }

        public void TeleportTo(Vector3 worldPos, float yawDeg = 0f)
        {
            if (_controller == null)
            {
                _controller = GetComponent<CharacterController>();
            }

            _controller.enabled = false;
            transform.position = worldPos;
            transform.rotation = Quaternion.Euler(0f, yawDeg, 0f);
            _moveState = new MovementState();
            _moveState.FacingYawDeg = yawDeg;
            _currentAimYawDeg = yawDeg;
            _hasAimYawInit = true;
            _verticalVelocity = 0f;
            _controller.enabled = true;
            UpdateZoneName();
        }

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            _controller.height = 1.45f;
            _controller.radius = 0.45f;
            _controller.stepOffset = 0.45f;
            _controller.slopeLimit = 45f;
            _controller.center = new Vector3(0f, 0.725f, 0f);

            _input = GetComponent<CompositePlayerInput>();
            if (_input == null)
            {
                _input = gameObject.AddComponent<CompositePlayerInput>();
            }

            RaceDefinition grey = BiblePalette.FindRace("grey");
            _baseMoveSpeed = grey.MoveSpeed;
            _tuning = MovementTuning.Default;
            _tuning.MaxSpeed = _baseMoveSpeed * _moveSpeedMultiplier;

            if (_visualRoot == null)
            {
                Transform found = transform.Find("VisualRoot");
                if (found != null)
                {
                    _visualRoot = found;
                }
            }

            if (_haloRoot == null)
            {
                Transform foundHalo = _visualRoot != null ? _visualRoot.Find("HaloRoot") : null;
                if (foundHalo == null)
                {
                    foundHalo = transform.Find("HaloRoot");
                }
                _haloRoot = foundHalo;
            }

            if (_visualRoot != null)
            {
                _visualBaseLocalPos = _visualRoot.localPosition;
                _hasVisualBase = true;
            }

            _isEra1Scene = SceneManager.GetActiveScene().name == SceneNames.Era01Primitiva;
            _moveState.FacingYawDeg = transform.eulerAngles.y;
            _currentAimYawDeg = _moveState.FacingYawDeg;
            _hasAimYawInit = true;
            UpdateZoneName();
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f)
            {
                return;
            }

            Vector2 moveInput = _isFrozen ? Vector2.zero : _input.MoveInput;
            MovementStepper.Step(ref _moveState, moveInput.x, moveInput.y, dt, in _tuning);

            if (_controller.isGrounded && _verticalVelocity < 0f)
            {
                _verticalVelocity = GroundedStickVelocity;
            }
            else
            {
                _verticalVelocity += Gravity * dt;
            }

            Vector3 motion = new Vector3(_moveState.VelX, _verticalVelocity, _moveState.VelZ) * dt;
            CollisionFlags flags = _controller.Move(motion);

            bool touchedFloor = (flags & CollisionFlags.Below) != 0 || _controller.isGrounded;
            IsNearGround = touchedFloor || CheckGroundProximity();

            if (touchedFloor && _verticalVelocity < 0f)
            {
                _verticalVelocity = GroundedStickVelocity;
            }

            float desiredYaw = _aimOverrideYawDeg.HasValue ? _aimOverrideYawDeg.Value : _moveState.FacingYawDeg;
            if (!_hasAimYawInit)
            {
                _currentAimYawDeg = desiredYaw;
                _hasAimYawInit = true;
            }
            else if (_aimOverrideYawDeg.HasValue)
            {
                float blend = 1f - Mathf.Exp(-18f * dt);
                _currentAimYawDeg = Mathf.LerpAngle(_currentAimYawDeg, desiredYaw, blend);
            }
            else
            {
                _currentAimYawDeg = desiredYaw;
            }

            transform.rotation = Quaternion.Euler(0f, _currentAimYawDeg, 0f);
            AnimateVisuals(dt);
            UpdateZoneName();
        }

        private void AnimateVisuals(float dt)
        {
            if (_visualRoot != null)
            {
                if (!_hasVisualBase)
                {
                    _visualBaseLocalPos = _visualRoot.localPosition;
                    _hasVisualBase = true;
                }

                float speedRatio = _tuning.MaxSpeed > 0.01f ? Mathf.Clamp01(_moveState.Speed / _tuning.MaxSpeed) : 0f;
                float bobFreq = _hoverSpeed + speedRatio * 1.4f;
                float bobOffset = Mathf.Sin(Time.time * bobFreq) * _hoverAmplitude;
                _visualRoot.localPosition = _visualBaseLocalPos + new Vector3(0f, bobOffset, 0f);
                _visualRoot.localRotation = Quaternion.Euler(_moveState.BankPitchDeg, 0f, _moveState.BankRollDeg);
            }

            if (_haloRoot != null)
            {
                _haloRoot.Rotate(Vector3.up, _haloSpinDegPerSec * dt, Space.Self);
            }
        }

        private bool CheckGroundProximity()
        {
            Vector3 origin = transform.position + Vector3.up * 0.25f;
            return Physics.Raycast(origin, Vector3.down, 0.45f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        }

        private void UpdateZoneName()
        {
            if (_isEra1Scene)
            {
                CurrentZoneName = MapCatalog.DescribeEra1Zone(transform.position.z);
            }
            else
            {
                CurrentZoneName = "Base da Coalizão";
            }
        }
    }
}
