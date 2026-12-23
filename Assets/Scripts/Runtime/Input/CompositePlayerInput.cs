using UnityEngine;

namespace ChronoCoalition.Runtime
{
    public class CompositePlayerInput : MonoBehaviour, IPlayerInputSource
    {
        private PcInputSource _pcInput;
        private VirtualJoystickUI _joystick;
        private Vector2? _overrideMove;
        private bool _pendingInteract;
        private bool _pendingReturn;
        private bool _pendingCancel;
        private bool _pendingSkillQ;
        private int _pendingDraftChoice;

        public Vector2 MoveInput
        {
            get
            {
                if (_overrideMove.HasValue)
                {
                    Vector2 ov = _overrideMove.Value;
                    return ov.sqrMagnitude > 1f ? ov.normalized : ov;
                }

                if (_joystick != null && _joystick.IsActive && _joystick.Value.sqrMagnitude > 0.01f)
                {
                    return _joystick.Value;
                }

                if (_pcInput == null)
                {
                    _pcInput = new PcInputSource(transform);
                }

                return _pcInput.MoveInput;
            }
        }

        public bool InteractPressed
        {
            get
            {
                bool result = _pendingInteract || (_pcInput != null && _pcInput.InteractPressed);
                _pendingInteract = false;
                return result;
            }
        }

        public bool ReturnPressed
        {
            get
            {
                bool result = _pendingReturn || (_pcInput != null && _pcInput.ReturnPressed);
                _pendingReturn = false;
                return result;
            }
        }

        public bool CancelPressed
        {
            get
            {
                bool result = _pendingCancel || (_pcInput != null && _pcInput.CancelPressed);
                _pendingCancel = false;
                return result;
            }
        }

        public bool SkillQPressed
        {
            get
            {
                bool result = _pendingSkillQ || (_pcInput != null && _pcInput.SkillQPressed);
                _pendingSkillQ = false;
                return result;
            }
        }

        public int DraftChoicePressed
        {
            get
            {
                int result = _pendingDraftChoice;
                _pendingDraftChoice = 0;
                if (result >= 1 && result <= 3)
                {
                    return result;
                }

                return _pcInput != null ? _pcInput.DraftChoicePressed : 0;
            }
        }

        public bool HasOverride => _overrideMove.HasValue;

        private void Awake()
        {
            _pcInput = new PcInputSource(transform);
        }

        public void SetVirtualJoystick(VirtualJoystickUI joystick)
        {
            _joystick = joystick;
        }

        public void SetOverride(Vector2? move)
        {
            _overrideMove = move;
        }

        public void ClearOverride()
        {
            _overrideMove = null;
        }

        public void QueueInteract()
        {
            _pendingInteract = true;
        }

        public void QueueReturn()
        {
            _pendingReturn = true;
        }

        public void QueueCancel()
        {
            _pendingCancel = true;
        }

        public void QueueSkillQ()
        {
            _pendingSkillQ = true;
        }

        public void QueueDraftChoice(int slot1To3)
        {
            if (slot1To3 >= 1 && slot1To3 <= 3)
            {
                _pendingDraftChoice = slot1To3;
            }
        }
    }
}
