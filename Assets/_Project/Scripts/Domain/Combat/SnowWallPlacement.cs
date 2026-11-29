using System.Collections.Generic;
using UnityEngine;

namespace SnowballBattleRoyale.Domain
{
    /// <summary>
    /// Where a snow wall goes and whether it fits: a fixed-size wall, a fixed distance in front of
    /// the builder, facing the way they face, refused if it would overlap another wall or a
    /// character.
    /// </summary>
    public sealed class SnowWallPlacement
    {
        public SnowWallPlacement(Vector3 size, float distance)
        {
            Size = size;
            Distance = distance;
        }

        /// <summary>Width (X) x height (Y) x thickness (Z), metres.</summary>
        public Vector3 Size { get; }

        /// <summary>Builder-to-wall-centre distance along the builder's facing, metres.</summary>
        public float Distance { get; }

        public OrientedBox BoxFor(Vector3 builderFeet, float yawDegrees, float groundHeight)
        {
            float radians = yawDegrees * Mathf.Deg2Rad;
            var forward = new Vector3(Mathf.Sin(radians), 0f, Mathf.Cos(radians));
            Vector3 center = builderFeet + (forward * Distance);
            center.y = groundHeight + (Size.y * 0.5f);

            return new OrientedBox(center, Size * 0.5f, yawDegrees);
        }

        public bool IsClear(
            OrientedBox candidate,
            IReadOnlyList<OrientedBox> walls,
            IReadOnlyList<(Vector3 Feet, float Radius, float Height)> characters)
        {
            foreach (OrientedBox wall in walls)
            {
                if (candidate.Intersects(wall))
                {
                    return false;
                }
            }

            foreach ((Vector3 feet, float radius, float height) in characters)
            {
                if (candidate.IntersectsCylinder(feet, radius, height))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
