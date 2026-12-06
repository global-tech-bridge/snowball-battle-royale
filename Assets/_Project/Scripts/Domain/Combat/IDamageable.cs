using UnityEngine;

namespace SnowballBattleRoyale.Domain
{
    /// <summary>One incoming hit, before armour or other modifiers.</summary>
    public readonly struct DamageInfo
    {
        public DamageInfo(float amount, Vector3 point, Vector3 direction, GameObject source)
        {
            Amount = amount;
            Point = point;
            Direction = direction;
            Source = source;
        }

        public float Amount { get; }

        /// <summary>World position of the impact.</summary>
        public Vector3 Point { get; }

        /// <summary>Direction the projectile was travelling.</summary>
        public Vector3 Direction { get; }

        /// <summary>Who threw it (the thrower's root object), or null.</summary>
        public GameObject Source { get; }
    }

    /// <summary>Anything a snowball can hurt. Players and bots implement it.</summary>
    public interface IDamageable
    {
        bool IsDead { get; }

        DamageOutcome ApplyDamage(DamageInfo damage);
    }
}
