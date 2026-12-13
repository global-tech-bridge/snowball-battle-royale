namespace SnowballBattleRoyale.Domain
{
    /// <summary>Every item in the game. Effects are tied to the kind.</summary>
    public enum ItemKind
    {
        Snowball,
        Flashlight,
        Lighter,
        Wood,
        BodyArmor,
        ColdArmor,
        Boots,
        Shovel,
        SnowballMaker,
    }

    /// <summary>
    /// What the inventory needs to know about an item. Implemented by <c>ItemSO</c> at runtime and by
    /// plain classes in tests.
    /// </summary>
    public interface IItemDefinition
    {
        string Id { get; }

        ItemKind Kind { get; }

        /// <summary>How many fit in one slot. Only snowballs stack (10).</summary>
        int MaxStack { get; }

        /// <summary>Gear that is switched on and off with F.</summary>
        bool IsEquippable { get; }

        string DisplayName(Language language);
    }
}
