using ChronoCoalition.Core;
using NUnit.Framework;

namespace ChronoCoalition.Tests.EditMode
{
    public sealed class MovementStepperTests
    {
        private const float FixedDt = 1f / 60f;

        [Test]
        public void Deadzone_IgnoresTinyInput()
        {
            MovementTuning tuning = MovementTuning.Default;
            MovementState state = default(MovementState);

            for (int i = 0; i < 10; i++)
            {
                MovementStepper.Step(ref state, 0.05f, -0.04f, FixedDt, in tuning);
            }

            Assert.AreEqual(0f, state.Speed, 0.0001f);
            Assert.AreEqual(0f, state.BankPitchDeg, 0.0001f);
            Assert.AreEqual(0f, state.BankRollDeg, 0.0001f);
        }

        [Test]
        public void Acceleration_ReachesMaxSpeedCrisply()
        {
            MovementTuning tuning = MovementTuning.Default;
            MovementState state = default(MovementState);

            for (int i = 0; i < 10; i++)
            {
                MovementStepper.Step(ref state, 0f, 1f, FixedDt, in tuning);
            }

            Assert.AreEqual(6.0f, state.VelZ, 0.01f);
            Assert.AreEqual(0f, state.VelX, 0.001f);
            Assert.AreEqual(6.0f, state.Speed, 0.01f);
            Assert.Greater(state.BankPitchDeg, 0f);
        }

        [Test]
        public void Reversal_IsFasterThanAccelerationFromRest()
        {
            MovementTuning tuning = MovementTuning.Default;

            MovementState fromRest = default(MovementState);
            MovementStepper.Step(ref fromRest, 0f, -1f, FixedDt, in tuning);
            float accelDelta = System.Math.Abs(fromRest.VelZ);

            MovementState reversing = new MovementState { VelZ = 6.0f };
            MovementStepper.Step(ref reversing, 0f, -1f, FixedDt, in tuning);
            float reverseDelta = System.Math.Abs(6.0f - reversing.VelZ);

            Assert.Greater(reverseDelta, accelDelta);
            Assert.AreEqual(accelDelta * tuning.ReverseTurnMultiplier, reverseDelta, 0.01f);
        }

        [Test]
        public void Deceleration_StopsCleanlyAtZeroWithoutSliding()
        {
            MovementTuning tuning = MovementTuning.Default;
            MovementState state = new MovementState { VelZ = 6.0f, FacingYawDeg = 0f, BankPitchDeg = 8.0f };

            for (int i = 0; i < 30; i++)
            {
                MovementStepper.Step(ref state, 0f, 0f, FixedDt, in tuning);
            }

            Assert.AreEqual(0f, state.VelX, 0.0001f);
            Assert.AreEqual(0f, state.VelZ, 0.0001f);
            Assert.AreEqual(0f, state.Speed, 0.0001f);
            Assert.AreEqual(0f, state.BankPitchDeg, 0.1f);
        }

        [Test]
        public void DiagonalInput_IsNormalizedToMaxSpeed()
        {
            MovementTuning tuning = MovementTuning.Default;
            MovementState state = default(MovementState);

            for (int i = 0; i < 20; i++)
            {
                MovementStepper.Step(ref state, 1f, 1f, FixedDt, in tuning);
            }

            Assert.AreEqual(tuning.MaxSpeed, state.Speed, 0.01f);
            Assert.AreEqual(state.VelX, state.VelZ, 0.01f);
            Assert.AreEqual(45f, state.FacingYawDeg, 1.0f);
        }
    }
}
