using System;

namespace SnowballBattleRoyale.Domain
{
    /// <summary>What one hit actually did.</summary>
    public readonly struct DamageOutcome
    {
        public static readonly DamageOutcome None = new DamageOutcome(0f, false);

        public DamageOutcome(float applied, bool killed)
        {
            Applied = applied;
            Killed = killed;
        }

        /// <summary>Health actually removed (never more than was left).</summary>
        public float Applied { get; }

        /// <summary>True only for the hit that brought health to zero.</summary>
        public bool Killed { get; }
    }

    /// <summary>Hit points for anything that can be hurt: players, bots, later destructibles.</summary>
    public sealed class Health
    {
        public Health(float max)
        {
            if (max <= 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(max), "Max health must be positive.");
            }

            Max = max;
            Current = max;
        }

        public float Max { get; }

        public float Current { get; private set; }

        public bool IsDead => Current <= 0f;

        public float Normalized => Current / Max;

        public DamageOutcome TakeDamage(float amount)
        {
            if (amount <= 0f || IsDead)
            {
                return DamageOutcome.None;
            }

            float applied = Math.Min(amount, Current);
            Current -= applied;
            return new DamageOutcome(applied, killed: Current <= 0f);
        }

        public void Heal(float amount)
        {
            if (amount <= 0f || IsDead)
            {
                return;
            }

            Current = Math.Min(Max, Current + amount);
        }

        public void Revive()
        {
            Current = Max;
        }
    }
}
