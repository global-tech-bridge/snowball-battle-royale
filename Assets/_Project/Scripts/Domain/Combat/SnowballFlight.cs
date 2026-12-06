using UnityEngine;

namespace SnowballBattleRoyale.Domain
{
    /// <summary>
    /// Ballistic flight of one snowball under constant gravity, evaluated in closed form from the
    /// launch state. Unlike step-by-step integration, where the ball lands does not depend on the
    /// frame rate.
    /// </summary>
    public sealed class SnowballFlight
    {
        private readonly Vector3 _origin;
        private readonly Vector3 _launchVelocity;
        private readonly float _gravity;

        public SnowballFlight(Vector3 origin, Vector3 launchVelocity, float gravity, float lifetime)
        {
            _origin = origin;
            _launchVelocity = launchVelocity;
            _gravity = gravity;
            Lifetime = lifetime;
            Position = origin;
            Velocity = launchVelocity;
        }

        public float Lifetime { get; }

        /// <summary>Seconds in the air, capped at <see cref="Lifetime"/>.</summary>
        public float Age { get; private set; }

        public Vector3 Position { get; private set; }

        public Vector3 Velocity { get; private set; }

        public bool IsExpired => Age >= Lifetime - 1e-6f;

        /// <summary>
        /// Advances by <paramref name="deltaTime"/> (never past the lifetime) and returns the segment
        /// travelled, for sweeping collisions along it.
        /// </summary>
        public (Vector3 From, Vector3 To) Step(float deltaTime)
        {
            Vector3 from = Position;
            if (deltaTime <= 0f || IsExpired)
            {
                return (from, from);
            }

            Age = Mathf.Min(Lifetime, Age + deltaTime);
            Position = PositionAt(Age);
            Velocity = _launchVelocity + (Vector3.down * (_gravity * Age));
            return (from, Position);
        }

        public Vector3 PositionAt(float time)
        {
            return _origin + (_launchVelocity * time) + (Vector3.down * (0.5f * _gravity * time * time));
        }
    }
}
