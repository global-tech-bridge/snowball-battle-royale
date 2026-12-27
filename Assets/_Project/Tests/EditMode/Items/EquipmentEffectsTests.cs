using NUnit.Framework;
using SnowballBattleRoyale.Domain;

namespace SnowballBattleRoyale.Tests.EditMode.Items
{
    public sealed class EquipmentEffectsTests
    {
        [Test]
        public void NoGear_ChangesNothing()
        {
            EquipmentEffects effects = EquipmentEffects.None;

            Assert.That(effects.SpeedMultiplier, Is.EqualTo(1f));
            Assert.That(effects.HasBodyArmor, Is.False);
            Assert.That(effects.HasColdArmor, Is.False);
            Assert.That(effects.HasBoots, Is.False);
            Assert.That(effects.DigRadiusScale, Is.EqualTo(1f));
            Assert.That(effects.DigDepthScale, Is.EqualTo(1f));
            Assert.That(effects.SnowCollectMultiplier, Is.EqualTo(1f));
            Assert.That(effects.FlashlightOn, Is.False);
        }

        [Test]
        public void SpeedMultipliersStack()
        {
            EquipmentEffects effects = EquipmentEffects.None
                .WithBodyArmor(0.85f)
                .WithColdArmor(0.9f)
                .WithBoots(1.2f);

            Assert.That(effects.SpeedMultiplier, Is.EqualTo(0.85f * 0.9f * 1.2f).Within(1e-5f));
            Assert.That(effects.HasBodyArmor && effects.HasColdArmor && effects.HasBoots, Is.True);
        }

        [Test]
        public void ShovelScalesDigging()
        {
            EquipmentEffects effects = EquipmentEffects.None.WithShovel(2f, 2f);

            Assert.That(effects.DigRadiusScale, Is.EqualTo(2f));
            Assert.That(effects.DigDepthScale, Is.EqualTo(2f));
        }

        [Test]
        public void SnowballMakerMultipliesCollection()
        {
            Assert.That(EquipmentEffects.None.WithSnowballMaker(3f).SnowCollectMultiplier, Is.EqualTo(3f));
        }

        [Test]
        public void SameGearTwice_DoesNotStack()
        {
            EquipmentEffects effects = EquipmentEffects.None.WithBoots(1.2f).WithBoots(1.2f);

            Assert.That(effects.SpeedMultiplier, Is.EqualTo(1.2f).Within(1e-5f));
        }
    }
}
