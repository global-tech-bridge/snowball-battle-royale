using NUnit.Framework;
using SnowballBattleRoyale.Domain;

namespace SnowballBattleRoyale.Tests.EditMode.Cold
{
    public sealed class ColdSystemTests
    {
        /// <summary>Defaults that match the Phase 5 design; tests override what they exercise.</summary>
        private sealed class TestConfig : IColdConfig
        {
            public float TemperatureCoefficient { get; set; } = 0.12f;
            public float PerSnowballRate { get; set; } = 0.02f;
            public float StandingStillRate { get; set; } = 0.15f;
            public float DeepSnowRate { get; set; } = 0.2f;
            public float DigImpulse { get; set; } = 0.4f;
            public float CampfireRecoveryRate { get; set; } = 3f;
            public float MeltZoneRecoveryRate { get; set; } = 1f;
            public float ColdArmorMultiplier { get; set; } = 0.5f;
            public float BootsMultiplier { get; set; } = 0.8f;
            public float SlowThreshold { get; set; } = 25f;
            public float SlowSpeedMultiplier { get; set; } = 0.85f;
            public float StaminaDrainThreshold { get; set; } = 75f;
            public float FreezingThreshold { get; set; } = 85f;
            public float FreezingDamagePerSecond { get; set; } = 2f;
        }

        private TestConfig _config;
        private ColdSystem _cold;

        [SetUp]
        public void SetUp()
        {
            _config = new TestConfig();
            _cold = new ColdSystem(_config);
        }

        /// <summary>Out in the open, moving, empty-handed, no gear: only the air temperature counts.</summary>
        private static ColdConditions Open(float celsius) => new ColdConditions { TemperatureCelsius = celsius, IsMoving = true };

        // ---------- air temperature (sqrt curve) ----------

        [Test]
        public void AboveFreezing_TheAirDoesNotChill()
        {
            Assert.That(_cold.TemperatureRate(0f), Is.EqualTo(0f));
            Assert.That(_cold.TemperatureRate(5f), Is.EqualTo(0f));
        }

        [Test]
        public void ColderAir_ChillsFaster()
        {
            Assert.That(_cold.TemperatureRate(-17f), Is.GreaterThan(_cold.TemperatureRate(-7f)));
            Assert.That(_cold.TemperatureRate(-31f), Is.GreaterThan(_cold.TemperatureRate(-17f)));
        }

        [Test]
        public void TemperatureRate_FollowsTheSquareRootOfTheFrost()
        {
            Assert.That(_cold.TemperatureRate(-16f), Is.EqualTo(0.12f * 4f).Within(1e-5f));
            Assert.That(_cold.TemperatureRate(-4f), Is.EqualTo(0.12f * 2f).Within(1e-5f));
        }

        [Test]
        public void LateGamePlunge_RaisesColdGentlyRatherThanLinearly()
        {
            // -17 C to -31 C is 1.82x the frost, but only sqrt(1.82) = 1.35x the chill.
            float ratio = _cold.TemperatureRate(-31f) / _cold.TemperatureRate(-17f);

            Assert.That(ratio, Is.EqualTo(System.MathF.Sqrt(31f / 17f)).Within(1e-4f));
            Assert.That(ratio, Is.LessThan(31f / 17f));
        }

        // ---------- other sources of chill ----------

        [Test]
        public void CarryingSnowballs_ChillsPerSnowball()
        {
            var empty = Open(-7f);
            var full = Open(-7f);
            full.SnowballsCarried = 10;

            Assert.That(_cold.RatePerSecond(full) - _cold.RatePerSecond(empty), Is.EqualTo(0.2f).Within(1e-5f));
        }

        [Test]
        public void StandingStill_ChillsMoreThanMoving()
        {
            var still = Open(-7f);
            still.IsMoving = false;

            Assert.That(_cold.RatePerSecond(still) - _cold.RatePerSecond(Open(-7f)), Is.EqualTo(0.15f).Within(1e-5f));
        }

        [Test]
        public void DeepSnow_ChillsMore()
        {
            var deep = Open(-7f);
            deep.InDeepSnow = true;

            Assert.That(_cold.RatePerSecond(deep) - _cold.RatePerSecond(Open(-7f)), Is.EqualTo(0.2f).Within(1e-5f));
        }

        [Test]
        public void Digging_AddsAChillPerDig()
        {
            Assert.That(_cold.DigChill(Open(-7f)), Is.EqualTo(0.4f).Within(1e-5f));
        }

        // ---------- gear ----------

        [Test]
        public void ColdArmor_HalvesEveryChill()
        {
            var armored = Open(-17f);
            armored.SnowballsCarried = 5;
            armored.HasColdArmor = true;
            var bare = Open(-17f);
            bare.SnowballsCarried = 5;

            Assert.That(_cold.RatePerSecond(armored), Is.EqualTo(_cold.RatePerSecond(bare) * 0.5f).Within(1e-5f));
            Assert.That(_cold.DigChill(armored), Is.EqualTo(_cold.DigChill(bare) * 0.5f).Within(1e-5f));
        }

        [Test]
        public void Boots_CutChillByTwentyPercent()
        {
            var booted = Open(-17f);
            booted.HasBoots = true;

            Assert.That(_cold.RatePerSecond(booted), Is.EqualTo(_cold.RatePerSecond(Open(-17f)) * 0.8f).Within(1e-5f));
        }

