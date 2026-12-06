using System.Collections.Generic;
using SnowballBattleRoyale.Domain;
using UnityEngine;

namespace SnowballBattleRoyale.Items
{
    /// <summary>
    /// A built snow wall. Its BoxCollider (an oriented box in PhysX) physically stops characters and
    /// snowballs; <see cref="Box"/> is the same shape for placement checks and, in Phase 7, bot cover.
    /// The wall rises out of the snow when built.
    /// </summary>
    [RequireComponent(typeof(BoxCollider))]
    public sealed class SnowWall : MonoBehaviour
    {
        private static readonly List<SnowWall> Walls = new List<SnowWall>();

        [Tooltip("Visual child scaled to the wall size.")]
        [SerializeField]
        private Transform _visual;

        private float _riseDuration;
        private float _riseElapsed;
        private float _sinkDepth;

        public static IReadOnlyList<SnowWall> All => Walls;

        /// <summary>The wall's gameplay volume, from the ground up.</summary>
        public OrientedBox Box { get; private set; }

        public GameObject Builder { get; private set; }

        public bool IsRisen => _riseElapsed >= _riseDuration;

        /// <summary>Sizes and places the wall. <paramref name="box"/> spans from the ground upward.</summary>
        public void Initialize(OrientedBox box, float sinkDepth, float riseDuration, GameObject builder)
        {
            Box = box;
            Builder = builder;
            _sinkDepth = sinkDepth;
            _riseDuration = riseDuration;
            _riseElapsed = 0f;

            // The collider is placed at full height straight away: the wall must block from the
            // moment it is paid for, even while it is still visually rising.
            Vector3 size = box.HalfExtents * 2f;
            var collider = GetComponent<BoxCollider>();
            collider.size = new Vector3(size.x, size.y + sinkDepth, size.z);
            collider.center = new Vector3(0f, (size.y - sinkDepth) * 0.5f, 0f);

            transform.SetPositionAndRotation(
                new Vector3(box.Center.x, box.Bottom, box.Center.z),
                Quaternion.Euler(0f, box.YawDegrees, 0f));

            ApplyVisual(riseDuration <= 0f ? 1f : 0f);
        }

        private void OnEnable() => Walls.Add(this);

        private void OnDisable() => Walls.Remove(this);

        private void Update()
        {
            if (IsRisen)
            {
                return;
            }

            _riseElapsed += Time.deltaTime;
            ApplyVisual(_riseDuration <= 0f ? 1f : Mathf.Clamp01(_riseElapsed / _riseDuration));
        }

        private void ApplyVisual(float risen01)
        {
            if (_visual == null)
            {
                return;
            }

            Vector3 size = Box.HalfExtents * 2f;
            float totalHeight = size.y + _sinkDepth;

            // Slide up out of the ground rather than scaling, so the snow does not look squashed.
            _visual.localScale = new Vector3(size.x, totalHeight, size.z);
            float top = Mathf.Lerp(0f, size.y, risen01 * risen01 * (3f - (2f * risen01)));
            _visual.localPosition = new Vector3(0f, top - (totalHeight * 0.5f), 0f);
        }
    }
}
