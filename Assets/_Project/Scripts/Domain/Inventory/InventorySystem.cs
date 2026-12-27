using System;
using System.Collections.Generic;

namespace SnowballBattleRoyale.Domain
{
    /// <summary>One inventory slot. Read-only to everyone but <see cref="InventorySystem"/>.</summary>
    public sealed class InventorySlot
    {
        public IItemDefinition Item { get; internal set; }

        public int Count { get; internal set; }

        public bool IsEquipped { get; internal set; }

        /// <summary>Per-item state such as a flashlight's battery, 0-1. Fresh items start full.</summary>
        public float Charge { get; internal set; } = 1f;

        public bool IsEmpty => Item == null || Count <= 0;

        internal void Clear()
        {
            Item = null;
            Count = 0;
            IsEquipped = false;
            Charge = 1f;
        }
    }

    /// <summary>
    /// The 8-slot inventory. Snowballs share a single stack of up to 10; every other item takes a
    /// slot of its own. Gear in a slot is switched on and off with <see cref="ToggleEquip"/>.
    /// </summary>
    public sealed class InventorySystem
    {
        public const int DefaultSlotCount = 8;

        private readonly InventorySlot[] _slots;

        public InventorySystem(int slotCount = DefaultSlotCount)
        {
            if (slotCount < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(slotCount), "Need at least one slot.");
            }

            _slots = new InventorySlot[slotCount];
            for (int i = 0; i < slotCount; i++)
            {
                _slots[i] = new InventorySlot();
            }
        }

        /// <summary>Raised after any change: contents, equipping, selection or charge.</summary>
        public event Action Changed;

        public IReadOnlyList<InventorySlot> Slots => _slots;

        public int SelectedIndex { get; private set; }

        public InventorySlot Selected => _slots[SelectedIndex];

        public bool IsFull => FirstEmpty() < 0;

        public int CountOf(IItemDefinition item)
        {
            int total = 0;
            foreach (InventorySlot slot in _slots)
            {
                if (!slot.IsEmpty && slot.Item == item)
                {
                    total += slot.Count;
                }
            }

            return total;
        }

        public bool Has(IItemDefinition item) => CountOf(item) > 0;

        public bool HasKind(ItemKind kind) => FindKind(kind) >= 0;

        /// <summary>Index of the first slot holding <paramref name="kind"/>, or -1.</summary>
        public int FindKind(ItemKind kind)
        {
            for (int i = 0; i < _slots.Length; i++)
            {
                if (!_slots[i].IsEmpty && _slots[i].Item.Kind == kind)
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>Whether at least one more <paramref name="item"/> would fit.</summary>
        public bool CanAccept(IItemDefinition item)
        {
            if (item.MaxStack > 1)
            {
                int stack = FindStack(item);
                return stack >= 0 ? _slots[stack].Count < item.MaxStack : !IsFull;
            }

            return !IsFull;
        }

        /// <summary>Adds up to <paramref name="count"/>; returns how many fit.</summary>
        public int TryAdd(IItemDefinition item, int count = 1)
        {
            if (item == null || count <= 0)
            {
                return 0;
            }

            int added = item.MaxStack > 1 ? AddToStack(item, count) : AddSingles(item, count);
            if (added > 0)
            {
                Changed?.Invoke();
            }

            return added;
        }

        /// <summary>Removes exactly <paramref name="count"/>, or nothing if there are fewer.</summary>
        public bool TryRemove(IItemDefinition item, int count = 1)
        {
            if (item == null || count <= 0 || CountOf(item) < count)
            {
                return false;
            }

            int remaining = count;
            for (int i = _slots.Length - 1; i >= 0 && remaining > 0; i--)
            {
                InventorySlot slot = _slots[i];
                if (slot.IsEmpty || slot.Item != item)
                {
                    continue;
                }

                int taken = Math.Min(remaining, slot.Count);
                slot.Count -= taken;
                remaining -= taken;
                if (slot.Count <= 0)
                {
                    slot.Clear();
                }
            }

            Changed?.Invoke();
            return true;
        }

        /// <summary>Switches gear in <paramref name="index"/> on or off. False for empty slots and non-gear.</summary>
        public bool ToggleEquip(int index)
        {
            if (!IsValid(index) || _slots[index].IsEmpty || !_slots[index].Item.IsEquippable)
            {
                return false;
            }

            _slots[index].IsEquipped = !_slots[index].IsEquipped;
            Changed?.Invoke();
            return true;
        }

        public void SetEquipped(int index, bool equipped)
        {
            if (!IsValid(index) || _slots[index].IsEmpty || !_slots[index].Item.IsEquippable
                || _slots[index].IsEquipped == equipped)
            {
                return;
            }

            _slots[index].IsEquipped = equipped;
            Changed?.Invoke();
        }

        public bool IsEquipped(ItemKind kind) => FindEquipped(kind) >= 0;

        /// <summary>Index of an equipped slot of <paramref name="kind"/>, or -1.</summary>
        public int FindEquipped(ItemKind kind)
        {
            for (int i = 0; i < _slots.Length; i++)
            {
                if (!_slots[i].IsEmpty && _slots[i].IsEquipped && _slots[i].Item.Kind == kind)
                {
                    return i;
                }
            }

            return -1;
        }

        public void Select(int index)
        {
            if (!IsValid(index) || index == SelectedIndex)
            {
                return;
            }

            SelectedIndex = index;
            Changed?.Invoke();
        }

        public void SetCharge(int index, float charge01)
        {
            if (!IsValid(index) || _slots[index].IsEmpty)
            {
                return;
            }

            float clamped = Math.Clamp(charge01, 0f, 1f);
            // Exact compare: a near-empty battery must still reach 0.
            if (_slots[index].Charge == clamped)
            {
                return;
            }

            _slots[index].Charge = clamped;
            Changed?.Invoke();
        }

        private int AddToStack(IItemDefinition item, int count)
        {
            int index = FindStack(item);
            if (index < 0)
            {
                index = FirstEmpty();
                if (index < 0)
                {
                    return 0;
                }

                _slots[index].Clear();
                _slots[index].Item = item;
            }

            int added = Math.Min(count, item.MaxStack - _slots[index].Count);
            _slots[index].Count += added;
            return added;
        }

        private int AddSingles(IItemDefinition item, int count)
        {
            int added = 0;
            while (added < count)
            {
                int index = FirstEmpty();
                if (index < 0)
                {
                    break;
                }

                _slots[index].Clear();
                _slots[index].Item = item;
                _slots[index].Count = 1;
                added++;
            }

            return added;
        }

        private int FindStack(IItemDefinition item)
        {
            for (int i = 0; i < _slots.Length; i++)
            {
                if (!_slots[i].IsEmpty && _slots[i].Item == item)
                {
                    return i;
                }
            }

            return -1;
        }

        private int FirstEmpty()
        {
            for (int i = 0; i < _slots.Length; i++)
            {
                if (_slots[i].IsEmpty)
                {
                    return i;
                }
            }

            return -1;
        }

        private bool IsValid(int index) => index >= 0 && index < _slots.Length;
    }
}
