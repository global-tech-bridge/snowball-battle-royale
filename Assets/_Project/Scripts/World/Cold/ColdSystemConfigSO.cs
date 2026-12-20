using SnowballBattleRoyale.Domain;
using UnityEngine;

namespace SnowballBattleRoyale.World
{
    /// <summary>
    /// Tuning for cold ("悴み"). Rates are cold percentage points per second. Defaults are set so that
    /// standing still in the open mid-match (-7 C) reaches freezing in about three minutes, and a
    /// campfire always wins.
    /// </summary>
    [CreateAssetMenu(fileName = "ColdSystemConfigSO", menuName = "Snowball/World/Cold System Config", order = 3)]
    public sealed class ColdSystemConfigSO : ScriptableObject, IColdConfig
    {
        [Header("Chill (cold %/s)")]
        [Tooltip("rate = k * sqrt(degrees below zero). -7 C -> 0.32/s, -31 C -> 0.67/s.")]
        [SerializeField, Min(0f)]
        private float _temperatureCoefficient = 0.12f;

        [SerializeField, Min(0f)]
        private float _perSnowballRate = 0.02f;

        [SerializeField, Min(0f)]
        private float _standingStillRate = 0.15f;

        [SerializeField, Min(0f)]
        private float _deepSnowRate = 0.2f;

        [Tooltip("Cold added by each dig (cold %).")]
        [SerializeField, Min(0f)]
        private float _digImpulse = 0.4f;

        [Header("Warmth (cold %/s)")]
        [SerializeField, Min(0f)]
        private float _campfireRecoveryRate = 3f;

        [SerializeField, Min(0f)]
        private float _meltZoneRecoveryRate = 1f;

        [Header("Gear (multiplier on all chill)")]
        [SerializeField, Range(0f, 1f)]
        private float _coldArmorMultiplier = 0.5f;

        [SerializeField, Range(0f, 1f)]
        private float _bootsMultiplier = 0.8f;

        [Header("Debuff stages (cold %)")]
        [SerializeField, Range(0f, 100f)]
        private float _slowThreshold = 25f;

        [SerializeField, Range(0f, 1f)]
        private float _slowSpeedMultiplier = 0.85f;

        [Tooltip("Must match PlayerStatsSO's cold stamina penalty threshold, which applies it.")]
        [SerializeField, Range(0f, 100f)]
        private float _staminaDrainThreshold = 75f;

        [SerializeField, Range(0f, 100f)]
        private float _freezingThreshold = 85f;

        [SerializeField, Min(0f)]
        private float _freezingDamagePerSecond = 2f;

        [Header("Campfires")]
        [Tooltip("Used for fires without their own radius; Campfire.WarmthRadius normally wins.")]
        [SerializeField, Min(0f)]
        private float _defaultCampfireRadius = 8f;

        public float TemperatureCoefficient => _temperatureCoefficient;

        public float PerSnowballRate => _perSnowballRate;

        public float StandingStillRate => _standingStillRate;

        public float DeepSnowRate => _deepSnowRate;

        public float DigImpulse => _digImpulse;

        public float CampfireRecoveryRate => _campfireRecoveryRate;

        public float MeltZoneRecoveryRate => _meltZoneRecoveryRate;

        public float ColdArmorMultiplier => _coldArmorMultiplier;

        public float BootsMultiplier => _bootsMultiplier;

        public float SlowThreshold => _slowThreshold;

        public float SlowSpeedMultiplier => _slowSpeedMultiplier;

        public float StaminaDrainThreshold => _staminaDrainThreshold;

        public float FreezingThreshold => _freezingThreshold;

        public float FreezingDamagePerSecond => _freezingDamagePerSecond;

        public float DefaultCampfireRadius => _defaultCampfireRadius;
    }
}
