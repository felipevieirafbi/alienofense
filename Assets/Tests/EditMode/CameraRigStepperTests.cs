using System;
using ChronoCoalition.Core;
using NUnit.Framework;

namespace ChronoCoalition.Tests.EditMode
{
    public sealed class CameraRigStepperTests
    {
        private const float FixedDt = 1f / 60f;

        [Test]
        public void Snap_PositionsCameraAtCanonicalPitchAndDistance()
        {
            CameraRigSettings settings = CameraRigSettings.Default;
            CameraBounds bounds = new CameraBounds(-18f, 18f, -24f, 183f);
            CameraRigState state = default(CameraRigState);

            CameraRigStepper.Snap(ref state, 2f, 0f, 20f, in bounds, in settings);

            Assert.AreEqual(2f, state.LookX, 0.001f);
            Assert.AreEqual(0f, state.LookY, 0.001f);
            Assert.AreEqual(20f, state.LookZ, 0.001f);

            float dx = state.PosX - state.LookX;
            float dy = state.PosY - state.LookY;
            float dz = state.PosZ - state.LookZ;
            float distance = (float)Math.Sqrt(dx * dx + dy * dy + dz * dz);
            float horizontal = (float)Math.Sqrt(dx * dx + dz * dz);
            float pitchDeg = (float)(Math.Atan2(dy, horizontal) * 180.0 / Math.PI);

            Assert.Less(dz, 0f, "Camera deve ficar ao sul (-Z) olhando para o norte (+Z).");
            Assert.AreEqual(18f, distance, 0.01f);
            Assert.AreEqual(52f, pitchDeg, 0.05f);
        }

        [Test]
        public void Snap_ClampsLookTargetInsideBounds()
        {
            CameraRigSettings settings = CameraRigSettings.Default;
            CameraBounds bounds = new CameraBounds(-10f, 10f, -20f, 50f);
            CameraRigState state = default(CameraRigState);

            CameraRigStepper.Snap(ref state, 99f, 0f, -99f, in bounds, in settings);

            Assert.AreEqual(10f, state.LookX, 0.001f);
            Assert.AreEqual(-20f, state.LookZ, 0.001f);
        }

        [Test]
        public void Step_FollowsTargetSmoothlyAndAppliesLookAhead()
        {
            CameraRigSettings settings = CameraRigSettings.Default;
            CameraBounds bounds = new CameraBounds(-18f, 18f, -24f, 183f);
            CameraRigState state = default(CameraRigState);

            CameraRigStepper.Snap(ref state, 0f, 0f, 0f, in bounds, in settings);

            CameraRigStepper.Step(ref state, 0f, 0f, 10f, 0f, 1f, FixedDt, in bounds, in settings);
            Assert.Greater(state.LookZ, 0f);
            Assert.Less(state.LookZ, 10f + settings.LookAheadDistance);

            for (int i = 0; i < 120; i++)
            {
                CameraRigStepper.Step(ref state, 0f, 0f, 10f, 0f, 1f, FixedDt, in bounds, in settings);
            }

            Assert.AreEqual(10f + settings.LookAheadDistance, state.LookZ, 0.05f);
        }

        [Test]
        public void Step_ClampsLookAheadInsideBounds()
        {
            CameraRigSettings settings = CameraRigSettings.Default;
            CameraBounds bounds = new CameraBounds(-18f, 18f, -24f, 183f);
            CameraRigState state = default(CameraRigState);

            CameraRigStepper.Snap(ref state, 17.5f, 0f, 182.5f, in bounds, in settings);

            for (int i = 0; i < 60; i++)
            {
                CameraRigStepper.Step(ref state, 25f, 0f, 200f, 1f, 1f, FixedDt, in bounds, in settings);
            }

            Assert.LessOrEqual(state.LookX, bounds.MaxX + 0.0001f);
            Assert.LessOrEqual(state.LookZ, bounds.MaxZ + 0.0001f);
            Assert.AreEqual(bounds.MaxX, state.LookX, 0.01f);
            Assert.AreEqual(bounds.MaxZ, state.LookZ, 0.01f);
        }
    }
}
