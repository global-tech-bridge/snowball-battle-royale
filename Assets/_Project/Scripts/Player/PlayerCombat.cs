using SnowballBattleRoyale.Items;
using UnityEngine;

namespace SnowballBattleRoyale.Player
{
    /// <summary>
    /// Player side of combat: left click throws along the camera, Q builds a snow wall ahead.
    /// The rules themselves live in the shared <see cref="SnowballThrower"/> and
    /// <see cref="SnowWallBuilder"/>.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PlayerCombat : MonoBehaviour
    {
        [SerializeField]
        private PlayerInputReader _input;

        [SerializeField]
        private PlayerMovement _movement;

        [SerializeField]
        private PlayerLook _look;

        [Tooltip("Throw origin and aim; normally the player camera.")]
        [SerializeField]
        private Transform _aim;

        [SerializeField]
        private SnowballThrower _thrower;

        [SerializeField]
        private SnowWallBuilder _builder;

        public ThrowResult? LastThrow { get; private set; }

        public BuildResult? LastBuild { get; private set; }

        /// <summary>Time.time of the last build attempt, for HUD messages.</summary>
        public float LastBuildTime { get; private set; } = float.NegativeInfinity;

        private void Awake()
        {
            // Explicit comparisons: unassigned serialized references are Unity "fake nulls", which
            // the ??= operator does not treat as null.
            if (_input == null)
            {
                _input = GetComponent<PlayerInputReader>();
            }

            if (_movement == null)
            {
                _movement = GetComponent<PlayerMovement>();
            }

            if (_look == null)
            {
                _look = GetComponent<PlayerLook>();
            }

            if (_thrower == null)
            {
                _thrower = GetComponentInChildren<SnowballThrower>();
            }

            if (_builder == null)
            {
                _builder = GetComponentInChildren<SnowWallBuilder>();
            }

            if (_aim == null)
            {
                Camera playerCamera = GetComponentInChildren<Camera>();
                _aim = playerCamera != null ? playerCamera.transform : transform;
            }
        }

        private void Update()
        {
            if (_input == null || (_movement != null && _movement.Stats != null && _movement.Stats.IsDead))
            {
                return;
            }

            if (_input.ThrowPressedThisFrame && _thrower != null)
            {
                float cold = _movement != null && _movement.Stats != null ? _movement.Stats.Cold : 0f;
                LastThrow = _thrower.TryThrow(_aim.position, _aim.forward, cold);
            }

            if (_input.BuildPressedThisFrame && _builder != null)
            {
                float yaw = _look != null ? _look.Yaw : transform.eulerAngles.y;
                LastBuild = _builder.TryBuild(transform.position, yaw);
                LastBuildTime = Time.time;
            }
        }
    }
}
