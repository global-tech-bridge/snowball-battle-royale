using System.Collections.Generic;
using SnowballBattleRoyale.Core;
using UnityEngine;

namespace SnowballBattleRoyale.Items
{
    /// <summary>
    /// A one-shot particle effect that returns itself to its pool when it has finished playing.
    /// </summary>
    [RequireComponent(typeof(ParticleSystem))]
    public sealed class PooledEffect : MonoBehaviour
    {
        private static readonly Dictionary<PooledEffect, ComponentPool<PooledEffect>> Pools =
            new Dictionary<PooledEffect, ComponentPool<PooledEffect>>();

        private ParticleSystem _particles;
        private ComponentPool<PooledEffect> _owner;

        /// <summary>Plays <paramref name="prefab"/> at a point, reusing a finished instance if one is idle.</summary>
        public static PooledEffect Play(PooledEffect prefab, Vector3 position, Vector3 normal)
        {
            if (prefab == null)
            {
                return null;
            }

            if (!Pools.TryGetValue(prefab, out ComponentPool<PooledEffect> pool))
            {
                pool = new ComponentPool<PooledEffect>(prefab);
                Pools[prefab] = pool;
            }

            PooledEffect effect = pool.Get();
            effect._owner = pool;
            effect.transform.SetPositionAndRotation(
                position,
                normal.sqrMagnitude > 0f ? Quaternion.LookRotation(normal) : Quaternion.identity);
            effect.Particles.Clear(true);
            effect.Particles.Play(true);
            return effect;
        }

        private ParticleSystem Particles => _particles != null ? _particles : _particles = GetComponent<ParticleSystem>();

        private void Update()
        {
            if (_owner != null && !Particles.IsAlive(true))
            {
                _owner.Release(this);
            }
        }
    }
}
