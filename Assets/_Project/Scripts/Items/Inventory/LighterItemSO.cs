using SnowballBattleRoyale.World;
using SnowballBattleRoyale.Domain;
using UnityEngine;

namespace SnowballBattleRoyale.Items
{
    [CreateAssetMenu(fileName = "Item_Lighter", menuName = "Snowball/Items/Lighter", order = 2)]
    public sealed class LighterItemSO : ItemSO
    {
        [SerializeField]
        private Campfire _campfirePrefab;

        [Tooltip("Seconds a campfire lit by a player burns.")]
        [SerializeField, Min(1f)]
        private float _burnSeconds = 90f;

        [Tooltip("How far in front of the player the fire is placed (m).")]
        [SerializeField, Min(0.5f)]
        private float _placeDistance = 1.5f;

        public override ItemKind Kind => ItemKind.Lighter;

        public Campfire CampfirePrefab => _campfirePrefab;

        public float BurnSeconds => _burnSeconds;

        public float PlaceDistance => _placeDistance;
    }
}
