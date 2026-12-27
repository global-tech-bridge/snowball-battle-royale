using System;

namespace SnowballBattleRoyale.Domain
{
    /// <summary>
    /// A flashlight's battery: 100% when found, -4%/s while lit, -6%/s while melting snow. When it
    /// runs dry the light goes out and cannot be switched back on.
    /// </summary>
    public sealed class FlashlightBattery
    {
        public const float Full = 100f;

        private readonly float _drainPerSecond;
        private readonly float _meltDrainPerSecond;
        private float _percent = Full;

        public FlashlightBattery(float drainPerSecond, float meltDrainPerSecond)
        {
            _drainPerSecond = drainPerSecond;
            _meltDrainPerSecond = meltDrainPerSecond;
        }

        /// <summary>Raised once when the battery runs out while lit.</summary>
        public event Action Depleted;

        public float Percent
        {
            get => _percent;
            set => _percent = Math.Clamp(value, 0f, Full);
        }

        public bool IsOn { get; private set; }

        public bool IsEmpty => _percent <= 0f;

        public bool TurnOn()
        {
            IsOn = !IsEmpty;
            return IsOn;
        }

        public void TurnOff() => IsOn = false;

        public void Tick(float deltaTime, bool melting)
        {
            if (!IsOn || deltaTime <= 0f)
            {
                return;
            }

            Percent = _percent - ((melting ? _meltDrainPerSecond : _drainPerSecond) * deltaTime);
            if (IsEmpty)
            {
                IsOn = false;
                Depleted?.Invoke();
            }
        }

        public float SecondsLeft(bool melting)
        {
            float drain = melting ? _meltDrainPerSecond : _drainPerSecond;
            return drain <= 0f ? float.PositiveInfinity : _percent / drain;
        }
    }
}
