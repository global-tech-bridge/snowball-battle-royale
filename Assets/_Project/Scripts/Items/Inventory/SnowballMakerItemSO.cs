using SnowballBattleRoyale.Domain;
using UnityEngine;

namespace SnowballBattleRoyale.Items
{
    /// <summary>Packs three times as many snowballs out of the same dug snow while equipped.</summary>
    [CreateAssetMenu(fileName = "Item_SnowballMaker", menuName = "Snowball/Items/Snowball Maker", order = 8)]
    public sealed class SnowballMakerItemSO : ItemSO
    {
        [SerializeField, Min(1f)]
        private float _collectMultiplier = 3f;

        public override ItemKind Kind => ItemKind.SnowballMaker;

        public override bool IsEquippable => true;

        public float CollectMultiplier => _collectMultiplier;
    }
}
