using SnowballBattleRoyale.Domain;
using SnowballBattleRoyale.World;
using UnityEngine;

namespace SnowballBattleRoyale.Items
{
    /// <summary>
    /// The flashlight a character carries. While its inventory slot is equipped the light is on, the
    /// <see cref="MeltZoneEmitter"/> melts the snow it points at, and the battery drains (faster while
    /// melting). The charge is stored in the slot, so dropping and re-equipping keeps it.
    /// When the battery dies the slot is switched off.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class Flashlight : MonoBehaviour
    {
        [SerializeField]
        private InventoryHolder _holder;

        [SerializeField]
        private Light _light;

        [SerializeField]
        private MeltZoneEmitter _emitter;

        private FlashlightBattery _battery;
        private int _slot = -1;

        public bool IsOn => _battery != null && _battery.IsOn;

        public float BatteryPercent => _battery?.Percent ?? 0f;

        private void Awake()
        {
            if (_holder == null)
            {
                _holder = GetComponent<InventoryHolder>();
            }

            if (_emitter == null)
            {
                _emitter = GetComponent<MeltZoneEmitter>();
            }

            SetVisible(false);
        }

        /// <summary>Lights the flashlight in <paramref name="slot"/>; -1 switches it off.</summary>
        public void SetActiveSlot(int slot)
        {
            if (slot == _slot && (slot < 0 || IsOn))
            {
                return;
            }

            _slot = slot;
            if (slot < 0 || _holder == null || !(_holder.ItemAt(slot) is FlashlightItemSO item))
            {
                _battery = null;
                _slot = -1;
                SetVisible(false);
                return;
            }

            _battery = new FlashlightBattery(item.DrainPerSecond, item.MeltDrainPerSecond)
            {
                Percent = _holder.Inventory.Slots[slot].Charge * FlashlightBattery.Full,
            };

            if (!_battery.TurnOn())
            {
                // Dead battery: the light will not come on.
                int dead = slot;
                _battery = null;
                _slot = -1;
                SetVisible(false);
                _holder.Inventory.SetEquipped(dead, false);
                return;
            }

            SetVisible(true);
        }

        private void Update()
        {
            if (!IsOn)
            {
                return;
            }

            bool melting = _emitter != null && _emitter.IsMelting;
            _battery.Tick(Time.deltaTime, melting);
            int slot = _slot;
            float charge = _battery.Percent / FlashlightBattery.Full;

            // Switch off before saving the charge: saving raises Changed, which re-applies equipment.
            bool depleted = !_battery.IsOn;
            if (depleted)
            {
                _battery = null;
                _slot = -1;
                SetVisible(false);
            }

            _holder.Inventory.SetCharge(slot, charge);
            if (depleted)
            {
                _holder.Inventory.SetEquipped(slot, false);
            }
        }

        private void SetVisible(bool on)
        {
            if (_light != null)
            {
                _light.enabled = on;
            }

            if (_emitter != null)
            {
                _emitter.IsEmitting = on;
            }
        }
    }
}
