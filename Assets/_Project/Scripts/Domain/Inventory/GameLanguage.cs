using System;

namespace SnowballBattleRoyale.Domain
{
    public enum Language
    {
        Japanese,
        English,
    }

    /// <summary>
    /// Current display language. A deliberately small stand-in: Phase 10 moves text to Unity
    /// Localization (whose tables need an Addressables build step) and keeps L as the toggle.
    /// </summary>
    public static class GameLanguage
    {
        private static Language _current = Language.Japanese;

        public static event Action<Language> Changed;

        public static Language Current
        {
            get => _current;
            set
            {
                if (_current == value)
                {
                    return;
                }

                _current = value;
                Changed?.Invoke(value);
            }
        }

        public static void Toggle()
        {
            Current = Current == Language.Japanese ? Language.English : Language.Japanese;
        }
    }
}
