using System.Collections.Generic;
using UnityEngine;

namespace SnowballBattleRoyale.Core
{
    /// <summary>
    /// Reuses instances of a prefab instead of instantiating and destroying them every time.
    ///
    /// Unlike <c>UnityEngine.Pool.ObjectPool</c>, instances destroyed behind the pool's back (for
    /// example by a scene unload) are skipped rather than handed out again.
    /// </summary>
    public sealed class ComponentPool<T> where T : Component
    {
        private readonly T _prefab;
        private readonly Transform _parent;
        private readonly Stack<T> _idle = new Stack<T>();

        public ComponentPool(T prefab, Transform parent = null)
        {
            _prefab = prefab;
            _parent = parent;
        }

        /// <summary>How many instances this pool has ever created.</summary>
        public int CreatedCount { get; private set; }

        public int IdleCount => _idle.Count;

        public T Get()
        {
            while (_idle.Count > 0)
            {
                T pooled = _idle.Pop();
                if (pooled != null)
                {
                    pooled.gameObject.SetActive(true);
                    return pooled;
                }
            }

            T created = Object.Instantiate(_prefab, _parent);
            created.name = _prefab.name;
            CreatedCount++;
            return created;
        }

        public void Release(T instance)
        {
            if (instance == null)
            {
                return;
            }

            instance.gameObject.SetActive(false);
            _idle.Push(instance);
        }
    }
}
