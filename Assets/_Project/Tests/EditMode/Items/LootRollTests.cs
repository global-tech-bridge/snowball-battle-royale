using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using SnowballBattleRoyale.Domain;
using SnowballBattleRoyale.Items;

namespace SnowballBattleRoyale.Tests.EditMode.Items
{
    public sealed class LootRollTests
    {
        private static readonly IReadOnlyList<(ItemKind Kind, float Weight)> Table = new[]
        {
            (ItemKind.Flashlight, 1f),
            (ItemKind.Boots, 1f),
            (ItemKind.Shovel, 0f),
        };

        [Test]
        public void SameSeed_SameLoot()
        {
            Assert.That(LootRoll.Roll(Table, 42, 1, 2), Is.EqualTo(LootRoll.Roll(Table, 42, 1, 2)));
        }

        [Test]
        public void RollsBetweenMinAndMaxItems()
        {
            for (int seed = 0; seed < 200; seed++)
            {
                Assert.That(LootRoll.Roll(Table, seed, 1, 2).Count, Is.InRange(1, 2));
            }
        }

        [Test]
        public void ZeroWeightItems_NeverAppear()
        {
            for (int seed = 0; seed < 200; seed++)
            {
                Assert.That(LootRoll.Roll(Table, seed, 1, 2), Has.No.Member(ItemKind.Shovel));
            }
        }

        [Test]
        public void OneCabin_NeverHoldsTheSameItemTwice()
        {
            for (int seed = 0; seed < 200; seed++)
            {
                List<ItemKind> loot = LootRoll.Roll(Table, seed, 2, 2);
                Assert.That(loot.Distinct().Count(), Is.EqualTo(loot.Count));
            }
        }

        [Test]
        public void DifferentSeeds_VaryTheLoot()
        {
            var distinct = new HashSet<string>();
            for (int seed = 0; seed < 50; seed++)
            {
                distinct.Add(string.Join(",", LootRoll.Roll(Table, seed, 1, 2)));
            }

            Assert.That(distinct.Count, Is.GreaterThan(2));
        }

        [Test]
        public void SeedFromPosition_IsStableForTheSameSpot()
        {
            Assert.That(LootRoll.SeedFor(7, 12.3f, -45.6f), Is.EqualTo(LootRoll.SeedFor(7, 12.3f, -45.6f)));
            Assert.That(LootRoll.SeedFor(7, 12.3f, -45.6f), Is.Not.EqualTo(LootRoll.SeedFor(7, 30f, -45.6f)));
        }
    }
}
