using UnityEngine;

namespace ChronoCoalition.Runtime
{
    public class AmbientFloatSpin : MonoBehaviour
    {
        public float SpinSpeedDegPerSec = 32f;
        public Vector3 SpinAxis = Vector3.up;
        public float BobAmplitude = 0.12f;
        public float BobSpeed = 1.6f;
        public float PhaseOffset;

        private Vector3 _baseLocalPosition;

        private void Awake()
        {
            _baseLocalPosition = transform.localPosition;
        }

        private void Update()
        {
            if (Mathf.Abs(SpinSpeedDegPerSec) > 0.01f)
            {
                transform.Rotate(SpinAxis, SpinSpeedDegPerSec * Time.deltaTime, Space.Self);
            }

            if (BobAmplitude > 0.0001f)
            {
                float y = Mathf.Sin(Time.time * BobSpeed + PhaseOffset) * BobAmplitude;
                transform.localPosition = _baseLocalPosition + new Vector3(0f, y, 0f);
            }
        }
    }
}
