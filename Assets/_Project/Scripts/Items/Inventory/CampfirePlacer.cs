using SnowballBattleRoyale.World;
using UnityEngine;

namespace SnowballBattleRoyale.Items
{
    /// <summary>Lights a campfire on the ground in front of a character (lighter + wood).</summary>
    [DisallowMultipleComponent]
    public sealed class CampfirePlacer : MonoBehaviour
    {
        private const float ProbeHeight = 3f;
        private const float ProbeDepth = 10f;

        [SerializeField]
        private LayerMask _groundMask = ~0;

        /// <summary>Places a fire <see cref="LighterItemSO.PlaceDistance"/> ahead; null if there is no ground there.</summary>
        public Campfire TryPlace(LighterItemSO lighter, Vector3 feet, float yawDegrees)
        {
            if (lighter == null || lighter.CampfirePrefab == null)
            {
                return null;
            }

            Vector3 forward = Quaternion.Euler(0f, yawDegrees, 0f) * Vector3.forward;
            Vector3 spot = feet + (forward * lighter.PlaceDistance);

            if (!TryFindGround(spot, feet.y, out Vector3 ground))
            {
                return null;
            }

            Campfire fire = Instantiate(lighter.CampfirePrefab, ground, Quaternion.Euler(0f, yawDegrees, 0f));
            fire.Initialize(lighter.BurnSeconds);
            return fire;
        }

        private bool TryFindGround(Vector3 spot, float feetHeight, out Vector3 ground)
        {
            var origin = new Vector3(spot.x, feetHeight + ProbeHeight, spot.z);
            foreach (RaycastHit hit in Physics.RaycastAll(origin, Vector3.down, ProbeHeight + ProbeDepth, _groundMask, QueryTriggerInteraction.Ignore))
            {
                // Not on top of a character.
                if (hit.normal.y > 0.7f && hit.collider.GetComponentInParent<CharacterController>() == null)
                {
                    ground = hit.point;
                    return true;
                }
            }

            ground = default;
            return false;
        }
    }
}
