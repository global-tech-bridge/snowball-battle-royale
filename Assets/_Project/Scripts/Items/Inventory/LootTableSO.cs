using System;
using System.Collections.Generic;
using SnowballBattleRoyale.Domain;
using UnityEngine;

namespace SnowballBattleRoyale.Items
{
    /// <summary>What cabins can hold and how likely each item is.</summary>
    [CreateAssetMenu(fileName = "LootTableSO", menuName = "Snowball/Items/Loot Table", order = 21)]
    public sealed class LootTableSO : ScriptableObject
    {
        [Serializable]
        public sealed class Entry
        {
            public ItemSO Item;

            [Min(0f)]
            public float Weight = 1f;
        }

        [SerializeField]
        private List<Entry> _entries = new List<Entry>();

        [SerializeField, Min(0)]
        private int _minItemsPerCabin = 1;

        [SerializeField, Min(1)]
        private int _maxItemsPerCabin = 2;

        [Tooltip("Mixed with each cabin's position; change it to restock every cabin differently.")]
        [SerializeField]
        private int _seed = 2026;

        public IReadOnlyList<Entry> Entries => _entries;

        public int Seed => _seed;

        /// <summary>Items for a cabin standing at <paramref name="position"/>.</summary>
        public List<ItemSO> RollFor(Vector3 position)
        {
            var table = new List<(ItemKind, float)>();
            var byKind = new Dictionary<ItemKind, ItemSO>();
            foreach (Entry entry in _entries)
            {
                if (entry.Item != null && !byKind.ContainsKey(entry.Item.Kind))
                {
                    table.Add((entry.Item.Kind, entry.Weight));
                    byKind[entry.Item.Kind] = entry.Item;
                }
            }

            int seed = LootRoll.SeedFor(_seed, position.x, position.z);
            var items = new List<ItemSO>();
            foreach (ItemKind kind in LootRoll.Roll(table, seed, _minItemsPerCabin, Mathf.Max(_minItemsPerCabin, _maxItemsPerCabin)))
            {
                items.Add(byKind[kind]);
            }

            return items;
        }

        /// <summary>Editor setup only.</summary>
        public void SetEntries(IEnumerable<(ItemSO Item, float Weight)> entries)
        {
            _entries.Clear();
            foreach ((ItemSO item, float weight) in entries)
            {
                _entries.Add(new Entry { Item = item, Weight = weight });
            }
        }
    }
}
