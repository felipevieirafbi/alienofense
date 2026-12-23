using System;

namespace ChronoCoalition.Core
{
    public struct MovementTuning
    {
        public float MaxSpeed;
        public float Acceleration;
        public float Deceleration;
        public float ReverseTurnMultiplier;
        public float Deadzone;
        public float TurnSpeedDeg;
        public float MaxBankDeg;

        public static MovementTuning Default
        {
            get
            {
                return new MovementTuning
                {
                    MaxSpeed = 6.0f,
                    Acceleration = 52.0f,
                    Deceleration = 68.0f,
                    ReverseTurnMultiplier = 1.45f,
                    Deadzone = 0.10f,
                    TurnSpeedDeg = 720.0f,
                    MaxBankDeg = 9.0f
                };
            }
        }
    }

    public struct MovementState
    {
        public float VelX;
        public float VelZ;
        public float FacingYawDeg;
        public float BankPitchDeg;
        public float BankRollDeg;

        public float Speed
        {
            get { return (float)Math.Sqrt((double)VelX * VelX + (double)VelZ * VelZ); }
        }
    }

    public static class MovementStepper
    {
        private const float RadToDeg = 57.2957795f;
        private const float DegToRad = 0.0174532925f;

        public static void Step(ref MovementState state, float inputX, float inputZ, float dt, in MovementTuning tuning)
        {
            if (dt <= 0f || float.IsNaN(dt) || float.IsInfinity(dt))
            {
                return;
            }

            if (float.IsNaN(inputX) || float.IsInfinity(inputX))
            {
                inputX = 0f;
            }

            if (float.IsNaN(inputZ) || float.IsInfinity(inputZ))
            {
                inputZ = 0f;
            }

            float maxSpeed = tuning.MaxSpeed > 0f ? tuning.MaxSpeed : 0f;
            float inputMag = (float)Math.Sqrt((double)inputX * inputX + (double)inputZ * inputZ);
            bool hasInput = inputMag >= tuning.Deadzone && inputMag > 1e-6f;

            float normX = 0f;
            float normZ = 0f;
            if (hasInput)
            {
                if (inputMag > 1f)
                {
                    normX = inputX / inputMag;
                    normZ = inputZ / inputMag;
                }
                else
                {
                    normX = inputX;
                    normZ = inputZ;
                }
            }

            float targetVx = normX * maxSpeed;
            float targetVz = normZ * maxSpeed;

            float rate;
            if (!hasInput)
            {
                rate = tuning.Deceleration > 0f ? tuning.Deceleration : 0f;
            }
            else
            {
                rate = tuning.Acceleration > 0f ? tuning.Acceleration : 0f;
                float currentSpeedSq = state.VelX * state.VelX + state.VelZ * state.VelZ;
                if (currentSpeedSq > 0.0001f)
                {
                    float dot = state.VelX * normX + state.VelZ * normZ;
                    if (dot < 0f)
                    {
                        float revMult = tuning.ReverseTurnMultiplier > 1f ? tuning.ReverseTurnMultiplier : 1f;
                        rate *= revMult;
                    }
                }
            }

            float dvx = targetVx - state.VelX;
            float dvz = targetVz - state.VelZ;
            float dist = (float)Math.Sqrt((double)dvx * dvx + (double)dvz * dvz);
            float maxDelta = rate * dt;

            if (dist <= maxDelta || dist < 1e-6f)
            {
                state.VelX = targetVx;
                state.VelZ = targetVz;
            }
            else
            {
                float scale = maxDelta / dist;
                state.VelX += dvx * scale;
                state.VelZ += dvz * scale;
            }

            if (!hasInput && (state.VelX * state.VelX + state.VelZ * state.VelZ) < 1e-8f)
            {
                state.VelX = 0f;
                state.VelZ = 0f;
            }

            if (hasInput)
            {
                float targetYaw = (float)Math.Atan2(normX, normZ) * RadToDeg;
                state.FacingYawDeg = MoveTowardsAngle(state.FacingYawDeg, targetYaw, Math.Max(0f, tuning.TurnSpeedDeg) * dt);
            }

            float yawRad = state.FacingYawDeg * DegToRad;
            float fwdX = (float)Math.Sin(yawRad);
            float fwdZ = (float)Math.Cos(yawRad);
            float rightX = (float)Math.Cos(yawRad);
            float rightZ = -(float)Math.Sin(yawRad);

            float targetPitch = 0f;
            float targetRoll = 0f;
            if (maxSpeed > 1e-4f && tuning.MaxBankDeg > 0f)
            {
                float localFwd = Clamp((state.VelX * fwdX + state.VelZ * fwdZ) / maxSpeed, -1f, 1f);
                float localRight = Clamp((state.VelX * rightX + state.VelZ * rightZ) / maxSpeed, -1f, 1f);
                targetPitch = localFwd * tuning.MaxBankDeg;
                targetRoll = -localRight * tuning.MaxBankDeg;
            }

            float blend = 1f - (float)Math.Exp(-14.0 * dt);
            state.BankPitchDeg += (targetPitch - state.BankPitchDeg) * blend;
            state.BankRollDeg += (targetRoll - state.BankRollDeg) * blend;

            if (!hasInput && state.VelX == 0f && state.VelZ == 0f)
            {
                if (Math.Abs(state.BankPitchDeg) < 0.01f)
                {
                    state.BankPitchDeg = 0f;
                }

                if (Math.Abs(state.BankRollDeg) < 0.01f)
                {
                    state.BankRollDeg = 0f;
                }
            }
        }

        private static float MoveTowardsAngle(float currentDeg, float targetDeg, float maxDeltaDeg)
        {
            float delta = DeltaAngle(currentDeg, targetDeg);
            if (Math.Abs(delta) <= maxDeltaDeg)
            {
                return NormalizeAngle360(targetDeg);
            }

            float sign = delta >= 0f ? 1f : -1f;
            return NormalizeAngle360(currentDeg + sign * maxDeltaDeg);
        }

        private static float DeltaAngle(float currentDeg, float targetDeg)
        {
            float diff = (targetDeg - currentDeg) % 360f;
            if (diff > 180f)
            {
                diff -= 360f;
            }
            else if (diff < -180f)
            {
                diff += 360f;
            }

            return diff;
        }

        private static float NormalizeAngle360(float angleDeg)
        {
            float mod = angleDeg % 360f;
            if (mod < 0f)
            {
                mod += 360f;
            }

            return mod;
        }

        private static float Clamp(float value, float min, float max)
        {
            if (value < min)
            {
                return min;
            }

            if (value > max)
            {
                return max;
            }

            return value;
        }
    }
}
