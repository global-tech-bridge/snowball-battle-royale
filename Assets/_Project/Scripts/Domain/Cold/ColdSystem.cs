using System;

namespace SnowballBattleRoyale.Domain
{
    /// <summary>Debuff stage reached at a cold level.</summary>
    public enum ColdStage
    {
        None,

        /// <summary>Movement slowed (and, from Phase 4, throws scatter).</summary>
        Slowed,

        /// <summary>Sprinting costs double stamina.</summary>
        StaminaDrain,

        /// <summary>Continuous damage.</summary>
        Freezing,
    }

    /// <summary>What someone's situation is this moment, as far as cold is concerned.</summary>
    public struct ColdConditions
    {
        public float TemperatureCelsius;
        public int SnowballsCarried;
        public bool IsMoving;
        public bool InDeepSnow;
        public bool NearCampfire;
        public bool InMeltZone;
        public bool HasColdArmor;
        public bool HasBoots;
    }

    /// <summary>Outcome of advancing cold by one step.</summary>
    public readonly struct ColdTick
    {
        public ColdTick(float cold, float damage, ColdStage stage)
        {
            Cold = cold;
            Damage = damage;
            Stage = stage;
        }

        public float Cold { get; }

        /// <summary>Health to remove for this step (freezing damage).</summary>
        public float Damage { get; }

        public ColdStage Stage { get; }
    }

    /// <summary>
    /// Rules for cold ("悴み"): how fast it builds and falls, and what each level does to you.
    ///
    /// Stateless — the cold value itself belongs to whoever is cold (the player's
    /// <see cref="PlayerStats"/>, later each bot), so the same rules serve everyone.
    ///
    /// Chill grows with the square root of the frost, so the late-game plunge to -31 C makes it climb
    /// faster without becoming a sudden wall. Gear multiplies every chill; warmth (a campfire, a melt
    /// zone) is subtracted afterwards and is never weakened by gear.
    /// </summary>
    public sealed class ColdSystem
    {
        public const float MaxCold = PlayerStats.MaxCold;

        private readonly IColdConfig _config;

        public ColdSystem(IColdConfig config)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
        }

        public IColdConfig Config => _config;

        /// <summary>Chill per second from the air alone.</summary>
        public float TemperatureRate(float celsius)
        {
            return celsius >= 0f ? 0f : _config.TemperatureCoefficient * MathF.Sqrt(-celsius);
        }

        /// <summary>Net change in cold per second; negative while warming up.</summary>
        public float RatePerSecond(in ColdConditions conditions)
        {
            float chill = TemperatureRate(conditions.TemperatureCelsius)
                          + (_config.PerSnowballRate * Math.Max(0, conditions.SnowballsCarried));

            if (!conditions.IsMoving)
            {
                chill += _config.StandingStillRate;
            }

            if (conditions.InDeepSnow)
            {
                chill += _config.DeepSnowRate;
            }

            float warmth = 0f;
            if (conditions.NearCampfire)
            {
                warmth += _config.CampfireRecoveryRate;
            }

            if (conditions.InMeltZone)
            {
                warmth += _config.MeltZoneRecoveryRate;
            }

            return (chill * GearMultiplier(conditions)) - warmth;
        }

        /// <summary>Cold added by one dig.</summary>
        public float DigChill(in ColdConditions conditions)
        {
            return _config.DigImpulse * GearMultiplier(conditions);
        }

        public ColdStage StageFor(float cold)
        {
            if (cold >= _config.FreezingThreshold)
            {
                return ColdStage.Freezing;
            }

            if (cold >= _config.StaminaDrainThreshold)
            {
                return ColdStage.StaminaDrain;
            }

            return cold >= _config.SlowThreshold ? ColdStage.Slowed : ColdStage.None;
        }

        public float SpeedMultiplier(float cold)
        {
            return cold >= _config.SlowThreshold ? _config.SlowSpeedMultiplier : 1f;
        }

        public float DamagePerSecond(float cold)
        {
            return cold >= _config.FreezingThreshold ? _config.FreezingDamagePerSecond : 0f;
        }

        public ColdTick Tick(float cold, float deltaTime, in ColdConditions conditions)
        {
            if (deltaTime <= 0f)
            {
                return new ColdTick(cold, 0f, StageFor(cold));
            }

            float next = Math.Clamp(cold + (RatePerSecond(conditions) * deltaTime), 0f, MaxCold);
            return new ColdTick(next, DamagePerSecond(next) * deltaTime, StageFor(next));
        }

        private float GearMultiplier(in ColdConditions conditions)
        {
            float multiplier = 1f;
            if (conditions.HasColdArmor)
            {
                multiplier *= _config.ColdArmorMultiplier;
            }

            if (conditions.HasBoots)
            {
                multiplier *= _config.BootsMultiplier;
            }

            return multiplier;
        }
    }
}
