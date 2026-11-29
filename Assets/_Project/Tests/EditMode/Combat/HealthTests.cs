using NUnit.Framework;
using SnowballBattleRoyale.Domain;

namespace SnowballBattleRoyale.Tests.EditMode.Combat
{
    public sealed class HealthTests
    {
        [Test]
        public void StartsFull()
        {
            var health = new Health(100f);

            Assert.That(health.Current, Is.EqualTo(100f));
            Assert.That(health.Max, Is.EqualTo(100f));
            Assert.That(health.IsDead, Is.False);
            Assert.That(health.Normalized, Is.EqualTo(1f));
        }

        [Test]
        public void TakeDamage_ReportsWhatWasApplied()
        {
            var health = new Health(100f);

            DamageOutcome outcome = health.TakeDamage(30f);

            Assert.That(outcome.Applied, Is.EqualTo(30f));
            Assert.That(outcome.Killed, Is.False);
            Assert.That(health.Current, Is.EqualTo(70f));
        }

        [Test]
        public void Overkill_AppliesOnlyTheRemainingHealthAndKills()
        {
            var health = new Health(100f);
            health.TakeDamage(80f);

            DamageOutcome outcome = health.TakeDamage(50f);

            Assert.That(outcome.Applied, Is.EqualTo(20f));
            Assert.That(outcome.Killed, Is.True);
            Assert.That(health.Current, Is.EqualTo(0f));
            Assert.That(health.IsDead, Is.True);
        }

        [Test]
        public void DamagingTheDead_DoesNothingAndDoesNotKillAgain()
        {
            var health = new Health(100f);
            health.TakeDamage(100f);

            DamageOutcome outcome = health.TakeDamage(10f);

            Assert.That(outcome.Applied, Is.EqualTo(0f));
            Assert.That(outcome.Killed, Is.False);
        }

        [Test]
        public void NonPositiveDamage_IsIgnored()
        {
            var health = new Health(100f);

            Assert.That(health.TakeDamage(0f).Applied, Is.EqualTo(0f));
            Assert.That(health.TakeDamage(-5f).Applied, Is.EqualTo(0f));
            Assert.That(health.Current, Is.EqualTo(100f));
        }

        [Test]
        public void Heal_IsCappedAtMaxAndIgnoredWhenDead()
        {
            var health = new Health(100f);
            health.TakeDamage(40f);

            health.Heal(100f);
            Assert.That(health.Current, Is.EqualTo(100f));

            health.TakeDamage(100f);
            health.Heal(50f);
            Assert.That(health.Current, Is.EqualTo(0f));
        }

        [Test]
        public void Revive_RestoresFullHealth()
        {
            var health = new Health(100f);
            health.TakeDamage(100f);

            health.Revive();

            Assert.That(health.IsDead, Is.False);
            Assert.That(health.Current, Is.EqualTo(100f));
        }
    }
}
