using NUnit.Framework;
using SnowballBattleRoyale.Domain;
using UnityEngine;

namespace SnowballBattleRoyale.Tests.EditMode.Cold
{
    public sealed class MeltZoneStateTests
    {
        [Test]
        public void LastsFifteenSecondsByDefault()
        {
            var zone = new MeltZoneState(Vector3.zero, radius: 2f);

            zone.Tick(14.9f);
            Assert.That(zone.IsAlive, Is.True);

            zone.Tick(0.2f);
            Assert.That(zone.IsAlive, Is.False);
        }

        [Test]
        public void Contains_UsesHorizontalDistance()
        {
            var zone = new MeltZoneState(new Vector3(10f, 5f, 10f), radius: 2f);

            Assert.That(zone.Contains(new Vector3(11.5f, 6.8f, 10f)), Is.True, "Standing on it, feet or eyes.");
            Assert.That(zone.Contains(new Vector3(12.1f, 5f, 10f)), Is.False);
        }

        [Test]
        public void ExpiredZone_ContainsNothing()
        {
            var zone = new MeltZoneState(Vector3.zero, radius: 2f);
            zone.Tick(20f);

            Assert.That(zone.Contains(Vector3.zero), Is.False);
        }

        [Test]
        public void Refresh_RestartsTheLifetime()
        {
            var zone = new MeltZoneState(Vector3.zero, radius: 2f);
            zone.Tick(10f);

            zone.Refresh();
            zone.Tick(10f);

            Assert.That(zone.IsAlive, Is.True);
        }

        [Test]
        public void Remaining01_FadesWithAge()
        {
            var zone = new MeltZoneState(Vector3.zero, radius: 2f, lifetime: 10f);

            zone.Tick(2.5f);

            Assert.That(zone.Remaining01, Is.EqualTo(0.75f).Within(1e-5f));
        }
    }
}
