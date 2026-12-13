namespace SnowballBattleRoyale.World
{
    /// <summary>
    /// The current air temperature. Phase 8's weather system will drive it through the match
    /// (-2 -> -7 -> -17 -> -31 C); until then it holds the mid-match value.
    /// </summary>
    public static class Climate
    {
        /// <summary>Mid-match temperature from the Phase 8 progression.</summary>
        public const float DefaultTemperature = -7f;

        public static float TemperatureCelsius { get; set; } = DefaultTemperature;

        public static void Reset() => TemperatureCelsius = DefaultTemperature;
    }
}
