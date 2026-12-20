using System.Collections.Generic;
using SnowballBattleRoyale.Domain;
using UnityEngine;

namespace SnowballBattleRoyale.World
{
    /// <summary>
    /// A melted patch of ground (see <see cref="MeltZoneState"/>). Shows as dark wet snow that fades as
    /// it refreezes, then removes itself. Characters standing on it warm up slowly.
    /// </summary>
    public sealed class MeltZone : MonoBehaviour
    {
        private static readonly List<MeltZone> Zones = new List<MeltZone>();

        [Tooltip("Disc shown on the ground; its material colour alpha fades with the remaining lifetime.")]
        [SerializeField]
        private Renderer _visual;

        [SerializeField, Min(0.1f)]
        private float _radius = 2f;

        [SerializeField, Min(0.1f)]
        private float _lifetime = MeltZoneState.DefaultLifetime;

        private MaterialPropertyBlock _block;
        private Color _baseColor = Color.black;

        public static IReadOnlyList<MeltZone> All => Zones;

        public MeltZoneState State { get; private set; }

        /// <summary>Whether <paramref name="position"/> is on any live melt zone.</summary>
        public static bool AnyContains(Vector3 position)
        {
            foreach (MeltZone zone in Zones)
            {
                if (zone.State != null && zone.State.Contains(position))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>Live zone covering <paramref name="position"/>, if any (so a light can keep it melted).</summary>
        public static MeltZone FindAt(Vector3 position)
        {
            foreach (MeltZone zone in Zones)
            {
                if (zone.State != null && zone.State.Contains(position))
                {
                    return zone;
                }
            }

            return null;
        }

        private void Awake()
        {
            State = new MeltZoneState(transform.position, _radius, _lifetime);
            if (_visual != null)
            {
                _visual.transform.localScale = new Vector3(_radius * 2f, _visual.transform.localScale.y, _radius * 2f);
                if (_visual.sharedMaterial != null && _visual.sharedMaterial.HasProperty("_BaseColor"))
                {
                    _baseColor = _visual.sharedMaterial.GetColor("_BaseColor");
                }
            }
        }

        private void OnEnable() => Zones.Add(this);

        private void OnDisable() => Zones.Remove(this);

        private void Update()
        {
            State.Tick(Time.deltaTime);
            UpdateVisual();

            if (!State.IsAlive)
            {
                Destroy(gameObject);
            }
        }

        public void Refresh() => State.Refresh();

        private void UpdateVisual()
        {
            if (_visual == null)
            {
                return;
            }

            _block ??= new MaterialPropertyBlock();
            Color color = _baseColor;
            color.a *= State.Remaining01;
            _block.SetColor("_BaseColor", color);
            _visual.SetPropertyBlock(_block);
        }
    }
}
