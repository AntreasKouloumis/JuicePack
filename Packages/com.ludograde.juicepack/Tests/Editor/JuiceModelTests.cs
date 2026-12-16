using NUnit.Framework;

namespace LudoGrade.JuicePack.Tests
{
    public sealed class JuiceModelTests
    {
        [TearDown]
        public void ResetSettings() => JuiceSettings.ResetToDefaults();

        [Test]
        public void Trauma_ClampsToOne()
        {
            TraumaModel model = new();
            model.Add(0.7f);
            model.Add(0.7f);

            Assert.AreEqual(1f, model.Trauma, 0.0001f);
        }

        [Test]
        public void Trauma_DecaysLinearlyToZero()
        {
            TraumaModel model = new() { DecayPerSecond = 1f };
            model.Add(0.5f);

            model.Tick(0.2f);
            Assert.AreEqual(0.3f, model.Trauma, 0.0001f);

            model.Tick(10f);
            Assert.AreEqual(0f, model.Trauma, 0.0001f);
        }

        [Test]
        public void Shake_IsTraumaToThePower()
        {
            TraumaModel model = new() { Exponent = 2f };
            model.Add(0.5f);

            Assert.AreEqual(0.25f, model.Shake, 0.0001f);
        }

        [Test]
        public void Trauma_IgnoresNegativeAndNaN()
        {
            TraumaModel model = new();
            model.Add(-1f);
            model.Add(float.NaN);

            Assert.AreEqual(0f, model.Trauma, 0.0001f);
        }

        [Test]
        public void Hitstop_FreezesThenRestoresThePreviousScale()
        {
            HitstopModel model = new();
            Assert.IsTrue(model.Request(0.1f, 0.5f));

            Assert.AreEqual(0f, model.Tick(0.05f), 0.0001f);
            Assert.IsTrue(model.Active);
            Assert.AreEqual(0.5f, model.Tick(0.06f), 0.0001f);
            Assert.IsFalse(model.Active);
        }

        [Test]
        public void Hitstop_OverlapsExtendToTheLongestInsteadOfStacking()
        {
            HitstopModel model = new();
            model.Request(0.1f, 1f);
            model.Tick(0.05f);

            model.Request(0.02f, 0f);
            Assert.AreEqual(0.05f, model.Remaining, 0.0001f);

            model.Request(0.2f, 0f);
            Assert.AreEqual(0.2f, model.Remaining, 0.0001f);
            Assert.AreEqual(1f, model.RestoreScale, 0.0001f);
        }

        [Test]
        public void Hitstop_FollowsTheRecoveryCurve()
        {
            HitstopModel model = new();
            model.Request(1f, 1f);

            Assert.AreEqual(0.5f, model.Tick(0.5f, progress => progress), 0.0001f);
        }

        [Test]
        public void Hitstop_DisabledSetting_SkipsTheFreeze()
        {
            JuiceSettings.HitstopEnabled = false;
            HitstopModel model = new();

            Assert.IsFalse(model.Request(0.1f, 1f));
            Assert.IsFalse(model.Active);
        }

        [TestCase(SquashAxis.X)]
        [TestCase(SquashAxis.Y)]
        [TestCase(SquashAxis.Z)]
        public void Squash_KeepsVolume(SquashAxis axis)
        {
            (float x, float y, float z) = SquashMath.VolumePreserving(axis, 1.4f);

            Assert.AreEqual(1f, x * y * z, 0.0001f);
        }

        [Test]
        public void Squash_StretchesTheChosenAxis()
        {
            (float x, float y, float z) = SquashMath.VolumePreserving(SquashAxis.Y, 1.5f);

            Assert.AreEqual(1.5f, y, 0.0001f);
            Assert.AreEqual(x, z, 0.0001f);
        }

        [Test]
        public void Pulse_StartsAtAmountAndSettles()
        {
            Assert.AreEqual(1.3f, SquashMath.Pulse(0.3f, 0f), 0.0001f);
            Assert.AreEqual(1f, SquashMath.Pulse(0.3f, 2f), 0.001f);
            Assert.IsTrue(SquashMath.Settled(0.3f, 2f));
            Assert.IsFalse(SquashMath.Settled(0.3f, 0.05f));
        }

        [TestCase(-1f, 0f)]
        [TestCase(0.4f, 0.4f)]
        [TestCase(3f, 1f)]
        [TestCase(float.NaN, 0f)]
        public void Settings_Clamp(float value, float expected)
        {
            JuiceSettings.ShakeScale = value;

            Assert.AreEqual(expected, JuiceSettings.ShakeScale, 0.0001f);
        }
    }
}
