using SnowballBattleRoyale.Domain;
using UnityEngine;

namespace SnowballBattleRoyale.Items
{
    /// <summary>Gives a character an 8-slot <see cref="InventorySystem"/>.</summary>
    [DisallowMultipleComponent]
    public sealed class InventoryHolder : MonoBehaviour
    {
        [SerializeField]
        private ItemCatalogSO _catalog;

        private InventorySystem _inventory;

        public InventorySystem Inventory => _inventory ??= new InventorySystem();

        public ItemCatalogSO Catalog => _catalog;

        /// <summary>The item asset in slot <paramref name="index"/>, or null.</summary>
        public ItemSO ItemAt(int index)
        {
            InventorySlot slot = Inventory.Slots[index];
            return slot.IsEmpty ? null : slot.Item as ItemSO;
        }
    }
}