        [Test]
        public void ArmorAndBoots_Stack()
        {
            var both = Open(-17f);
            both.HasColdArmor = true;
            both.HasBoots = true;

            Assert.That(_cold.RatePerSecond(both), Is.EqualTo(_cold.RatePerSecond(Open(-17f)) * 0.4f).Within(1e-5f));
        }

        // ---------- warming up ----------

        [Test]
        public void ByACampfire_ColdFalls()
        {
            var fireside = Open(-31f);
            fireside.IsMoving = false;
            fireside.SnowballsCarried = 10;
            fireside.NearCampfire = true;

            Assert.That(_cold.RatePerSecond(fireside), Is.LessThan(0f), "Even in the late-game cold, a fire warms you.");
        }

        [Test]
        public void GearDoesNotWeakenTheCampfire()
        {
            var bare = Open(-7f);
            bare.NearCampfire = true;
            var armored = bare;
            armored.HasColdArmor = true;

            Assert.That(_cold.RatePerSecond(armored), Is.LessThan(_cold.RatePerSecond(bare)));
        }

        [Test]
        public void InAMeltZone_ColdFallsSlowerThanByAFire()
        {
            var melt = Open(0f);
            melt.InMeltZone = true;
            var fire = Open(0f);
            fire.NearCampfire = true;

            Assert.That(_cold.RatePerSecond(melt), Is.LessThan(0f));
            Assert.That(_cold.RatePerSecond(melt), Is.GreaterThan(_cold.RatePerSecond(fire)));
        }

        // ---------- stages and debuffs ----------

        [TestCase(0f, ColdStage.None)]
        [TestCase(24.9f, ColdStage.None)]
        [TestCase(25f, ColdStage.Slowed)]
        [TestCase(74.9f, ColdStage.Slowed)]
        [TestCase(75f, ColdStage.StaminaDrain)]
        [TestCase(84.9f, ColdStage.StaminaDrain)]
        [TestCase(85f, ColdStage.Freezing)]
        [TestCase(100f, ColdStage.Freezing)]
        public void StageFollowsTheThresholds(float cold, ColdStage expected)
        {
            Assert.That(_cold.StageFor(cold), Is.EqualTo(expected));
        }

        [Test]
        public void FromTwentyFivePercent_MovementSlows()
        {
            Assert.That(_cold.SpeedMultiplier(20f), Is.EqualTo(1f));
            Assert.That(_cold.SpeedMultiplier(25f), Is.EqualTo(0.85f));
            Assert.That(_cold.SpeedMultiplier(95f), Is.EqualTo(0.85f));
        }

        [Test]
        public void FromEightyFivePercent_ColdHurts()
        {
            Assert.That(_cold.DamagePerSecond(84.9f), Is.EqualTo(0f));
            Assert.That(_cold.DamagePerSecond(85f), Is.EqualTo(2f));
        }

        // ---------- ticking ----------

        [Test]
        public void Tick_AdvancesColdByTheRate()
        {
            ColdConditions open = Open(-16f);

            ColdTick tick = _cold.Tick(10f, 2f, open);

            Assert.That(tick.Cold, Is.EqualTo(10f + (0.48f * 2f)).Within(1e-4f));
            Assert.That(tick.Damage, Is.EqualTo(0f));
        }

        [Test]
        public void Tick_ClampsToZeroAndOneHundred()
        {
            var fireside = Open(0f);
            fireside.NearCampfire = true;

            Assert.That(_cold.Tick(1f, 10f, fireside).Cold, Is.EqualTo(0f));
            Assert.That(_cold.Tick(99.9f, 100f, Open(-31f)).Cold, Is.EqualTo(100f));
        }

        [Test]
        public void Tick_WhileFreezing_DealsDamageForTheElapsedTime()
        {
            ColdTick tick = _cold.Tick(90f, 0.5f, Open(-31f));

            Assert.That(tick.Damage, Is.EqualTo(1f).Within(1e-5f));
            Assert.That(tick.Stage, Is.EqualTo(ColdStage.Freezing));
        }

        [Test]
        public void Tick_IgnoresNonPositiveTime()
        {
            ColdTick tick = _cold.Tick(40f, 0f, Open(-31f));

            Assert.That(tick.Cold, Is.EqualTo(40f));
            Assert.That(tick.Damage, Is.EqualTo(0f));
        }

        // ---------- acceptance, in simulated time ----------

        [Test]
        public void LingeringInTheCold_EventuallyHurts()
        {
            var lingering = Open(-7f);
            lingering.IsMoving = false;

            float cold = 0f;
            float damage = 0f;
            for (int second = 0; second < 600; second++)
            {
                ColdTick tick = _cold.Tick(cold, 1f, lingering);
                cold = tick.Cold;
                damage += tick.Damage;
            }

            Assert.That(cold, Is.EqualTo(100f));
            Assert.That(damage, Is.GreaterThan(0f));
        }

        [Test]
        public void ColdArmor_DoublesTheTimeToFreezing()
        {
            var bare = Open(-17f);
            var armored = Open(-17f);
            armored.HasColdArmor = true;

            Assert.That(SecondsToFreezing(armored), Is.EqualTo(SecondsToFreezing(bare) * 2f).Within(2f));
        }

        private float SecondsToFreezing(ColdConditions conditions)
        {
            float cold = 0f;
            int seconds = 0;
            while (cold < _config.FreezingThreshold && seconds < 10000)
            {
                cold = _cold.Tick(cold, 1f, conditions).Cold;
                seconds++;
            }

            return seconds;
        }
    }
}
