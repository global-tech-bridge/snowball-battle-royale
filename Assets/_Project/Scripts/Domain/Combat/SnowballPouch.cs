using System;

namespace SnowballBattleRoyale.Domain
{
    /// <summary>
    /// The snowballs someone is carrying. Throwing uses one, a snow wall three; digging packs the
    /// removed snow into new ones.
    ///
    /// The count lives in an <see cref="InventorySystem"/>'s snowball stack: the player's real
    /// inventory, or a private one-slot inventory for characters without one (bots).
    /// </summary>
    public sealed class SnowballPouch
    {
        private readonly InventorySystem _inventory;
        private readonly IItemDefinition _snowball;
        private int _lastCount;
        private float _snowBank;

        /// <summary>A standalone pouch with its own single-slot store.</summary>
        public SnowballPouch(int capacity, int initialCount)
            : this(new InventorySystem(1), new StandaloneSnowball(capacity), initialCount)
        {
            if (capacity < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity must be at least 1.");
            }
        }

        /// <summary>A pouch backed by an inventory's snowball stack.</summary>
        public SnowballPouch(InventorySystem inventory, IItemDefinition snowball, int initialCount = 0)
        {
            _inventory = inventory ?? throw new ArgumentNullException(nameof(inventory));
            _snowball = snowball ?? throw new ArgumentNullException(nameof(snowball));

            if (initialCount > 0)
            {
                _inventory.TryAdd(_snowball, initialCount);
            }

            _lastCount = Count;
            _inventory.Changed += OnInventoryChanged;
        }

        /// <summary>Raised with the new count whenever it changes.</summary>
        public event Action<int> Changed;

        public int Capacity => _snowball.MaxStack;

        public int Count => _inventory.CountOf(_snowball);

        public bool IsFull => Count >= Capacity;

        /// <summary>Snow collected per dig is multiplied by this (the snowball maker makes it 3).</summary>
        public float CollectMultiplier { get; set; } = 1f;

        public bool TryConsume(int amount)
        {
            return amount > 0 && _inventory.TryRemove(_snowball, amount);
        }

        /// <summary>Adds up to <paramref name="amount"/>; returns how many fit.</summary>
        public int Add(int amount)
        {
            return amount > 0 ? _inventory.TryAdd(_snowball, amount) : 0;
        }

        /// <summary>
        /// Packs dug snow into snowballs. Fractions carry over between digs, so steady digging
        /// yields a steady supply. Snow dug while there is no room is lost.
        /// </summary>
        public int AddSnow(float cubicMetres, float snowballsPerCubicMetre)
        {
            if (!_inventory.CanAccept(_snowball))
            {
                _snowBank = 0f;
                return 0;
            }

            if (cubicMetres <= 0f || snowballsPerCubicMetre <= 0f)
            {
                return 0;
            }

            _snowBank += cubicMetres * snowballsPerCubicMetre * Math.Max(0f, CollectMultiplier);
            int whole = (int)Math.Floor(_snowBank + 1e-4f);
            _snowBank = Math.Max(0f, _snowBank - whole);

            return Add(whole);
        }

        private void OnInventoryChanged()
        {
            int count = Count;
            if (count == _lastCount)
            {
                return;
            }

            _lastCount = count;
            Changed?.Invoke(count);
        }

        private sealed class StandaloneSnowball : IItemDefinition
        {
            public StandaloneSnowball(int capacity) => MaxStack = Math.Max(1, capacity);

            public string Id => "snowball";

            public ItemKind Kind => ItemKind.Snowball;

            public int MaxStack { get; }

            public bool IsEquippable => false;

            public string DisplayName(Language language) => language == Language.Japanese ? "雪玉" : "Snowball";
        }
    }
}
