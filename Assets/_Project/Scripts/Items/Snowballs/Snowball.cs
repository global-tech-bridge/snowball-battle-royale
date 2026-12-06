using System;
using System.Collections.Generic;
using SnowballBattleRoyale.Core;
using SnowballBattleRoyale.Domain;
using UnityEngine;

namespace SnowballBattleRoyale.Items
{
    /// <summary>
    /// A thrown snowball. Flies along a closed-form ballistic arc (<see cref="SnowballFlight"/>) and
    /// sphere-casts the segment covered each frame, so a 50 m/s ball cannot tunnel through a thin
    /// wall or a player between frames. The first thing it touches stops it; its thrower is ignored.
    /// </summary>
    public sealed class Snowball : MonoBehaviour
    {
        private const int MaxHits = 16;

        private static readonly Dictionary<Snowball, ComponentPool<Snowball>> Pools =
            new Dictionary<Snowball, ComponentPool<Snowball>>();

        private static readonly RaycastHit[] Hits = new RaycastHit[MaxHits];

        private SnowballFlight _flight;
        private SnowballSettingsSO _settings;
        private Transform _owner;
        private ComponentPool<Snowball> _pool;

        /// <summary>Snowballs currently in the air.</summary>
        public static int InFlight { get; private set; }

        public bool IsFlying => _flight != null;

        public GameObject Owner => _owner != null ? _owner.gameObject : null;

        public Vector3 Velocity => _flight?.Velocity ?? Vector3.zero;

        /// <summary>Takes a snowball from the pool (or makes one) and sends it flying.</summary>
        public static Snowball Launch(SnowballSettingsSO settings, Vector3 origin, Vector3 direction, GameObject owner)
        {
            Snowball prefab = settings.SnowballPrefab;
            if (!Pools.TryGetValue(prefab, out ComponentPool<Snowball> pool))
            {
                pool = new ComponentPool<Snowball>(prefab);
                Pools[prefab] = pool;
            }

            Snowball ball = pool.Get();
            ball._pool = pool;
            ball.Begin(settings, origin, direction.normalized * settings.Speed, owner);
            return ball;
        }

        /// <summary>Instances ever created for <paramref name="prefab"/>; lets tests confirm reuse.</summary>
        public static int CreatedCount(Snowball prefab)
        {
            return prefab != null && Pools.TryGetValue(prefab, out ComponentPool<Snowball> pool) ? pool.CreatedCount : 0;
        }

        private void Begin(SnowballSettingsSO settings, Vector3 origin, Vector3 velocity, GameObject owner)
        {
            _settings = settings;
            _owner = owner != null ? owner.transform : null;
            _flight = new SnowballFlight(origin, velocity, settings.Gravity, settings.Lifetime);
            transform.position = origin;
            InFlight++;
        }

        private void Update()
        {
            if (_flight == null)
            {
                return;
            }

            (Vector3 from, Vector3 to) = _flight.Step(Time.deltaTime);

            if (TrySweep(from, to, out RaycastHit hit))
            {
                Impact(hit, (to - from).normalized);
                return;
            }

            transform.position = to;

            if (_flight.IsExpired)
            {
                Finish();
            }
        }

        private bool TrySweep(Vector3 from, Vector3 to, out RaycastHit nearest)
        {
            nearest = default;
            Vector3 delta = to - from;
            float distance = delta.magnitude;
            if (distance < 1e-5f)
            {
                return false;
            }

            int count = Physics.SphereCastNonAlloc(
                from, _settings.Radius, delta / distance, Hits, distance, _settings.HitMask, QueryTriggerInteraction.Ignore);

            bool found = false;
            for (int i = 0; i < count; i++)
            {
                RaycastHit candidate = Hits[i];
                if (IsOwnedByThrower(candidate.collider) || (found && candidate.distance >= nearest.distance))
                {
                    continue;
                }

                // A cast that starts inside a collider reports distance 0 and no point.
                if (candidate.distance <= 0f)
                {
                    candidate.point = from;
                }

                nearest = candidate;
                found = true;
            }

            return found;
        }

        private bool IsOwnedByThrower(Collider collider)
        {
            return _owner != null && collider.transform.IsChildOf(_owner);
        }

        private void Impact(RaycastHit hit, Vector3 direction)
        {
            transform.position = hit.point;
            ImpactSurface surface = Classify(hit.collider);

            var damageable = hit.collider.GetComponentInParent<IDamageable>();
            if (damageable != null && !damageable.IsDead)
            {
                var info = new DamageInfo(_settings.Damage, hit.point, direction, Owner);
                DamageOutcome outcome = damageable.ApplyDamage(info);
                GameObject target = ((Component)damageable).gameObject;
                CombatEvents.RaiseDamaged(new DamageReport(target, info, outcome));

                if (outcome.Killed)
                {
                    PooledEffect.Play(_settings.DefeatEffect, target.transform.position + Vector3.up, Vector3.up);
                }
            }

            PooledEffect.Play(_settings.ImpactEffect, hit.point, hit.normal);
            CombatEvents.RaiseImpact(hit.point, surface);
            Finish();
        }

        private static ImpactSurface Classify(Collider collider)
        {
            if (collider.GetComponentInParent<IDamageable>() != null)
            {
                return ImpactSurface.Damageable;
            }

            if (collider.GetComponentInParent<SnowWall>() != null)
            {
                return ImpactSurface.Wall;
            }

            return collider is TerrainCollider ? ImpactSurface.Ground : ImpactSurface.Other;
        }

        private void Finish()
        {
            if (_flight == null)
            {
                return;
            }

            _flight = null;
            _owner = null;
            InFlight = Math.Max(0, InFlight - 1);

            if (_pool != null)
            {
                _pool.Release(this);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void OnDisable()
        {
            // Destroyed or deactivated mid-flight (e.g. scene unload): keep the in-flight count honest.
            if (_flight != null)
            {
                _flight = null;
                InFlight = Math.Max(0, InFlight - 1);
            }
        }
    }
}
