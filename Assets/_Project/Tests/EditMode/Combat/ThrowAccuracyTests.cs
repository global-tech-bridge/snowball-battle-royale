using NUnit.Framework;
using SnowballBattleRoyale.Domain;
using UnityEngine;

namespace SnowballBattleRoyale.Tests.EditMode.Combat
{
    public sealed class ThrowAccuracyTests
    {
        private ThrowAccuracy _accuracy;

        [SetUp]
        public void SetUp()
        {
            _accuracy = new ThrowAccuracy(coldThreshold: 25f, spreadAtThreshold: 1.5f, spreadAtMaxCold: 6f);
        }

        [TestCase(0f)]
        [TestCase(10f)]
        [TestCase(24.9f)]
        public void BelowTheColdThreshold_ThrowsAreExact(float cold)
        {
            Assert.That(_accuracy.SpreadDegrees(cold), Is.EqualTo(0f));
        }

        [Test]
        public void AtTheThreshold_SpreadKicksIn()
        {
            Assert.That(_accuracy.SpreadDegrees(25f), Is.EqualTo(1.5f).Within(1e-4f));
        }

        [Test]
        public void SpreadGrowsWithCold()
        {
            Assert.That(_accuracy.SpreadDegrees(50f), Is.GreaterThan(_accuracy.SpreadDegrees(30f)));
            Assert.That(_accuracy.SpreadDegrees(100f), Is.EqualTo(6f).Within(1e-4f));
        }

        [Test]
        public void ColdAboveOneHundred_IsTreatedAsMax()
        {
            Assert.That(_accuracy.SpreadDegrees(250f), Is.EqualTo(6f).Within(1e-4f));
        }

        [Test]
        public void Deviate_WithZeroSpread_KeepsTheDirection()
        {
            Vector3 aim = new Vector3(0.3f, 0.2f, 1f).normalized;

            Vector3 result = ThrowAccuracy.Deviate(aim, 0f, 0.7f, 0.3f);

            Assert.That(Vector3.Angle(aim, result), Is.LessThan(1e-3f));
        }

        [Test]
        public void Deviate_StaysInsideTheSpreadCone()
        {
            Vector3 aim = Vector3.forward;
            var random = new System.Random(1);

            for (int i = 0; i < 500; i++)
            {
                Vector3 result = ThrowAccuracy.Deviate(aim, 5f, (float)random.NextDouble(), (float)random.NextDouble());
                Assert.That(Vector3.Angle(aim, result), Is.LessThanOrEqualTo(5.001f));
                Assert.That(result.magnitude, Is.EqualTo(1f).Within(1e-4f));
            }
        }

        [Test]
        public void Deviate_ReachesTheEdgeOfTheCone()
        {
            Vector3 result = ThrowAccuracy.Deviate(Vector3.forward, 5f, radius01: 1f, angle01: 0.25f);

            Assert.That(Vector3.Angle(Vector3.forward, result), Is.EqualTo(5f).Within(1e-3f));
        }
    }
}
