using SnowballBattleRoyale.Domain;
using UnityEngine;

namespace SnowballBattleRoyale.Items
{
    /// <summary>Clothing switched on with F. Changes movement speed while worn.</summary>
    public abstract class WearableItemSO : ItemSO
    {
        public override bool IsEquippable => true;

        public abstract float SpeedMultiplier { get; }
    }
}
