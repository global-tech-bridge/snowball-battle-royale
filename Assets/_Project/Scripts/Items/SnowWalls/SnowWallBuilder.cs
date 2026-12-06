using System;
using System.Collections.Generic;
using SnowballBattleRoyale.Domain;
using UnityEngine;

namespace SnowballBattleRoyale.Items
{
    public enum BuildResult
    {
        Built,
        NotEnoughSnow,
        Blocked,
    }

    /// <summary>
    /// Builds snow walls in front of a builder for a snowball cost. Shared by the player (Q) and
    /// bots (Phase 7). Placement is refused, without spending snow, if the wall would overlap
    /// another wall or any character.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SnowWallBuilder : MonoBehaviour
    {
        private const float GroundProbeHeight = 5f;
        private const float GroundProbeDepth = 20f;

        [SerializeField]
        private SnowWallSettingsSO _settings;

        [SerializeField]
        private SnowballCarrier _carrier;

        private SnowWallPlacement _placement;

        public event Action<SnowWall> Built;

        public SnowWallSettingsSO Settings => _settings;

        private void Awake()
        {
            if (_carrier == null)
            {
                _carrier = GetComponentInParent<SnowballCarrier>();
            }
        }

        /// <param name="feet">Builder's position on the ground.</param>
        /// <param name="yawDegrees">Builder's facing; the wall goes this way and faces the same way.</param>
        public BuildResult TryBuild(Vector3 feet, float yawDegrees)
        {
            if (_settings == null || _settings.WallPrefab == null || _carrier == null || _carrier.Count < _settings.Cost)
            {
                return BuildResult.NotEnoughSnow;
            }

            _placement ??= new SnowWallPlacement(_settings.Size, _settings.Distance);

            OrientedBox probe = _placement.BoxFor(feet, yawDegrees, feet.y);
            float ground = GroundHeightAt(probe.Center, feet.y);
            OrientedBox box = _placement.BoxFor(feet, yawDegrees, ground);

            if (!_placement.IsClear(box, ExistingWalls(), Characters()))
            {
                return BuildResult.Blocked;
            }

            _carrier.Pouch.TryConsume(_settings.Cost);

            SnowWall wall = Instantiate(_settings.WallPrefab);
            wall.Initialize(box, _settings.SinkDepth, _settings.RiseDuration, transform.root.gameObject);

            CombatEvents.RaiseWallBuilt(box.Center, transform.root.gameObject);
            Built?.Invoke(wall);
            return BuildResult.Built;
        }

        private float GroundHeightAt(Vector3 point, float fallback)
        {
            var origin = new Vector3(point.x, fallback + GroundProbeHeight, point.z);
            RaycastHit[] hits = Physics.RaycastAll(
                origin, Vector3.down, GroundProbeHeight + GroundProbeDepth, _settings.GroundMask, QueryTriggerInteraction.Ignore);

            float best = float.NegativeInfinity;
            foreach (RaycastHit hit in hits)
            {
                // Only the ground counts: not characters standing there, not other walls.
                bool isGround = hit.collider is TerrainCollider
                                || (hit.collider.GetComponentInParent<IDamageable>() == null
                                    && hit.collider.GetComponentInParent<SnowWall>() == null
                                    && hit.collider.GetComponentInParent<CharacterController>() == null);
                if (isGround && hit.point.y > best)
                {
                    best = hit.point.y;
                }
            }

            return float.IsNegativeInfinity(best) ? fallback : best;
        }

        private static List<OrientedBox> ExistingWalls()
        {
            var boxes = new List<OrientedBox>(SnowWall.All.Count);
            foreach (SnowWall wall in SnowWall.All)
            {
                boxes.Add(wall.Box);
            }

            return boxes;
        }

        /// <summary>Every player and bot as an upright cylinder, from its collider bounds.</summary>
        private static List<(Vector3 Feet, float Radius, float Height)> Characters()
        {
            var result = new List<(Vector3, float, float)>();

            foreach (CharacterController controller in FindObjectsByType<CharacterController>(FindObjectsSortMode.None))
            {
                result.Add(Cylinder(controller.bounds));
            }

            foreach (MonoBehaviour behaviour in FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
            {
                if (behaviour is IDamageable && behaviour.GetComponent<CharacterController>() == null
                    && behaviour.TryGetComponent(out Collider collider) && collider.enabled)
                {
                    result.Add(Cylinder(collider.bounds));
                }
            }

            return result;
        }

        private static (Vector3, float, float) Cylinder(Bounds bounds)
        {
            var feet = new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
            return (feet, Mathf.Max(bounds.extents.x, bounds.extents.z), bounds.size.y);
        }
    }
}
