using System.Collections.Generic;
using SnowballBattleRoyale.Domain;
using UnityEngine;

namespace SnowballBattleRoyale.Items
{
    /// <summary>Every item asset in the game, looked up by kind.</summary>
    [CreateAssetMenu(fileName = "ItemCatalogSO", menuName = "Snowball/Items/Item Catalog", order = 20)]
    public sealed class ItemCatalogSO : ScriptableObject
    {
        [SerializeField]
        private List<ItemSO> _items = new List<ItemSO>();

        public IReadOnlyList<ItemSO> Items => _items;

        public ItemSO Get(ItemKind kind)
        {
            foreach (ItemSO item in _items)
            {
                if (item != null && item.Kind == kind)
                {
                    return item;
                }
            }

            return null;
        }

        public T Get<T>() where T : ItemSO
        {
            foreach (ItemSO item in _items)
            {
                if (item is T typed)
                {
                    return typed;
                }
            }

            return null;
        }
    }
}
