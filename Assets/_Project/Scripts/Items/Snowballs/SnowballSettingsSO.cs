using UnityEngine;

namespace SnowballBattleRoyale.Items
{
    /// <summary>Snowball flight, damage, throwing and carrying. Shared by players and bots.</summary>
    [CreateAssetMenu(fileName = "SnowballSettingsSO", menuName = "Snowball/Combat/Snowball Settings", order = 0)]
    public sealed class SnowballSettingsSO : ScriptableObject
    {
        [Header("Flight")]
        [SerializeField, Min(1f)]
        private float _speed = 50f;

        [SerializeField, Min(0f)]
        private float _gravity = 9.8f;

        [Tooltip("Seconds before an unhit snowball disappears.")]
        [SerializeField, Min(0.1f)]
        private float _lifetime = 3f;

        [Tooltip("Collision radius (m).")]
        [SerializeField, Min(0.01f)]
        private float _radius = 0.12f;

        [SerializeField]
        private LayerMask _hitMask = ~0;

        [Header("Damage")]
        [SerializeField, Min(0f)]
        private float _damage = 20f;

        [Header("Throwing")]
        [Tooltip("Minimum seconds between throws.")]
        [SerializeField, Min(0f)]
        private float _throwCooldown = 0.35f;

        [Tooltip("How far in front of the eye the snowball appears (m).")]
        [SerializeField, Min(0f)]
        private float _spawnDistance = 0.6f;

        [Header("Cold accuracy")]
        [Tooltip("Cold percentage from which throws start to scatter.")]
        [SerializeField, Range(0f, 100f)]
        private float _coldThreshold = 25f;

        [Tooltip("Scatter half-angle at the threshold (degrees).")]
        [SerializeField, Min(0f)]
        private float _spreadAtThreshold = 1.5f;

        [Tooltip("Scatter half-angle at 100% cold (degrees).")]
        [SerializeField, Min(0f)]
        private float _spreadAtMaxCold = 6f;

        [Header("Carrying")]
        [SerializeField, Min(1)]
        private int _capacity = 10;

        [SerializeField, Min(0)]
        private int _startingSnowballs = 10;

        [Tooltip("Snowballs packed per cubic metre of dug snow.")]
        [SerializeField, Min(0f)]
        private float _snowballsPerCubicMetre = 0.5f;

        [Header("Prefabs")]
        [SerializeField]
        private Snowball _snowballPrefab;

        [SerializeField]
        private PooledEffect _impactEffect;

        [SerializeField]
        private PooledEffect _defeatEffect;

        public float Speed => _speed;

        public float Gravity => _gravity;

        public float Lifetime => _lifetime;

        public float Radius => _radius;

        public LayerMask HitMask => _hitMask;

        public float Damage => _damage;

        public float ThrowCooldown => _throwCooldown;

        public float SpawnDistance => _spawnDistance;

        public float ColdThreshold => _coldThreshold;

        public float SpreadAtThreshold => _spreadAtThreshold;

        public float SpreadAtMaxCold => _spreadAtMaxCold;

        public int Capacity => _capacity;

        public int StartingSnowballs => _startingSnowballs;

        public float SnowballsPerCubicMetre => _snowballsPerCubicMetre;

        public Snowball SnowballPrefab => _snowballPrefab;

        public PooledEffect ImpactEffect => _impactEffect;

        public PooledEffect DefeatEffect => _defeatEffect;
    }
}
