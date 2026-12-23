using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace ChronoCoalition.Runtime
{
    public class PcInputSource : IPlayerInputSource
    {
        private readonly Transform _playerTransform;

        public Vector2 MoveInput
        {
            get
            {
                Vector2 move = ReadKeyboardMove();
                if (move.sqrMagnitude > 0.001f)
                {
                    return move.sqrMagnitude > 1f ? move.normalized : move;
                }

                return ReadRightMouseMove();
            }
        }

        public bool InteractPressed
        {
            get
            {
                Keyboard kb = Keyboard.current;
                return kb != null && kb.eKey.wasPressedThisFrame;
            }
        }

        public bool ReturnPressed
        {
            get
            {
                Keyboard kb = Keyboard.current;
                return kb != null && kb.bKey.wasPressedThisFrame;
            }
        }

        public bool CancelPressed
        {
            get
            {
                Keyboard kb = Keyboard.current;
                return kb != null && kb.escapeKey.wasPressedThisFrame;
            }
        }

        public bool SkillQPressed
        {
            get
            {
                Keyboard kb = Keyboard.current;
                return kb != null && kb.qKey.wasPressedThisFrame;
            }
        }

        public int DraftChoicePressed
        {
            get
            {
                Keyboard kb = Keyboard.current;
                if (kb == null)
                {
                    return 0;
                }

                if (kb.digit1Key.wasPressedThisFrame || kb.numpad1Key.wasPressedThisFrame)
                {
                    return 1;
                }

                if (kb.digit2Key.wasPressedThisFrame || kb.numpad2Key.wasPressedThisFrame)
                {
                    return 2;
                }

                if (kb.digit3Key.wasPressedThisFrame || kb.numpad3Key.wasPressedThisFrame)
                {
                    return 3;
                }

                return 0;
            }
        }

        public PcInputSource(Transform playerTransform = null)
        {
            _playerTransform = playerTransform;
        }

        private static Vector2 ReadKeyboardMove()
        {
            Keyboard kb = Keyboard.current;
            if (kb == null)
            {
                return Vector2.zero;
            }

            float x = 0f;
            float y = 0f;

            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed)
            {
                x -= 1f;
            }
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed)
            {
                x += 1f;
            }
            if (kb.sKey.isPressed || kb.downArrowKey.isPressed)
            {
                y -= 1f;
            }
            if (kb.wKey.isPressed || kb.upArrowKey.isPressed)
            {
                y += 1f;
            }

            return new Vector2(x, y);
        }

        private Vector2 ReadRightMouseMove()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null || !mouse.rightButton.isPressed)
            {
                return Vector2.zero;
            }

            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                return Vector2.zero;
            }

            UnityEngine.Camera cam = UnityEngine.Camera.main;
            if (cam == null || _playerTransform == null)
            {
                return Vector2.zero;
            }

            Vector2 screenPos = mouse.position.ReadValue();
            Ray ray = cam.ScreenPointToRay(new Vector3(screenPos.x, screenPos.y, 0f));
            Plane groundPlane = new Plane(Vector3.up, new Vector3(0f, 0f, 0f));

            float enter;
            if (!groundPlane.Raycast(ray, out enter))
            {
                return Vector2.zero;
            }

            Vector3 hitPoint = ray.GetPoint(enter);
            Vector3 playerPos = _playerTransform.position;
            Vector2 delta = new Vector2(hitPoint.x - playerPos.x, hitPoint.z - playerPos.z);

            if (delta.magnitude < 0.35f)
            {
                return Vector2.zero;
            }

            return delta.normalized;
        }
    }
}
