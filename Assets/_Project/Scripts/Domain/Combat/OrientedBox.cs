using UnityEngine;

namespace SnowballBattleRoyale.Domain
{
    /// <summary>
    /// A box turned only about the vertical axis (yaw), like a snow wall. Overlap tests use the
    /// separating axis theorem on the ground plane plus a height-interval check, so walls at any
    /// angle are tested exactly rather than by their axis-aligned bounds.
    /// </summary>
    public readonly struct OrientedBox
    {
        public OrientedBox(Vector3 center, Vector3 halfExtents, float yawDegrees)
        {
            Center = center;
            HalfExtents = halfExtents;
            YawDegrees = yawDegrees;

            float radians = yawDegrees * Mathf.Deg2Rad;
            float sin = Mathf.Sin(radians);
            float cos = Mathf.Cos(radians);

            // Unity yaw: local +X maps to (cos, -sin), local +Z to (sin, cos) on the XZ plane.
            Right = new Vector2(cos, -sin);
            Forward = new Vector2(sin, cos);
        }

        public Vector3 Center { get; }

        public Vector3 HalfExtents { get; }

        public float YawDegrees { get; }

        /// <summary>Local +X on the ground plane (x, z).</summary>
        public Vector2 Right { get; }

        /// <summary>Local +Z on the ground plane (x, z).</summary>
        public Vector2 Forward { get; }

        public float Bottom => Center.y - HalfExtents.y;

        public float Top => Center.y + HalfExtents.y;

        public bool Contains(Vector3 point)
        {
            if (point.y < Bottom || point.y > Top)
            {
                return false;
            }

            Vector2 d = new Vector2(point.x - Center.x, point.z - Center.z);
            return Mathf.Abs(Vector2.Dot(d, Right)) <= HalfExtents.x
                   && Mathf.Abs(Vector2.Dot(d, Forward)) <= HalfExtents.z;
        }

        /// <summary>The four footprint corners on the ground plane (x, z).</summary>
        public Vector2[] FootprintCorners()
        {
            var c = new Vector2(Center.x, Center.z);
            Vector2 r = Right * HalfExtents.x;
            Vector2 f = Forward * HalfExtents.z;
            return new[] { c + r + f, c + r - f, c - r - f, c - r + f };
        }

        public bool Intersects(OrientedBox other)
        {
            if (Top <= other.Bottom || other.Top <= Bottom)
            {
                return false;
            }

            Vector2 between = new Vector2(other.Center.x - Center.x, other.Center.z - Center.z);
            foreach (Vector2 axis in new[] { Right, Forward, other.Right, other.Forward })
            {
                float distance = Mathf.Abs(Vector2.Dot(between, axis));
                if (distance >= ProjectedRadius(axis) + other.ProjectedRadius(axis))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>Overlap with an upright cylinder standing at <paramref name="feet"/> (a character).</summary>
        public bool IntersectsCylinder(Vector3 feet, float radius, float height)
        {
            if (Top <= feet.y || feet.y + height <= Bottom)
            {
                return false;
            }

            Vector2 d = new Vector2(feet.x - Center.x, feet.z - Center.z);
            float localX = Mathf.Clamp(Vector2.Dot(d, Right), -HalfExtents.x, HalfExtents.x);
            float localZ = Mathf.Clamp(Vector2.Dot(d, Forward), -HalfExtents.z, HalfExtents.z);
            Vector2 closest = (Right * localX) + (Forward * localZ);

            return (d - closest).sqrMagnitude < radius * radius;
        }

        private float ProjectedRadius(Vector2 axis)
        {
            return (HalfExtents.x * Mathf.Abs(Vector2.Dot(Right, axis)))
                   + (HalfExtents.z * Mathf.Abs(Vector2.Dot(Forward, axis)));
        }
    }
}
