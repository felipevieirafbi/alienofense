using System;

namespace ChronoCoalition.Core
{
    public struct CameraRigSettings
    {
        public float PitchDeg;
        public float Distance;
        public float FovDeg;
        public float SmoothTime;
        public float LookAheadDistance;

        public static CameraRigSettings Default
        {
            get
            {
                return new CameraRigSettings
                {
                    PitchDeg = MapCatalog.CameraPitchDeg,
                    Distance = MapCatalog.CameraDistance,
                    FovDeg = MapCatalog.CameraFovDeg,
                    SmoothTime = 0.14f,
                    LookAheadDistance = 1.2f
                };
            }
        }
    }

    public struct CameraBounds
    {
        public float MinX;
        public float MaxX;
        public float MinZ;
        public float MaxZ;

        public CameraBounds(float minX, float maxX, float minZ, float maxZ)
        {
            if (minX <= maxX)
            {
                MinX = minX;
                MaxX = maxX;
            }
            else
            {
                MinX = maxX;
                MaxX = minX;
            }

            if (minZ <= maxZ)
            {
                MinZ = minZ;
                MaxZ = maxZ;
            }
            else
            {
                MinZ = maxZ;
                MaxZ = minZ;
            }
        }
    }

    public struct CameraRigState
    {
        public float PosX;
        public float PosY;
        public float PosZ;
        public float LookX;
        public float LookY;
        public float LookZ;
        public float VelX;
        public float VelY;
        public float VelZ;
    }

    public static class CameraRigStepper
    {
        private const float DegToRad = 0.0174532925f;

        public static void Snap(
            ref CameraRigState state,
            float targetX,
            float targetY,
            float targetZ,
            in CameraBounds bounds,
            in CameraRigSettings settings)
        {
            state.LookX = Clamp(targetX, bounds.MinX, bounds.MaxX);
            state.LookY = targetY;
            state.LookZ = Clamp(targetZ, bounds.MinZ, bounds.MaxZ);
            state.VelX = 0f;
            state.VelY = 0f;
            state.VelZ = 0f;
            ApplyCameraOffset(ref state, settings);
        }

        public static void Step(
            ref CameraRigState state,
            float targetX,
            float targetY,
            float targetZ,
            float moveDirX,
            float moveDirZ,
            float dt,
            in CameraBounds bounds,
            in CameraRigSettings settings)
        {
            if (dt <= 0f || float.IsNaN(dt) || float.IsInfinity(dt))
            {
                return;
            }

            if (float.IsNaN(moveDirX) || float.IsInfinity(moveDirX))
            {
                moveDirX = 0f;
            }

            if (float.IsNaN(moveDirZ) || float.IsInfinity(moveDirZ))
            {
                moveDirZ = 0f;
            }

            float dirMag = (float)Math.Sqrt((double)moveDirX * moveDirX + (double)moveDirZ * moveDirZ);
            float aheadX = 0f;
            float aheadZ = 0f;
            if (dirMag > 1e-4f && settings.LookAheadDistance > 0f)
            {
                float scale = dirMag > 1f ? settings.LookAheadDistance / dirMag : settings.LookAheadDistance;
                aheadX = moveDirX * scale;
                aheadZ = moveDirZ * scale;
            }

            float desiredLookX = Clamp(targetX + aheadX, bounds.MinX, bounds.MaxX);
            float desiredLookY = targetY;
            float desiredLookZ = Clamp(targetZ + aheadZ, bounds.MinZ, bounds.MaxZ);

            if (settings.SmoothTime <= 0.0001f)
            {
                state.LookX = desiredLookX;
                state.LookY = desiredLookY;
                state.LookZ = desiredLookZ;
                state.VelX = 0f;
                state.VelY = 0f;
                state.VelZ = 0f;
            }
            else
            {
                state.LookX = SmoothDamp(state.LookX, desiredLookX, ref state.VelX, settings.SmoothTime, dt);
                state.LookY = SmoothDamp(state.LookY, desiredLookY, ref state.VelY, settings.SmoothTime, dt);
                state.LookZ = SmoothDamp(state.LookZ, desiredLookZ, ref state.VelZ, settings.SmoothTime, dt);
                state.LookX = Clamp(state.LookX, bounds.MinX, bounds.MaxX);
                state.LookZ = Clamp(state.LookZ, bounds.MinZ, bounds.MaxZ);
            }

            ApplyCameraOffset(ref state, settings);
        }

        private static void ApplyCameraOffset(ref CameraRigState state, in CameraRigSettings settings)
        {
            float clampedPitch = Clamp(settings.PitchDeg, 1f, 89f);
            float dist = settings.Distance > 0.01f ? settings.Distance : 0.01f;
            float pitchRad = clampedPitch * DegToRad;

            // Camera ao sul (-Z) olhando para o norte (+Z) com inclinacao PitchDeg
            float offsetY = (float)Math.Sin(pitchRad) * dist;
            float offsetZ = -(float)Math.Cos(pitchRad) * dist;

            state.PosX = state.LookX;
            state.PosY = state.LookY + offsetY;
            state.PosZ = state.LookZ + offsetZ;
        }

        private static float SmoothDamp(float current, float target, ref float currentVelocity, float smoothTime, float dt)
        {
            float st = smoothTime > 0.0001f ? smoothTime : 0.0001f;
            float omega = 2f / st;
            float x = omega * dt;
            float exp = 1f / (1f + x + 0.48f * x * x + 0.235f * x * x * x);

            float change = current - target;
            float temp = (currentVelocity + omega * change) * dt;
            currentVelocity = (currentVelocity - omega * temp) * exp;
            float output = target + (change + temp) * exp;

            if ((target - current > 0f) == (output > target))
            {
                output = target;
                currentVelocity = (output - target) / dt;
            }

            return output;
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
