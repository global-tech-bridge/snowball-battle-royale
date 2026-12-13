namespace SnowballBattleRoyale.Domain
{
    /// <summary>
    /// The combined effect of everything someone has switched on. Built up from equipped gear and
    /// handed to the systems that use it (movement, damage, cold, digging, snow collection).
    /// The same gear twice counts once.
    /// </summary>
    public readonly struct EquipmentEffects
    {
        public static readonly EquipmentEffects None = new EquipmentEffects(1f, 1f, 1f, false, false, false, 1f, 1f, 1f, false);

        private readonly float _bodyArmorSpeed;
        private readonly float _coldArmorSpeed;
        private readonly float _bootsSpeed;

        private EquipmentEffects(
            float bodyArmorSpeed,
            float coldArmorSpeed,
            float bootsSpeed,
            bool hasBodyArmor,
            bool hasColdArmor,
            bool hasBoots,
            float digRadiusScale,
            float digDepthScale,
            float snowCollectMultiplier,
            bool flashlightOn)
        {
            _bodyArmorSpeed = bodyArmorSpeed;
            _coldArmorSpeed = coldArmorSpeed;
            _bootsSpeed = bootsSpeed;
            HasBodyArmor = hasBodyArmor;
            HasColdArmor = hasColdArmor;
            HasBoots = hasBoots;
            DigRadiusScale = digRadiusScale;
            DigDepthScale = digDepthScale;
            SnowCollectMultiplier = snowCollectMultiplier;
            FlashlightOn = flashlightOn;
        }

        public float SpeedMultiplier => _bodyArmorSpeed * _coldArmorSpeed * _bootsSpeed;

        /// <summary>Halves incoming damage (see <see cref="DamageCalculator"/>).</summary>
        public bool HasBodyArmor { get; }

        /// <summary>Halves all chill (see <see cref="ColdSystem"/>).</summary>
        public bool HasColdArmor { get; }

        /// <summary>Cuts all chill by 20% (see <see cref="ColdSystem"/>).</summary>
        public bool HasBoots { get; }

        public float DigRadiusScale { get; }

        public float DigDepthScale { get; }

        public float SnowCollectMultiplier { get; }

        public bool FlashlightOn { get; }

        public EquipmentEffects WithBodyArmor(float speedMultiplier) =>
            new EquipmentEffects(speedMultiplier, _coldArmorSpeed, _bootsSpeed, true, HasColdArmor, HasBoots, DigRadiusScale, DigDepthScale, SnowCollectMultiplier, FlashlightOn);

        public EquipmentEffects WithColdArmor(float speedMultiplier) =>
            new EquipmentEffects(_bodyArmorSpeed, speedMultiplier, _bootsSpeed, HasBodyArmor, true, HasBoots, DigRadiusScale, DigDepthScale, SnowCollectMultiplier, FlashlightOn);

        public EquipmentEffects WithBoots(float speedMultiplier) =>
            new EquipmentEffects(_bodyArmorSpeed, _coldArmorSpeed, speedMultiplier, HasBodyArmor, HasColdArmor, true, DigRadiusScale, DigDepthScale, SnowCollectMultiplier, FlashlightOn);

        public EquipmentEffects WithShovel(float radiusScale, float depthScale) =>
            new EquipmentEffects(_bodyArmorSpeed, _coldArmorSpeed, _bootsSpeed, HasBodyArmor, HasColdArmor, HasBoots, radiusScale, depthScale, SnowCollectMultiplier, FlashlightOn);

        public EquipmentEffects WithSnowballMaker(float collectMultiplier) =>
            new EquipmentEffects(_bodyArmorSpeed, _coldArmorSpeed, _bootsSpeed, HasBodyArmor, HasColdArmor, HasBoots, DigRadiusScale, DigDepthScale, collectMultiplier, FlashlightOn);

        public EquipmentEffects WithFlashlight() =>
            new EquipmentEffects(_bodyArmorSpeed, _coldArmorSpeed, _bootsSpeed, HasBodyArmor, HasColdArmor, HasBoots, DigRadiusScale, DigDepthScale, SnowCollectMultiplier, true);
    }
}
