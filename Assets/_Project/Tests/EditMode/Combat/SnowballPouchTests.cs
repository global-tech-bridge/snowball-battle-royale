using NUnit.Framework;
using SnowballBattleRoyale.Domain;

namespace SnowballBattleRoyale.Tests.EditMode.Combat
{
    public sealed class SnowballPouchTests
    {
        [Test]
        public void StartsWithTheGivenCountClampedToCapacity()
        {
            Assert.That(new SnowballPouch(10, 4).Count, Is.EqualTo(4));
            Assert.That(new SnowballPouch(10, 25).Count, Is.EqualTo(10));
            Assert.That(new SnowballPouch(10, -3).Count, Is.EqualTo(0));
        }

        [Test]
        public void TryConsume_TakesSnowballsWhenThereAreEnough()
        {
            var pouch = new SnowballPouch(10, 5);

            Assert.That(pouch.TryConsume(3), Is.True);
            Assert.That(pouch.Count, Is.EqualTo(2));
        }

        [Test]
        public void TryConsume_TakesNothingWhenThereAreTooFew()
        {
            var pouch = new SnowballPouch(10, 2);

            Assert.That(pouch.TryConsume(3), Is.False);
            Assert.That(pouch.Count, Is.EqualTo(2));
        }

        [Test]
        public void Add_StopsAtCapacityAndReportsWhatFit()
        {
            var pouch = new SnowballPouch(10, 8);

            int added = pouch.Add(5);

            Assert.That(added, Is.EqualTo(2));
            Assert.That(pouch.Count, Is.EqualTo(10));
            Assert.That(pouch.IsFull, Is.True);
        }

        [Test]
        public void Changed_FiresOnlyWhenTheCountChanges()
        {
            var pouch = new SnowballPouch(10, 10);
            int changes = 0;
            pouch.Changed += _ => changes++;

            pouch.Add(1);          // already full
            pouch.TryConsume(20);  // too many
            pouch.TryConsume(1);

            Assert.That(changes, Is.EqualTo(1));
        }

        [Test]
        public void SnowFromDigging_AccumulatesFractionsIntoWholeSnowballs()
        {
            // 0.5 snowballs per cubic metre: 1.5 m3 + 0.7 m3 = 2.2 m3 -> 1.1 -> 1 snowball, 0.1 carried over.
            var pouch = new SnowballPouch(10, 0);

            int first = pouch.AddSnow(1.5f, snowballsPerCubicMetre: 0.5f);
            int second = pouch.AddSnow(0.7f, snowballsPerCubicMetre: 0.5f);

            Assert.That(first, Is.EqualTo(0));
            Assert.That(second, Is.EqualTo(1));
            Assert.That(pouch.Count, Is.EqualTo(1));

            int third = pouch.AddSnow(1.8f, snowballsPerCubicMetre: 0.5f);
            Assert.That(third, Is.EqualTo(1), "0.1 carried + 0.9 = 1.0");
        }

        [Test]
        public void SnowFromDigging_IsDiscardedWhenFull()
        {
            var pouch = new SnowballPouch(10, 10);

            Assert.That(pouch.AddSnow(100f, 0.5f), Is.EqualTo(0));
            pouch.TryConsume(1);

            // Nothing was banked while the pouch was full.
            Assert.That(pouch.AddSnow(0.5f, 0.5f), Is.EqualTo(0));
        }
    }
}
