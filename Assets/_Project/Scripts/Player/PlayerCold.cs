using SnowballBattleRoyale.Domain;
using SnowballBattleRoyale.Items;
using SnowballBattleRoyale.World;
using UnityEngine;

namespace SnowballBattleRoyale.Player
{
    /// <summary>
    /// Feeds the player's situation into <see cref="ColdSystem"/> every frame and applies the result:
    /// the cold value in <see cref="PlayerStats"/>, the movement slow, and freezing damage.
    ///
    /// The rules live in <see cref="ColdSystem"/>; this component only gathers the inputs (air
    /// temperature, snowballs carried, standing still, deep snow, campfires, melt zones, gear).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PlayerCold : MonoBehaviour
    {
        private const string SpeedModifierKey = "cold";
        private const float MovingSpeedThreshold = 0.5f;

        [SerializeField]
        private ColdSystemConfigSO _config;

        [SerializeField]
        private PlayerMovement _movement;

        [SerializeField]
        private SnowballCarrier _carrier;

        [SerializeField]
        private PlayerDigger _digger;

        [Tooltip("Cold armour (Phase 6 item): halves all chill.")]
        [SerializeField]
        private bool _hasColdArmor;

        [Tooltip("Boots (Phase 6 item): cut all chill by 20%.")]
        [SerializeField]
        private bool _hasBoots;

        private ColdSystem _system;

        public bool HasColdArmor
        {
            get => _hasColdArmor;
            set => _hasColdArmor = value;
        }

        public bool HasBoots
        {
            get => _hasBoots;
            set => _hasBoots = value;
        }

        public ColdSystem System => _system ??= _config != null ? new ColdSystem(_config) : null;

        public ColdStage Stage { get; private set; }

        /// <summary>Net cold change per second in the last frame; negative while warming up.</summary>
        public float CurrentRate { get; private set; }

        /// <summary>The conditions used in the last frame (for HUD and debugging).</summary>
        public ColdConditions LastConditions { get; private set; }

        private PlayerStats Stats => _movement != null ? _movement.Stats : null;

        private void Awake()
        {
            if (_movement == null)
            {
                _movement = GetComponent<PlayerMovement>();
            }

            if (_carrier == null)
            {
                _carrier = GetComponent<SnowballCarrier>();
            }

            if (_digger == null)
            {
                _digger = GetComponent<PlayerDigger>();
            }
        }

        private void OnEnable()
        {
            if (_digger != null)
            {
                _digger.Dug += OnDug;
            }
        }

        private void OnDisable()
        {
            if (_digger != null)
            {
                _digger.Dug -= OnDug;
            }

            if (_movement != null)
            {
                _movement.SetSpeedModifier(SpeedModifierKey, 1f);
            }
        }

        private void Update()
        {
            PlayerStats stats = Stats;
            if (System == null || stats == null || stats.IsDead)
            {
                return;
            }

            ColdConditions conditions = GatherConditions();
            LastConditions = conditions;
            CurrentRate = System.RatePerSecond(conditions);

            ColdTick tick = System.Tick(stats.Cold, Time.deltaTime, conditions);
            stats.SetCold(tick.Cold);
            if (tick.Damage > 0f)
            {
                stats.TakeDamage(tick.Damage);
            }

            Stage = tick.Stage;
            _movement.SetSpeedModifier(SpeedModifierKey, System.SpeedMultiplier(tick.Cold));
        }

        private ColdConditions GatherConditions()
        {
            Vector3 position = transform.position;

            return new ColdConditions
            {
                TemperatureCelsius = Climate.TemperatureCelsius,
                SnowballsCarried = _carrier != null ? _carrier.Count : 0,
                IsMoving = _movement.CurrentSpeed > MovingSpeedThreshold,
                InDeepSnow = IsInDeepSnow(position),
                NearCampfire = IsNearCampfire(position),
                InMeltZone = MeltZone.AnyContains(position),
                HasColdArmor = _hasColdArmor,
                HasBoots = _hasBoots,
            };
        }

        private void OnDug(DigResult result, Vector3 point)
        {
            PlayerStats stats = Stats;
            if (System != null && stats != null && !stats.IsDead)
            {
                stats.AddCold(System.DigChill(GatherConditions()));
            }
        }

        private static bool IsInDeepSnow(Vector3 position)
        {
            WorldBlueprint world = WorldGenerator.Active != null ? WorldGenerator.Active.Blueprint : null;
            return world != null && world.Biomes.Classify(new Vector2(position.x, position.z)) == BiomeType.DeepSnow;
        }

        private bool IsNearCampfire(Vector3 position)
        {
            foreach (Campfire fire in Campfire.Active)
            {
                float radius = fire.WarmthRadius > 0f ? fire.WarmthRadius : _config.DefaultCampfireRadius;
                if ((fire.transform.position - position).sqrMagnitude < radius * radius)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
