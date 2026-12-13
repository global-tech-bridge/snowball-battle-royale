using SnowballBattleRoyale.Domain;
using UnityEngine;

namespace SnowballBattleRoyale.Items
{
    [CreateAssetMenu(fileName = "Item_Flashlight", menuName = "Snowball/Items/Flashlight", order = 1)]
    public sealed class FlashlightItemSO : ItemSO
    {
        [Tooltip("Battery drain while lit (% per second).")]
        [SerializeField, Min(0f)]
        private float _drainPerSecond = 4f;

        [Tooltip("Battery drain while melting snow (% per second).")]
        [SerializeField, Min(0f)]
        private float _meltDrainPerSecond = 6f;

        public override ItemKind Kind => ItemKind.Flashlight;

        public override bool IsEquippable => true;

        public float DrainPerSecond => _drainPerSecond;

        public float MeltDrainPerSecond => _meltDrainPerSecond;
    }
}
