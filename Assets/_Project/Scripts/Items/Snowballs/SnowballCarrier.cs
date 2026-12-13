using SnowballBattleRoyale.Domain;
using UnityEngine;

namespace SnowballBattleRoyale.Items
{
    /// <summary>
    /// The snowballs a player or bot is carrying. With an <see cref="InventoryHolder"/> they live in the
    /// inventory's snowball slot; without one (bots) the pouch keeps its own count.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SnowballCarrier : MonoBehaviour
    {
        [SerializeField]
        private SnowballSettingsSO _settings;

        [Tooltip("Optional: store snowballs in this inventory's snowball slot.")]
        [SerializeField]
        private InventoryHolder _inventory;

        [SerializeField]
        private SnowballItemSO _snowballItem;

        private SnowballPouch _pouch;

        public SnowballPouch Pouch => _pouch ??= CreatePouch();

        public int Count => Pouch.Count;

        /// <summary>Packs dug snow into snowballs; returns how many were added.</summary>
        public int AddSnow(float cubicMetres)
        {
            return _settings == null ? 0 : Pouch.AddSnow(cubicMetres, _settings.SnowballsPerCubicMetre);
        }

        private SnowballPouch CreatePouch()
        {
            int starting = _settings != null ? _settings.StartingSnowballs : 0;
            if (_inventory != null && _snowballItem != null)
            {
                return new SnowballPouch(_inventory.Inventory, _snowballItem, starting);
            }

            return new SnowballPouch(_settings != null ? _settings.Capacity : 10, starting);
        }
    }
}
