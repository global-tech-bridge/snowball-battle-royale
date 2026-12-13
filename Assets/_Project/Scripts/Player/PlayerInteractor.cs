using System.Collections.Generic;
using SnowballBattleRoyale.Items;
using UnityEngine;

namespace SnowballBattleRoyale.Player
{
    /// <summary>
    /// Finds the nearest cabin with something inside within reach and, on E, moves its contents into
    /// the inventory. The HUD reads <see cref="Target"/> to show the prompt.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PlayerInteractor : MonoBehaviour
    {
        [SerializeField]
        private PlayerInputReader _input;

        [SerializeField]
        private InventoryHolder _holder;

        [Tooltip("How close (m) to a cabin's interaction point the player must be.")]
        [SerializeField, Min(0.5f)]
        private float _reach = 2.5f;

        /// <summary>Cabin the player can search right now, or null.</summary>
        public LootContainer Target { get; private set; }

        /// <summary>Items from the last search (empty if nothing fitted).</summary>
        public IReadOnlyList<ItemSO> LastTaken { get; private set; } = new List<ItemSO>();

        /// <summary>Time.time of the last search, for HUD messages.</summary>
        public float LastSearchTime { get; private set; } = float.NegativeInfinity;

        private void Awake()
        {
            if (_input == null)
            {
                _input = GetComponent<PlayerInputReader>();
            }

            if (_holder == null)
            {
                _holder = GetComponent<InventoryHolder>();
            }
        }

        private void Update()
        {
            Target = FindTarget();

            if (Target != null && _holder != null && _input != null && _input.InteractPressedThisFrame)
            {
                LastTaken = Target.TakeInto(_holder.Inventory);
                LastSearchTime = Time.time;
            }
        }

        private LootContainer FindTarget()
        {
            LootContainer best = null;
            float bestDistance = _reach;
            Vector3 position = transform.position;

            foreach (LootContainer container in LootContainer.All)
            {
                if (!container.HasItems)
                {
                    continue;
                }

                Vector3 point = container.InteractionPoint;

                // Horizontal reach, but ignore cabins on a different floor or hillside.
                if (Mathf.Abs(point.y - position.y) > 2f)
                {
                    continue;
                }

                float distance = Vector2.Distance(new Vector2(point.x, point.z), new Vector2(position.x, position.z));
                if (distance <= bestDistance)
                {
                    best = container;
                    bestDistance = distance;
                }
            }

            return best;
        }
    }
}
