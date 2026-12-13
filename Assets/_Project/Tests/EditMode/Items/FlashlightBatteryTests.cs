using NUnit.Framework;
using SnowballBattleRoyale.Domain;

namespace SnowballBattleRoyale.Tests.EditMode.Items
{
    public sealed class FlashlightBatteryTests
    {
        private FlashlightBattery _battery;

        [SetUp]
        public void SetUp() => _battery = new FlashlightBattery(drainPerSecond: 4f, meltDrainPerSecond: 6f);

        [Test]
        public void StartsFullAndOff()
        {
            Assert.That(_battery.Percent, Is.EqualTo(100f));
            Assert.That(_battery.IsOn, Is.False);
        }

        [Test]
        public void Off_DoesNotDrain()
        {
            _battery.Tick(10f, melting: false);

            Assert.That(_battery.Percent, Is.EqualTo(100f));
        }

        [Test]
        public void On_DrainsFourPercentPerSecond()
        {
            _battery.TurnOn();

            _battery.Tick(2f, melting: false);

            Assert.That(_battery.Percent, Is.EqualTo(92f).Within(1e-4f));
        }

        [Test]
        public void MeltingSnow_DrainsSixPercentPerSecond()
        {
            _battery.TurnOn();

            _battery.Tick(2f, melting: true);

            Assert.That(_battery.Percent, Is.EqualTo(88f).Within(1e-4f));
        }

        [Test]
        public void EmptyBattery_SwitchesTheLightOffOnce()
        {
            int depleted = 0;
            _battery.Depleted += () => depleted++;
            _battery.TurnOn();

            _battery.Tick(30f, melting: false);
            _battery.Tick(1f, melting: false);

            Assert.That(_battery.Percent, Is.EqualTo(0f));
            Assert.That(_battery.IsOn, Is.False);
            Assert.That(depleted, Is.EqualTo(1));
        }

        [Test]
        public void EmptyBattery_CannotBeSwitchedOn()
        {
            _battery.Percent = 0f;

            Assert.That(_battery.TurnOn(), Is.False);
            Assert.That(_battery.IsOn, Is.False);
        }

        [Test]
        public void FullBatteryLasts25SecondsLitAndAbout17Melting()
        {
            Assert.That(_battery.SecondsLeft(melting: false), Is.EqualTo(25f).Within(1e-4f));
            Assert.That(_battery.SecondsLeft(melting: true), Is.EqualTo(100f / 6f).Within(1e-4f));
        }
    }
}
