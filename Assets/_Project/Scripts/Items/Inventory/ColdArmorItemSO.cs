using SnowballBattleRoyale.Domain;
using UnityEngine;

namespace SnowballBattleRoyale.Items
{
    /// <summary>Halves chill (ColdSystemConfigSO) and slows you by 10%.</summary>
    [CreateAssetMenu(fileName = "Item_ColdArmor", menuName = "Snowball/Items/Cold Armor", order = 5)]
    public sealed class ColdArmorItemSO : WearableItemSO
    {
        [SerializeField, Min(0f)]
        private float _speedMultiplier = 0.9f;

        public override ItemKind Kind => ItemKind.ColdArmor;

        public override float SpeedMultiplier => _speedMultiplier;
    }
}
