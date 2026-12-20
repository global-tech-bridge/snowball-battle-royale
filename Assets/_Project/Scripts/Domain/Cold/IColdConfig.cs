namespace SnowballBattleRoyale.Domain
{
    /// <summary>
    /// Tunable values behind <see cref="ColdSystem"/>. Rates are cold percentage points per second;
    /// thresholds are cold percentages (0-100).
    /// </summary>
    public interface IColdConfig
    {
        /// <summary>Chill per second per sqrt(degree of frost): rate = k * sqrt(-celsius).</summary>
        float TemperatureCoefficient { get; }

        float PerSnowballRate { get; }

        float StandingStillRate { get; }

        float DeepSnowRate { get; }

        /// <summary>Cold added by each dig (cold hands in the snow).</summary>
        float DigImpulse { get; }

        float CampfireRecoveryRate { get; }

        float MeltZoneRecoveryRate { get; }

        /// <summary>Multiplier on all chill while wearing cold armour (Phase 6).</summary>
        float ColdArmorMultiplier { get; }

        /// <summary>Multiplier on all chill while wearing boots (Phase 6).</summary>
        float BootsMultiplier { get; }

        float SlowThreshold { get; }

        float SlowSpeedMultiplier { get; }

        /// <summary>
        /// Stage at which sprinting costs double stamina. Applied by <see cref="PlayerStats"/>; kept here
        /// so the HUD can announce it.
        /// </summary>
        float StaminaDrainThreshold { get; }

        float FreezingThreshold { get; }

        float FreezingDamagePerSecond { get; }
    }
}
