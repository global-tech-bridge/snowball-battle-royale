using SnowballBattleRoyale.Domain;
using UnityEngine;

namespace SnowballBattleRoyale.Items
{
    /// <summary>Digs twice as wide and twice as deep while equipped.</summary>
    [CreateAssetMenu(fileName = "Item_Shovel", menuName = "Snowball/Items/Shovel", order = 7)]
    public sealed class ShovelItemSO : ItemSO
    {
        [SerializeField, Min(1f)]
        private float _digRadiusScale = 2f;

        [SerializeField, Min(1f)]
        private float _digDepthScale = 2f;

        public override ItemKind Kind => ItemKind.Shovel;

        public override bool IsEquippable => true;

        public float DigRadiusScale => _digRadiusScale;

        public float DigDepthScale => _digDepthScale;
    }
}
