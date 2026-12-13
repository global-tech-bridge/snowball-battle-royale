using SnowballBattleRoyale.Domain;
using UnityEngine;

namespace SnowballBattleRoyale.World
{
    /// <summary>
    /// Melts the ground where a light points. While <see cref="IsEmitting"/>, the ground in front of
    /// <see cref="Aim"/> gets a <see cref="MeltZone"/> (or keeps the existing one melted).
    /// The Phase 6 flashlight switches this on and handles its battery.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MeltZoneEmitter : MonoBehaviour
    {
        [SerializeField]
        private MeltZone _zonePrefab;

        [Tooltip("Origin and direction of the light; normally the player camera.")]
        [SerializeField]
        private Transform _aim;

        [SerializeField, Min(0.5f)]
        private float _range = 6f;

        [Tooltip("Seconds between melting passes while lit.")]
        [SerializeField, Min(0.05f)]
        private float _interval = 0.5f;

        [SerializeField]
        private LayerMask _groundMask = ~0;

        private float _cooldown;

        public bool IsEmitting { get; set; }

        /// <summary>Whether the last pass melted snow (the light is on the ground, in reach).</summary>
        public bool IsMelting { get; private set; }

        public Transform Aim
        {
            get => _aim;
            set => _aim = value;
        }

        private void Awake()
        {
            if (_aim == null)
            {
                Camera viewCamera = GetComponentInChildren<Camera>();
                _aim = viewCamera != null ? viewCamera.transform : transform;
            }
        }

        private void Update()
        {
            if (!IsEmitting || _zonePrefab == null)
            {
                _cooldown = 0f;
                IsMelting = false;
                return;
            }

            _cooldown -= Time.deltaTime;
            if (_cooldown > 0f)
            {
                return;
            }

            _cooldown = _interval;
            IsMelting = MeltWhereAimed() != null;
        }

        /// <summary>Melts the ground the aim is pointing at; returns the zone, or null if out of reach.</summary>
        public MeltZone MeltWhereAimed()
        {
            if (!Physics.Raycast(_aim.position, _aim.forward, out RaycastHit hit, _range, _groundMask, QueryTriggerInteraction.Ignore)
                || !IsGround(hit))
            {
                return null;
            }

            MeltZone existing = MeltZone.FindAt(hit.point);
            if (existing != null)
            {
                existing.Refresh();
                return existing;
            }

            return Instantiate(_zonePrefab, hit.point, Quaternion.identity);
        }

        /// <summary>Upward-facing surface that is not a character: snow on the ground can melt, people cannot.</summary>
        private static bool IsGround(RaycastHit hit)
        {
            return hit.normal.y > 0.7f
                   && hit.collider.GetComponentInParent<CharacterController>() == null
                   && hit.collider.GetComponentInParent<IDamageable>() == null;
        }
    }
}
