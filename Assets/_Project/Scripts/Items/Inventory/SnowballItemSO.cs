using SnowballBattleRoyale.Domain;
using UnityEngine;

namespace SnowballBattleRoyale.Items
{
    [CreateAssetMenu(fileName = "Item_Snowball", menuName = "Snowball/Items/Snowball", order = 0)]
    public sealed class SnowballItemSO : ItemSO
    {
        public override ItemKind Kind => ItemKind.Snowball;

        public override int MaxStack => 10;
    }
}
