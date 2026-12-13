using SnowballBattleRoyale.Domain;
using UnityEngine;

namespace SnowballBattleRoyale.Items
{
    /// <summary>Cuts chill by 20% (ColdSystemConfigSO) and speeds you up by 20%.</summary>
    [CreateAssetMenu(fileName = "Item_Boots", menuName = "Snowball/Items/Boots", order = 6)]
    public sealed class BootsItemSO : WearableItemSO
    {
        [SerializeField, Min(0f)]
        private float _speedMultiplier = 1.2f;

        public override ItemKind Kind => ItemKind.Boots;

        public override float SpeedMultiplier => _speedMultiplier;
    }
}
