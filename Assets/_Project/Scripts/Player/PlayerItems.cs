using SnowballBattleRoyale.Domain;
using SnowballBattleRoyale.Items;
using UnityEngine;

namespace SnowballBattleRoyale.Player
{
    public enum ItemUseResult
    {
        None,
        Equipped,
        Unequipped,
        CampfireLit,
        NeedLighterAndWood,
        NoRoomForFire,
        BatteryEmpty,
    }

    /// <summary>
    /// Player side of items: 1-8 select a slot, F uses it (switches gear on and off, or lights a fire
    /// from a lighter and wood), L switches the item-name language. Whenever the inventory changes,
    /// the equipped gear's effects are pushed into movement, damage, cold, digging, snow collection
    /// and the flashlight, so switching gear takes effect immediately.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PlayerItems : MonoBehaviour
    {
        private const string SpeedModifierKey = "gear";

        [SerializeField]
        private InventoryHolder _holder;

        [SerializeField]
        private PlayerInputReader _input;

        [SerializeField]
        private PlayerMovement _movement;

        [SerializeField]
        private PlayerLook _look;

        [SerializeField]
        private PlayerDamageReceiver _damageReceiver;

        [SerializeField]
        private PlayerCold _cold;

        [SerializeField]
        private PlayerDigger _digger;

        [SerializeField]
        private SnowballCarrier _carrier;

        [SerializeField]
        private Flashlight _flashlight;

        [SerializeField]
        private CampfirePlacer _campfirePlacer;

        public EquipmentEffects Effects { get; private set; } = EquipmentEffects.None;

        public ItemUseResult LastUse { get; private set; }

        public float LastUseTime { get; private set; } = float.NegativeInfinity;

        private InventorySystem Inventory => _holder != null ? _holder.Inventory : null;

        private void Awake()
        {
            if (_holder == null)
            {
                _holder = GetComponent<InventoryHolder>();
            }

            if (_input == null)
            {
                _input = GetComponent<PlayerInputReader>();
            }
        }

        private void OnEnable()
        {
            if (Inventory != null)
            {
                Inventory.Changed += ApplyEquipment;
            }

            ApplyEquipment();
        }

        private void OnDisable()
        {
            if (Inventory != null)
            {
                Inventory.Changed -= ApplyEquipment;
            }
        }

        private void Update()
        {
            if (_input == null || Inventory == null)
            {
                return;
            }

            if (_input.SelectedSlotThisFrame >= 0)
            {
                Inventory.Select(_input.SelectedSlotThisFrame);
            }

            if (_input.LanguageTogglePressedThisFrame)
            {
                GameLanguage.Toggle();
            }

            if (_input.UseItemPressedThisFrame && (_movement == null || _movement.Stats == null || !_movement.Stats.IsDead))
            {
                Report(UseSelected());
            }
        }

        /// <summary>Uses whatever is in the selected slot.</summary>
        public ItemUseResult UseSelected()
        {
            InventorySlot slot = Inventory.Selected;
            if (slot.IsEmpty)
            {
                return ItemUseResult.None;
            }

            ItemKind kind = slot.Item.Kind;
            if (kind == ItemKind.Lighter || kind == ItemKind.Wood)
            {
                return LightFire();
            }

            if (!slot.Item.IsEquippable)
            {
                return ItemUseResult.None;
            }

            int index = Inventory.SelectedIndex;
            Inventory.ToggleEquip(index);

            // A flashlight with a dead battery refuses to stay on.
            if (kind == ItemKind.Flashlight && !Inventory.Slots[index].IsEquipped && slot.Charge <= 0f)
            {
                return ItemUseResult.BatteryEmpty;
            }

            return Inventory.Slots[index].IsEquipped ? ItemUseResult.Equipped : ItemUseResult.Unequipped;
        }

        private ItemUseResult LightFire()
        {
            int lighterSlot = Inventory.FindKind(ItemKind.Lighter);
            int woodSlot = Inventory.FindKind(ItemKind.Wood);
            if (lighterSlot < 0 || woodSlot < 0)
            {
                return ItemUseResult.NeedLighterAndWood;
            }

            var lighter = _holder.ItemAt(lighterSlot) as LighterItemSO;
            ItemSO wood = _holder.ItemAt(woodSlot);
            float yaw = _look != null ? _look.Yaw : transform.eulerAngles.y;

            if (_campfirePlacer == null || _campfirePlacer.TryPlace(lighter, transform.position, yaw) == null)
            {
                return ItemUseResult.NoRoomForFire;
            }

            // Both are used up.
            Inventory.TryRemove(lighter, 1);
            Inventory.TryRemove(wood, 1);
            return ItemUseResult.CampfireLit;
        }

        private void Report(ItemUseResult result)
        {
            if (result == ItemUseResult.None)
            {
                return;
            }

            LastUse = result;
            LastUseTime = Time.time;
        }

        private void ApplyEquipment()
        {
            InventorySystem inventory = Inventory;
            if (inventory == null)
            {
                return;
            }

            EquipmentEffects effects = EquipmentEffects.None;

            if (Equipped(ItemKind.BodyArmor) is BodyArmorItemSO armor)
            {
                effects = effects.WithBodyArmor(armor.SpeedMultiplier);
            }

            if (Equipped(ItemKind.ColdArmor) is ColdArmorItemSO coat)
            {
                effects = effects.WithColdArmor(coat.SpeedMultiplier);
            }

            if (Equipped(ItemKind.Boots) is BootsItemSO boots)
            {
                effects = effects.WithBoots(boots.SpeedMultiplier);
            }

            if (Equipped(ItemKind.Shovel) is ShovelItemSO shovel)
            {
                effects = effects.WithShovel(shovel.DigRadiusScale, shovel.DigDepthScale);
            }

            if (Equipped(ItemKind.SnowballMaker) is SnowballMakerItemSO maker)
            {
                effects = effects.WithSnowballMaker(maker.CollectMultiplier);
            }

            int flashlightSlot = inventory.FindEquipped(ItemKind.Flashlight);
            if (flashlightSlot >= 0)
            {
                effects = effects.WithFlashlight();
            }

            Effects = effects;

            if (_movement != null)
            {
                _movement.SetSpeedModifier(SpeedModifierKey, effects.SpeedMultiplier);
            }

            if (_damageReceiver != null)
            {
                _damageReceiver.HasBodyArmor = effects.HasBodyArmor;
            }

            if (_cold != null)
            {
                _cold.HasColdArmor = effects.HasColdArmor;
                _cold.HasBoots = effects.HasBoots;
            }

            if (_digger != null)
            {
                _digger.SetToolScales(effects.DigRadiusScale, effects.DigDepthScale);
            }

            if (_carrier != null)
            {
                _carrier.Pouch.CollectMultiplier = effects.SnowCollectMultiplier;
            }

            if (_flashlight != null)
            {
                _flashlight.SetActiveSlot(flashlightSlot);
            }
        }

        private ItemSO Equipped(ItemKind kind)
        {
            int slot = Inventory.FindEquipped(kind);
            return slot >= 0 ? _holder.ItemAt(slot) : null;
        }
    }
}
