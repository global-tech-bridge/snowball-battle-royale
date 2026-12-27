using System.Linq;
using NUnit.Framework;
using SnowballBattleRoyale.Domain;

namespace SnowballBattleRoyale.Tests.EditMode.Items
{
    public sealed class InventorySystemTests
    {
        private InventorySystem _inventory;

        [SetUp]
        public void SetUp() => _inventory = new InventorySystem();

        // ---------- slots ----------

        [Test]
        public void HasEightEmptySlots()
        {
            Assert.That(_inventory.Slots.Count, Is.EqualTo(8));
            Assert.That(_inventory.Slots.All(s => s.IsEmpty), Is.True);
        }

        [Test]
        public void SingleItems_TakeOneSlotEach()
        {
            _inventory.TryAdd(TestItem.Boots);
            _inventory.TryAdd(TestItem.Lighter);

            Assert.That(_inventory.Slots.Count(s => !s.IsEmpty), Is.EqualTo(2));
        }

        [Test]
        public void TwoOfANonStackingItem_TakeTwoSlots()
        {
            int added = _inventory.TryAdd(TestItem.Wood, 2);

            Assert.That(added, Is.EqualTo(2));
            Assert.That(_inventory.Slots.Count(s => s.Item == TestItem.Wood), Is.EqualTo(2));
        }

        [Test]
        public void FullInventory_RefusesNewItems()
        {
            for (int i = 0; i < 8; i++)
            {
                _inventory.TryAdd(TestItem.Wood);
            }

            Assert.That(_inventory.TryAdd(TestItem.Boots), Is.EqualTo(0));
            Assert.That(_inventory.IsFull, Is.True);
            Assert.That(_inventory.Has(TestItem.Boots), Is.False);
        }

        // ---------- snowball stack ----------

        [Test]
        public void Snowballs_StackUpToTen()
        {
            int added = _inventory.TryAdd(TestItem.Snowball, 7);
            added += _inventory.TryAdd(TestItem.Snowball, 7);

            Assert.That(added, Is.EqualTo(10));
            Assert.That(_inventory.CountOf(TestItem.Snowball), Is.EqualTo(10));
        }

        [Test]
        public void Snowballs_NeverSpillIntoASecondSlot()
        {
            _inventory.TryAdd(TestItem.Snowball, 25);

            Assert.That(_inventory.Slots.Count(s => s.Item == TestItem.Snowball), Is.EqualTo(1));
        }

        [Test]
        public void Snowballs_NeedAFreeSlotForTheirFirstStack()
        {
            for (int i = 0; i < 8; i++)
            {
                _inventory.TryAdd(TestItem.Wood);
            }

            Assert.That(_inventory.CanAccept(TestItem.Snowball), Is.False);
            Assert.That(_inventory.TryAdd(TestItem.Snowball, 3), Is.EqualTo(0));
        }

        [Test]
        public void UsingTheLastSnowball_FreesItsSlot()
        {
            _inventory.TryAdd(TestItem.Snowball, 2);

            Assert.That(_inventory.TryRemove(TestItem.Snowball, 2), Is.True);
            Assert.That(_inventory.Slots.All(s => s.IsEmpty), Is.True);
        }

        // ---------- removing ----------

        [Test]
        public void TryRemove_FailsWithoutChangingAnythingWhenThereAreTooFew()
        {
            _inventory.TryAdd(TestItem.Snowball, 2);

            Assert.That(_inventory.TryRemove(TestItem.Snowball, 3), Is.False);
            Assert.That(_inventory.CountOf(TestItem.Snowball), Is.EqualTo(2));
        }

        [Test]
        public void RemovingAnEquippedItem_ClearsItsSlot()
        {
            _inventory.TryAdd(TestItem.Boots);
            _inventory.ToggleEquip(0);

            _inventory.TryRemove(TestItem.Boots, 1);

            Assert.That(_inventory.IsEquipped(ItemKind.Boots), Is.False);
            Assert.That(_inventory.Slots[0].IsEmpty, Is.True);
        }

        // ---------- equipping ----------

        [Test]
        public void ToggleEquip_SwitchesGearOnAndOff()
        {
            _inventory.TryAdd(TestItem.Boots);

            Assert.That(_inventory.ToggleEquip(0), Is.True);
            Assert.That(_inventory.IsEquipped(ItemKind.Boots), Is.True);

            _inventory.ToggleEquip(0);
            Assert.That(_inventory.IsEquipped(ItemKind.Boots), Is.False);
        }

        [Test]
        public void NonGear_CannotBeEquipped()
        {
            _inventory.TryAdd(TestItem.Lighter);

            Assert.That(_inventory.ToggleEquip(0), Is.False);
            Assert.That(_inventory.Slots[0].IsEquipped, Is.False);
        }

        [Test]
        public void EmptySlot_CannotBeEquipped()
        {
            Assert.That(_inventory.ToggleEquip(3), Is.False);
        }

        [Test]
        public void SetEquipped_CanForceGearOff()
        {
            _inventory.TryAdd(TestItem.Flashlight);
            _inventory.ToggleEquip(0);

            _inventory.SetEquipped(0, false);

            Assert.That(_inventory.IsEquipped(ItemKind.Flashlight), Is.False);
        }

        // ---------- selection ----------

        [Test]
        public void Select_ChoosesASlotAndIgnoresOutOfRange()
        {
            _inventory.Select(4);
            Assert.That(_inventory.SelectedIndex, Is.EqualTo(4));

            _inventory.Select(12);
            Assert.That(_inventory.SelectedIndex, Is.EqualTo(4));
        }

        // ---------- per-item state ----------

        [Test]
        public void NewItems_StartFullyCharged()
        {
            _inventory.TryAdd(TestItem.Flashlight);

            Assert.That(_inventory.Slots[0].Charge, Is.EqualTo(1f));
        }

        [Test]
        public void Charge_IsStoredPerSlotAndClamped()
        {
            _inventory.TryAdd(TestItem.Flashlight);

            _inventory.SetCharge(0, 0.4f);
            Assert.That(_inventory.Slots[0].Charge, Is.EqualTo(0.4f).Within(1e-5f));

            _inventory.SetCharge(0, -2f);
            Assert.That(_inventory.Slots[0].Charge, Is.EqualTo(0f));
        }

        // ---------- notifications ----------

        [Test]
        public void Changed_IsRaisedForEveryChange()
        {
            int changes = 0;
            _inventory.Changed += () => changes++;

            _inventory.TryAdd(TestItem.Boots);
            _inventory.ToggleEquip(0);
            _inventory.Select(2);
            _inventory.TryRemove(TestItem.Boots, 1);

            Assert.That(changes, Is.EqualTo(4));
        }

        [Test]
        public void Changed_IsNotRaisedWhenNothingHappens()
        {
            for (int i = 0; i < 8; i++)
            {
                _inventory.TryAdd(TestItem.Wood);
            }

            int changes = 0;
            _inventory.Changed += () => changes++;

            _inventory.TryAdd(TestItem.Boots);
            _inventory.TryRemove(TestItem.Lighter, 1);
            _inventory.ToggleEquip(0);

            Assert.That(changes, Is.EqualTo(0));
        }

        [Test]
        public void SetCharge_ReachesZeroFromAnAlmostEmptyBattery()
        {
            _inventory.TryAdd(TestItem.Flashlight);
            _inventory.SetCharge(0, 1e-7f);

            _inventory.SetCharge(0, 0f);

            Assert.That(_inventory.Slots[0].Charge, Is.EqualTo(0f));
        }
    }
}
