using SnowballBattleRoyale.Domain;
using UnityEngine;

namespace SnowballBattleRoyale.Items
{
    [CreateAssetMenu(fileName = "Item_Wood", menuName = "Snowball/Items/Wood", order = 3)]
    public sealed class WoodItemSO : ItemSO
    {
        public override ItemKind Kind => ItemKind.Wood;
    }
}
