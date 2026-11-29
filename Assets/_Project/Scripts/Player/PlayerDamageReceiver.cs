using SnowballBattleRoyale.Domain;
using UnityEngine;

namespace SnowballBattleRoyale.Player
{
    /// <summary>Routes hits on the player into <see cref="PlayerStats"/>, applying body armour.</summary>
    [DisallowMultipleComponent]
    public sealed class PlayerDamageReceiver : MonoBehaviour, IDamageable
    {
        [SerializeField]
        private PlayerMovement _movement;

        [Tooltip("Set by the body armour item (Phase 6). Halves incoming damage.")]
        [SerializeField]
        private bool _hasBodyArmor;

        public bool HasBodyArmor
        {
            get => _hasBodyArmor;
            set => _hasBodyArmor = value;
        }

        public bool IsDead => _movement != null && _movement.Stats != null && _movement.Stats.IsDead;

        private void Awake()
        {
            if (_movement == null)
            {
                _movement = GetComponent<PlayerMovement>();
            }
        }

        public DamageOutcome ApplyDamage(DamageInfo damage)
        {
            if (_movement == null || _movement.Stats == null)
            {
                return DamageOutcome.None;
            }

            return _movement.Stats.TakeDamage(DamageCalculator.Compute(damage.Amount, _hasBodyArmor));
        }
    }
}
