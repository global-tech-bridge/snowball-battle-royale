using SnowballBattleRoyale.Domain;
using UnityEngine;

namespace SnowballBattleRoyale.Items
{
    /// <summary>The snowballs a player or bot is carrying. Phase 6 folds this into the inventory.</summary>
    [DisallowMultipleComponent]
    public sealed class SnowballCarrier : MonoBehaviour
    {
        [SerializeField]
        private SnowballSettingsSO _settings;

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
            return _settings != null
                ? new SnowballPouch(_settings.Capacity, _settings.StartingSnowballs)
                : new SnowballPouch(10, 0);
        }
    }
}
