using NUnit.Framework;
using SnowballBattleRoyale.Domain;

namespace SnowballBattleRoyale.Tests.EditMode.Combat
{
    public sealed class DamageCalculatorTests
    {
        [Test]
        public void WithoutArmor_TheFullDamageApplies()
        {
            Assert.That(DamageCalculator.Compute(20f, hasBodyArmor: false), Is.EqualTo(20f));
        }

        [Test]
        public void BodyArmor_HalvesTheDamage()
        {
            Assert.That(DamageCalculator.Compute(20f, hasBodyArmor: true), Is.EqualTo(10f));
        }

        [Test]
        public void ArmorReductionIsFiftyPercent()
        {
            Assert.That(DamageCalculator.BodyArmorReduction, Is.EqualTo(0.5f));
        }

        [Test]
        public void NegativeDamage_BecomesZero()
        {
            Assert.That(DamageCalculator.Compute(-10f, hasBodyArmor: false), Is.EqualTo(0f));
        }
    }
}
