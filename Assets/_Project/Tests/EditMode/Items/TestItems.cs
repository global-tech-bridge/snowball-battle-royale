using SnowballBattleRoyale.Domain;

namespace SnowballBattleRoyale.Tests.EditMode.Items
{
    /// <summary>Plain item definitions for inventory tests, without ScriptableObjects.</summary>
    internal sealed class TestItem : IItemDefinition
    {
        public TestItem(ItemKind kind, int maxStack = 1, bool equippable = false)
        {
            Kind = kind;
            MaxStack = maxStack;
            IsEquippable = equippable;
        }

        public string Id => Kind.ToString();

        public ItemKind Kind { get; }

        public int MaxStack { get; }

        public bool IsEquippable { get; }

        public string DisplayName(Language language) => language == Language.Japanese ? $"JA:{Kind}" : $"EN:{Kind}";

        public static readonly TestItem Snowball = new TestItem(ItemKind.Snowball, maxStack: 10);
        public static readonly TestItem Boots = new TestItem(ItemKind.Boots, equippable: true);
        public static readonly TestItem BodyArmor = new TestItem(ItemKind.BodyArmor, equippable: true);
        public static readonly TestItem Flashlight = new TestItem(ItemKind.Flashlight, equippable: true);
        public static readonly TestItem Lighter = new TestItem(ItemKind.Lighter);
        public static readonly TestItem Wood = new TestItem(ItemKind.Wood);
    }
}
