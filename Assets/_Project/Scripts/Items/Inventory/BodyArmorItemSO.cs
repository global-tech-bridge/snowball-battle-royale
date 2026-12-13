using SnowballBattleRoyale.Domain;
using UnityEngine;

namespace SnowballBattleRoyale.Items
{
    /// <summary>Halves incoming damage (DamageCalculator) and slows you by 15%.</summary>
    [CreateAssetMenu(fileName = "Item_BodyArmor", menuName = "Snowball/Items/Body Armor", order = 4)]
    public sealed class BodyArmorItemSO : WearableItemSO
    {
        [SerializeField, Min(0f)]
        private float _speedMultiplier = 0.85f;

        public override ItemKind Kind => ItemKind.BodyArmor;

        public override float SpeedMultiplier => _speedMultiplier;
    }
}
