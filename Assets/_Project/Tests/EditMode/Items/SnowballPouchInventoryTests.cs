using NUnit.Framework;
using SnowballBattleRoyale.Domain;

namespace SnowballBattleRoyale.Tests.EditMode.Items
{
    /// <summary>The Phase 4 snowball pouch, now stored in the inventory's snowball slot.</summary>
    public sealed class SnowballPouchInventoryTests
    {
        private InventorySystem _inventory;
        private SnowballPouch _pouch;

        [SetUp]
        public void SetUp()
        {
            _inventory = new InventorySystem();
            _pouch = new SnowballPouch(_inventory, TestItem.Snowball, initialCount: 4);
        }

        [Test]
        public void StartingSnowballs_GoIntoTheInventory()
        {
            Assert.That(_inventory.CountOf(TestItem.Snowball), Is.EqualTo(4));
            Assert.That(_pouch.Count, Is.EqualTo(4));
        }

        [Test]
        public void Capacity_IsTheSnowballStackSize()
        {
            Assert.That(_pouch.Capacity, Is.EqualTo(10));
        }

        [Test]
        public void ThrowingUsesInventorySnowballs()
        {
            _pouch.TryConsume(3);

            Assert.That(_inventory.CountOf(TestItem.Snowball), Is.EqualTo(1));
        }

        [Test]
        public void PickingUpSnowballs_ShowsInThePouch()
        {
            _inventory.TryAdd(TestItem.Snowball, 2);

            Assert.That(_pouch.Count, Is.EqualTo(6));
        }

        [Test]
        public void Changed_FollowsTheSnowballCountOnly()
        {
            int changes = 0;
            _pouch.Changed += _ => changes++;

            _inventory.TryAdd(TestItem.Boots);       // not a snowball
            _pouch.TryConsume(1);

            Assert.That(changes, Is.EqualTo(1));
        }

        [Test]
        public void SnowballMaker_MultipliesWhatDiggingCollects()
        {
            _pouch.TryConsume(_pouch.Count);
            _pouch.CollectMultiplier = 3f;

            // 0.5 snowballs per m3: 1 m3 normally makes 0.5; with the maker, 1.5 -> 1 now, 0.5 banked.
            int added = _pouch.AddSnow(1f, snowballsPerCubicMetre: 0.5f);

            Assert.That(added, Is.EqualTo(1));
            Assert.That(_pouch.AddSnow(1f, 0.5f), Is.EqualTo(2), "0.5 banked + 1.5 = 2");
        }

        [Test]
        public void WithNoRoomForASnowballStack_DiggingCollectsNothing()
        {
            _pouch.TryConsume(_pouch.Count);
            for (int i = 0; i < 8; i++)
            {
                _inventory.TryAdd(TestItem.Wood);
            }

            Assert.That(_pouch.AddSnow(10f, 0.5f), Is.EqualTo(0));
        }

        [Test]
        public void StandalonePouch_StillWorksForBots()
        {
            var pouch = new SnowballPouch(10, 3);

            Assert.That(pouch.Count, Is.EqualTo(3));
            Assert.That(pouch.Capacity, Is.EqualTo(10));
        }
    }
}
