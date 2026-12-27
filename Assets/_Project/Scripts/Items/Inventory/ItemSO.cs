using SnowballBattleRoyale.Domain;
using UnityEngine;

namespace SnowballBattleRoyale.Items
{
    /// <summary>
    /// Base for every item asset. Subclasses fix the <see cref="Kind"/> and carry the numbers their
    /// effect needs; the inventory only sees <see cref="IItemDefinition"/>.
    /// </summary>
    public abstract class ItemSO : ScriptableObject, IItemDefinition
    {
        [SerializeField]
        private string _nameJapanese;

        [SerializeField]
        private string _nameEnglish;

        [Tooltip("Placeholder icon colour until Phase 10 brings item art.")]
        [SerializeField]
        private Color _iconColor = Color.white;

        public string Id => name;

        public abstract ItemKind Kind { get; }

        public virtual int MaxStack => 1;

        public virtual bool IsEquippable => false;

        public Color IconColor => _iconColor;

        public string DisplayName(Language language)
        {
            string localized = language == Language.Japanese ? _nameJapanese : _nameEnglish;
            return string.IsNullOrEmpty(localized) ? Kind.ToString() : localized;
        }

        /// <summary>Editor setup only: fills in the names and icon colour.</summary>
        public void SetPresentation(string japanese, string english, Color iconColor)
        {
            _nameJapanese = japanese;
            _nameEnglish = english;
            _iconColor = iconColor;
        }
    }
}
