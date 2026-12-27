using System.Collections.Generic;
using SnowballBattleRoyale.Domain;
using SnowballBattleRoyale.World;
using UnityEngine;

namespace SnowballBattleRoyale.Items
{
    /// <summary>
    /// Picks what a cabin holds: between a minimum and maximum number of different items, weighted.
    /// Deterministic for a seed, so the same world always stocks the same cabins.
    /// </summary>
    public static class LootRoll
    {
        public static List<ItemKind> Roll(IReadOnlyList<(ItemKind Kind, float Weight)> table, int seed, int minItems, int maxItems)
        {
            var random = new DeterministicRandom(seed);
            var pool = new List<(ItemKind Kind, float Weight)>();
            foreach ((ItemKind kind, float weight) in table)
            {
                if (weight > 0f)
                {
                    pool.Add((kind, weight));
                }
            }

            int count = random.NextInt(minItems, maxItems + 1);
            var picked = new List<ItemKind>(count);

            // Without replacement: a cabin never holds two of the same item.
            while (picked.Count < count && pool.Count > 0)
            {
                var weights = new float[pool.Count];
                for (int i = 0; i < pool.Count; i++)
                {
                    weights[i] = pool[i].Weight;
                }

                int index = random.PickWeighted(weights);
                picked.Add(pool[index].Kind);
                pool.RemoveAt(index);
            }

            return picked;
        }

        /// <summary>Seed for the container at world XZ (<paramref name="x"/>, <paramref name="z"/>).</summary>
        public static int SeedFor(int tableSeed, float x, float z)
        {
            int cellX = Mathf.RoundToInt(x * 10f);
            int cellZ = Mathf.RoundToInt(z * 10f);
            return DeterministicRandom.Derive(DeterministicRandom.Derive(tableSeed, cellX), cellZ);
        }
    }
}
