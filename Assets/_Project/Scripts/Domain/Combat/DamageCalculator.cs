using System;

namespace SnowballBattleRoyale.Domain
{
    /// <summary>Turns a hit's base damage into the damage the target takes.</summary>
    public static class DamageCalculator
    {
        /// <summary>Body armour (Phase 6 item) absorbs this fraction of incoming damage.</summary>
        public const float BodyArmorReduction = 0.5f;

        public static float Compute(float baseDamage, bool hasBodyArmor)
        {
            float damage = Math.Max(0f, baseDamage);
            return hasBodyArmor ? damage * (1f - BodyArmorReduction) : damage;
        }
    }
}
