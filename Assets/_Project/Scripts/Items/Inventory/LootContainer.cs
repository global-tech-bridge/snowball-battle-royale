using System;
using System.Collections.Generic;
using SnowballBattleRoyale.Domain;
using SnowballBattleRoyale.World;
using UnityEngine;

namespace SnowballBattleRoyale.Items
{
    /// <summary>
    /// The items inside a cabin. Rolled from a <see cref="LootTableSO"/> when the cabin appears
    /// (or set by hand in a sandbox). The cabin's beacon shows while anything is left inside.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class LootContainer : MonoBehaviour
    {
        private static readonly List<LootContainer> Containers = new List<LootContainer>();

        [SerializeField]
        private LootTableSO _table;

        [Tooltip("Roll the contents from the table on Awake. Off for hand-placed loot.")]
        [SerializeField]
        private bool _rollOnAwake = true;

        [SerializeField]
        private List<ItemSO> _contents = new List<ItemSO>();

        private CabinBeacon _beacon;
        private Cabin _cabin;

        public static IReadOnlyList<LootContainer> All => Containers;

        public event Action<LootContainer> Changed;

        public IReadOnlyList<ItemSO> Contents => _contents;

        public bool HasItems => _contents.Count > 0;

        /// <summary>Where a player stands to search it (the cabin's interaction point).</summary>
        public Vector3 InteractionPoint => _cabin != null ? _cabin.InteractionPoint.position : transform.position;

        private void Awake()
        {
            _cabin = GetComponent<Cabin>();
            _beacon = GetComponentInChildren<CabinBeacon>(true);

            if (_rollOnAwake && _contents.Count == 0 && _table != null)
            {
                _contents.AddRange(_table.RollFor(transform.position));
            }

            RefreshBeacon();
        }

        private void OnEnable() => Containers.Add(this);

        private void OnDisable() => Containers.Remove(this);

        public void SetContents(IEnumerable<ItemSO> items)
        {
            _contents.Clear();
            _contents.AddRange(items);
            RefreshBeacon();
            Changed?.Invoke(this);
        }

        /// <summary>
        /// Moves everything that fits into <paramref name="inventory"/>; anything that does not fit
        /// stays behind. Returns what was taken.
        /// </summary>
        public List<ItemSO> TakeInto(InventorySystem inventory)
        {
            var taken = new List<ItemSO>();
            for (int i = 0; i < _contents.Count;)
            {
                if (inventory.TryAdd(_contents[i]) > 0)
                {
                    taken.Add(_contents[i]);
                    _contents.RemoveAt(i);
                }
                else
                {
                    i++;
                }
            }

            if (taken.Count > 0)
            {
                RefreshBeacon();
                Changed?.Invoke(this);
            }

            return taken;
        }

        private void RefreshBeacon()
        {
            if (_beacon != null)
            {
                _beacon.SetVisible(HasItems);
            }
        }
    }
}
