using UnityEngine;

namespace SnowballBattleRoyale.Domain
{
    /// <summary>
    /// A patch of ground melted by a flashlight (Phase 6). Standing on it warms you a little; it
    /// refreezes after its lifetime unless the light keeps it melted.
    /// </summary>
    public sealed class MeltZoneState
    {
        public const float DefaultLifetime = 15f;

        public MeltZoneState(Vector3 center, float radius, float lifetime = DefaultLifetime)
        {
            Center = center;
            Radius = radius;
            Lifetime = lifetime;
            Remaining = lifetime;
        }

        public Vector3 Center { get; }

        public float Radius { get; }

        public float Lifetime { get; }

        public float Remaining { get; private set; }

        public bool IsAlive => Remaining > 0f;

        public float Remaining01 => Lifetime <= 0f ? 0f : Remaining / Lifetime;

        public void Tick(float deltaTime)
        {
            if (deltaTime > 0f)
            {
                Remaining = Mathf.Max(0f, Remaining - deltaTime);
            }
        }

        /// <summary>The light is still on it: start the lifetime over.</summary>
        public void Refresh() => Remaining = Lifetime;

        /// <summary>Whether a character at <paramref name="position"/> is standing on the zone (height ignored).</summary>
        public bool Contains(Vector3 position)
        {
            if (!IsAlive)
            {
                return false;
            }

            float dx = position.x - Center.x;
            float dz = position.z - Center.z;
            return (dx * dx) + (dz * dz) <= Radius * Radius;
        }
    }
}
