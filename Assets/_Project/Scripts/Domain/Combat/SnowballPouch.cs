using System;

namespace SnowballBattleRoyale.Domain
{
    /// <summary>
    /// The snowballs someone is carrying. Throwing uses one, a snow wall three; digging packs the
    /// removed snow into new ones. Phase 6 moves this into the inventory's snowball slot.
    /// </summary>
    public sealed class SnowballPouch
    {
        private float _snowBank;

        public SnowballPouch(int capacity, int initialCount)
        {
            if (capacity < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity must be at least 1.");
            }

            Capacity = capacity;
            Count = Math.Max(0, Math.Min(capacity, initialCount));
        }

        /// <summary>Raised with the new count whenever it changes.</summary>
        public event Action<int> Changed;

        public int Capacity { get; }

        public int Count { get; private set; }

        public bool IsFull => Count >= Capacity;

        public bool TryConsume(int amount)
        {
            if (amount <= 0 || Count < amount)
            {
                return false;
            }

            SetCount(Count - amount);
            return true;
        }

        /// <summary>Adds up to <paramref name="amount"/>; returns how many fit.</summary>
        public int Add(int amount)
        {
            if (amount <= 0)
            {
                return 0;
            }

            int added = Math.Min(amount, Capacity - Count);
            if (added > 0)
            {
                SetCount(Count + added);
            }

            return added;
        }

        /// <summary>
        /// Packs dug snow into snowballs. Fractions carry over between digs, so steady digging
        /// yields a steady supply. Snow dug while the pouch is full is lost.
        /// </summary>
        public int AddSnow(float cubicMetres, float snowballsPerCubicMetre)
        {
            if (IsFull)
            {
                _snowBank = 0f;
                return 0;
            }

            if (cubicMetres <= 0f || snowballsPerCubicMetre <= 0f)
            {
                return 0;
            }

            _snowBank += cubicMetres * snowballsPerCubicMetre;
            int whole = (int)Math.Floor(_snowBank + 1e-4f);
            _snowBank = Math.Max(0f, _snowBank - whole);

            return Add(whole);
        }

        private void SetCount(int value)
        {
            if (value == Count)
            {
                return;
            }

            Count = value;
            Changed?.Invoke(Count);
        }
    }
}
