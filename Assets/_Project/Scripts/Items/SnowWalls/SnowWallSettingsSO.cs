using UnityEngine;

namespace SnowballBattleRoyale.Items
{
    [CreateAssetMenu(fileName = "SnowWallSettingsSO", menuName = "Snowball/Combat/Snow Wall Settings", order = 1)]
    public sealed class SnowWallSettingsSO : ScriptableObject
    {
        [Tooltip("Snowballs consumed per wall.")]
        [SerializeField, Min(0)]
        private int _cost = 3;

        [Tooltip("Width x height x thickness (m).")]
        [SerializeField]
        private Vector3 _size = new Vector3(3f, 1.5f, 0.8f);

        [Tooltip("Builder-to-wall-centre distance (m).")]
        [SerializeField, Min(0.5f)]
        private float _distance = 2.2f;

        [Tooltip("How far the wall extends below the ground so slopes leave no gap underneath (m).")]
        [SerializeField, Min(0f)]
        private float _sinkDepth = 0.3f;

        [Tooltip("Seconds for the wall to rise out of the snow.")]
        [SerializeField, Min(0f)]
        private float _riseDuration = 0.25f;

        [SerializeField]
        private LayerMask _groundMask = ~0;

        [SerializeField]
        private SnowWall _wallPrefab;

        public int Cost => _cost;

        public Vector3 Size => _size;

        public float Distance => _distance;

        public float SinkDepth => _sinkDepth;

        public float RiseDuration => _riseDuration;

        public LayerMask GroundMask => _groundMask;

        public SnowWall WallPrefab => _wallPrefab;
    }
}
