using System;
using SnowballBattleRoyale.Domain;
using UnityEngine;

namespace SnowballBattleRoyale.Items
{
    public enum ThrowResult
    {
        Thrown,
        OnCooldown,
        NoSnowballs,
    }

    /// <summary>
    /// Throws snowballs from an eye position along an aim direction. Shared by the player (aim = the
    /// camera) and bots (Phase 7, aim = their own targeting), so both obey the same cooldown, ammo,
    /// physics and cold-accuracy rules.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SnowballThrower : MonoBehaviour
    {
        [SerializeField]
        private SnowballSettingsSO _settings;

        [SerializeField]
        private SnowballCarrier _carrier;

        [Tooltip("Root of the thrower; its colliders are never hit by its own snowballs.")]
        [SerializeField]
        private Transform _owner;

        private ThrowAccuracy _accuracy;
        private float _nextThrowTime;

        /// <summary>Raised for each snowball thrown.</summary>
        public event Action<Snowball> Thrown;

        public SnowballSettingsSO Settings => _settings;

        public SnowballCarrier Carrier => _carrier;

        public bool IsOnCooldown => Time.time < _nextThrowTime;

        private void Awake()
        {
            if (_carrier == null)
            {
                _carrier = GetComponentInParent<SnowballCarrier>();
            }

            if (_owner == null)
            {
                _owner = transform.root;
            }
        }

        /// <param name="cold">Thrower's cold percentage (0-100); from the threshold up, aim scatters.</param>
        /// <param name="extraSpreadDegrees">Additional scatter on top of cold, e.g. a bot's skill level.</param>
        public ThrowResult TryThrow(Vector3 eye, Vector3 aim, float cold, float extraSpreadDegrees = 0f)
        {
            if (_settings == null || _settings.SnowballPrefab == null)
            {
                return ThrowResult.NoSnowballs;
            }

            if (IsOnCooldown)
            {
                return ThrowResult.OnCooldown;
            }

            if (_carrier == null || !_carrier.Pouch.TryConsume(1))
            {
                return ThrowResult.NoSnowballs;
            }

            _accuracy ??= new ThrowAccuracy(_settings.ColdThreshold, _settings.SpreadAtThreshold, _settings.SpreadAtMaxCold);
            float spread = _accuracy.SpreadDegrees(cold) + Mathf.Max(0f, extraSpreadDegrees);
            Vector3 direction = ThrowAccuracy.Deviate(aim, spread, UnityEngine.Random.value, UnityEngine.Random.value);

            Vector3 origin = eye + (aim.normalized * _settings.SpawnDistance);
            Snowball ball = Snowball.Launch(_settings, origin, direction, _owner != null ? _owner.gameObject : gameObject);

            _nextThrowTime = Time.time + _settings.ThrowCooldown;
            CombatEvents.RaiseThrown(origin, _owner != null ? _owner.gameObject : gameObject);
            Thrown?.Invoke(ball);
            return ThrowResult.Thrown;
        }
    }
}
