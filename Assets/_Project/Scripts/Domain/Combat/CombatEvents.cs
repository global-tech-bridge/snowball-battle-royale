using System;
using UnityEngine;

namespace SnowballBattleRoyale.Domain
{
    public enum ImpactSurface
    {
        Ground,
        Wall,
        Damageable,
        Other,
    }

    /// <summary>Everything feedback (sound, effects, HUD) needs to know about one hit.</summary>
    public readonly struct DamageReport
    {
        public DamageReport(GameObject target, DamageInfo damage, DamageOutcome outcome)
        {
            Target = target;
            Damage = damage;
            Outcome = outcome;
        }

        public GameObject Target { get; }

        public DamageInfo Damage { get; }

        public DamageOutcome Outcome { get; }
    }

    /// <summary>
    /// Combat happenings, broadcast so audio, effects and HUD can react without the combat code
    /// knowing about any of them.
    /// </summary>
    public static class CombatEvents
    {
        public static event Action<Vector3, GameObject> SnowballThrown;

        public static event Action<Vector3, ImpactSurface> SnowballImpact;

        public static event Action<DamageReport> Damaged;

        public static event Action<DamageReport> Killed;

        public static event Action<Vector3, GameObject> WallBuilt;

        public static void RaiseThrown(Vector3 origin, GameObject thrower) => SnowballThrown?.Invoke(origin, thrower);

        public static void RaiseImpact(Vector3 point, ImpactSurface surface) => SnowballImpact?.Invoke(point, surface);

        public static void RaiseDamaged(DamageReport report)
        {
            Damaged?.Invoke(report);
            if (report.Outcome.Killed)
            {
                Killed?.Invoke(report);
            }
        }

        public static void RaiseWallBuilt(Vector3 position, GameObject builder) => WallBuilt?.Invoke(position, builder);
    }
}
