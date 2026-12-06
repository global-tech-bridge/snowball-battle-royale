using NUnit.Framework;
using SnowballBattleRoyale.Domain;
using UnityEngine;

namespace SnowballBattleRoyale.Tests.EditMode.Combat
{
    public sealed class SnowballBallisticsTests
    {
        private static SnowballFlight Launch(Vector3 direction, float speed = 50f, float gravity = 9.8f, float lifetime = 3f)
        {
            return new SnowballFlight(Vector3.zero, direction.normalized * speed, gravity, lifetime);
        }

        [Test]
        public void LaunchesAtTheGivenSpeed()
        {
            SnowballFlight flight = Launch(Vector3.forward);

            Assert.That(flight.Velocity.magnitude, Is.EqualTo(50f).Within(1e-4f));
        }

        [Test]
        public void AfterOneSecond_HasTravelledFiftyMetresAndDroppedByHalfG()
        {
            SnowballFlight flight = Launch(Vector3.forward);

            for (int i = 0; i < 100; i++)
            {
                flight.Step(0.01f);
            }

            Assert.That(flight.Position.z, Is.EqualTo(50f).Within(1e-3f));
            Assert.That(flight.Position.y, Is.EqualTo(-4.9f).Within(0.02f));
        }

        [Test]
        public void StepResult_IsExactRegardlessOfStepSize()
        {
            // Integration is exact for constant gravity, so frame rate must not change where a
            // throw lands.
            SnowballFlight coarse = Launch(new Vector3(0f, 1f, 1f));
            SnowballFlight fine = Launch(new Vector3(0f, 1f, 1f));

            coarse.Step(0.5f);
            coarse.Step(0.5f);
            for (int i = 0; i < 1000; i++)
            {
                fine.Step(0.001f);
            }

            Assert.That(Vector3.Distance(coarse.Position, fine.Position), Is.LessThan(1e-3f));
        }

        [Test]
        public void Step_ReportsTheSegmentItMoved()
        {
            SnowballFlight flight = Launch(Vector3.forward);

            (Vector3 from, Vector3 to) = flight.Step(0.1f);

            Assert.That(from, Is.EqualTo(Vector3.zero));
            Assert.That(to, Is.EqualTo(flight.Position));
            Assert.That(to.z, Is.EqualTo(5f).Within(1e-4f));
        }

        [Test]
        public void ExpiresAfterItsLifetime()
        {
            SnowballFlight flight = Launch(Vector3.forward);

            flight.Step(2.9f);
            Assert.That(flight.IsExpired, Is.False);

            flight.Step(0.2f);
            Assert.That(flight.IsExpired, Is.True);
        }

        [Test]
        public void Age_ClampsTheLastStepToTheLifetime()
        {
            SnowballFlight flight = Launch(Vector3.forward);

            flight.Step(10f);

            Assert.That(flight.Age, Is.EqualTo(3f).Within(1e-5f));
            Assert.That(flight.Position.z, Is.EqualTo(150f).Within(1e-3f));
        }

        [Test]
        public void NonPositiveStep_DoesNothing()
        {
            SnowballFlight flight = Launch(Vector3.forward);

            (Vector3 from, Vector3 to) = flight.Step(0f);

            Assert.That(from, Is.EqualTo(to));
            Assert.That(flight.Age, Is.EqualTo(0f));
        }
    }
}
