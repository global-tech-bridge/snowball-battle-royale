using System.Collections.Generic;
using System.Linq;
using SnowballBattleRoyale.AI;
using SnowballBattleRoyale.Domain;
using SnowballBattleRoyale.Items;
using SnowballBattleRoyale.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using static SnowballBattleRoyale.EditorTools.SetupUtility;

namespace SnowballBattleRoyale.EditorTools
{
    /// <summary>
    /// Builds the Phase 6 item assets (one asset per item, the catalog, the cabin loot table), wires
    /// them into world prefabs, and builds the <c>Sandbox_Items</c> scene. Idempotent; tuning assets
    /// are only created when missing.
    /// </summary>
    public static class ItemSetup
    {
        public const string CatalogPath = ConfigDir + "/ItemCatalogSO.asset";
        public const string LootTablePath = ConfigDir + "/LootTableSO.asset";

        private const string ConfigDir = "Assets/_Project/Configs/Items";
        private const string CabinPrefabPath = "Assets/_Project/Prefabs/World/Cabin.prefab";
        private const string CampfirePrefabPath = "Assets/_Project/Prefabs/World/Campfire.prefab";
        private const string PlayerPrefabPath = "Assets/_Project/Prefabs/Player/Player.prefab";
        private const string DummyBotPath = "Assets/_Project/Prefabs/Combat/DummyBot.prefab";
        private const string WorldPrefabsPath = "Assets/_Project/Configs/World/WorldPrefabsSO.asset";
        private const string ScenePath = "Assets/_Project/Scenes/Sandbox_Items.unity";

        [MenuItem("Tools/Snowball/Build Item Assets (Phase 6)")]
        public static void BuildItemAssets()
        {
            EnsureFolder(ConfigDir);

            var items = new List<ItemSO>
            {
                Item<SnowballItemSO>("Snowball", "雪玉", "Snowball", new Color(0.95f, 0.97f, 1f)),
                Item<FlashlightItemSO>("Flashlight", "懐中電灯", "Flashlight", new Color(1f, 0.9f, 0.35f)),
                Item<LighterItemSO>("Lighter", "ライター", "Lighter", new Color(1f, 0.55f, 0.2f)),
                Item<WoodItemSO>("Wood", "木材", "Wood", new Color(0.55f, 0.36f, 0.2f)),
                Item<BodyArmorItemSO>("BodyArmor", "ボディアーマー", "Body Armor", new Color(0.55f, 0.58f, 0.62f)),
                Item<ColdArmorItemSO>("ColdArmor", "防寒着", "Cold Armor", new Color(0.35f, 0.55f, 0.95f)),
                Item<BootsItemSO>("Boots", "長靴", "Boots", new Color(0.25f, 0.5f, 0.3f)),
                Item<ShovelItemSO>("Shovel", "スコップ", "Shovel", new Color(0.75f, 0.77f, 0.8f)),
                Item<SnowballMakerItemSO>("SnowballMaker", "スノーボールメーカー", "Snowball Maker", new Color(0.6f, 0.85f, 1f)),
            };

            var catalog = EnsureAsset<ItemCatalogSO>(CatalogPath);
            var serialized = new SerializedObject(catalog);
            SerializedProperty list = serialized.FindProperty("_items");
            list.arraySize = items.Count;
            for (int i = 0; i < items.Count; i++)
            {
                list.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(catalog);

            var loot = AssetDatabase.LoadAssetAtPath<LootTableSO>(LootTablePath);
            if (loot == null)
            {
                loot = EnsureAsset<LootTableSO>(LootTablePath);

                // Snowballs come from digging, not cabins.
                loot.SetEntries(new (ItemSO, float)[]
                {
                    (items[1], 1f), (items[2], 1f), (items[3], 1.2f), (items[4], 0.8f),
                    (items[5], 1f), (items[6], 1f), (items[7], 0.8f), (items[8], 0.6f),
                });
                EditorUtility.SetDirty(loot);
            }

            AssetDatabase.SaveAssets();
            Debug.Log("[ItemSetup] Item assets are up to date.");
        }

        /// <summary>
        /// After the world prefabs exist: lighters light the world's campfire, and every cabin
        /// carries a loot container rolled from the loot table.
        /// </summary>
        [MenuItem("Tools/Snowball/Wire Items Into World (Phase 6)")]
        public static void WireWorldReferences()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<ItemCatalogSO>(CatalogPath);
            var loot = AssetDatabase.LoadAssetAtPath<LootTableSO>(LootTablePath);
            var campfire = AssetDatabase.LoadAssetAtPath<Campfire>(CampfirePrefabPath);

            SetReferences(catalog.Get<LighterItemSO>(), ("_campfirePrefab", campfire));

            GameObject cabin = PrefabUtility.LoadPrefabContents(CabinPrefabPath);
            try
            {
                LootContainer container = cabin.GetComponent<LootContainer>();
                if (container == null)
                {
                    container = cabin.AddComponent<LootContainer>();
                }

                SetReferences(container, ("_table", loot));
                PrefabUtility.SaveAsPrefabAsset(cabin, CabinPrefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(cabin);
            }

            AssetDatabase.SaveAssets();
            Debug.Log("[ItemSetup] Cabins carry loot; lighters light campfires.");
        }

        [MenuItem("Tools/Snowball/Build Items Sandbox Scene (Phase 6)")]
        public static void BuildSandboxScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            // Load after NewScene: switching scenes unloads unused assets.
            var catalog = AssetDatabase.LoadAssetAtPath<ItemCatalogSO>(CatalogPath);
            var worldPrefabs = AssetDatabase.LoadAssetAtPath<WorldPrefabsSO>(WorldPrefabsPath);
            var player = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefabPath);
            var cabin = AssetDatabase.LoadAssetAtPath<GameObject>(CabinPrefabPath);
            var bot = AssetDatabase.LoadAssetAtPath<GameObject>(DummyBotPath);
            var snowballSettings = AssetDatabase.LoadAssetAtPath<SnowballSettingsSO>(CombatSetup.SnowballSettingsPath);

            foreach (GameObject root in scene.GetRootGameObjects())
            {
                if (root.GetComponent<Camera>() != null)
                {
                    Object.DestroyImmediate(root);
                }
            }

            // A flat snowfield you can dig into (shovel, snowball maker) and melt (flashlight).
            var field = new GameObject("Snowfield");
            FlatTerrainSandbox sandbox = field.AddComponent<FlatTerrainSandbox>();
            SetReferences(sandbox, ("_prefabs", worldPrefabs));

            var playerInstance = (GameObject)PrefabUtility.InstantiatePrefab(player, scene);
            playerInstance.transform.position = new Vector3(0f, 0.05f, 0f);

            // Three cabins whose doors face the start, with every item between them.
            PlaceCabin(scene, cabin, "Cabin_Clothing", new Vector3(-9f, 0f, 9f), 135f,
                catalog.Get(ItemKind.Boots), catalog.Get(ItemKind.BodyArmor), catalog.Get(ItemKind.ColdArmor));
            PlaceCabin(scene, cabin, "Cabin_Tools", new Vector3(9f, 0f, 9f), 225f,
                catalog.Get(ItemKind.Flashlight), catalog.Get(ItemKind.Shovel), catalog.Get(ItemKind.SnowballMaker));
            PlaceCabin(scene, cabin, "Cabin_Fire", new Vector3(0f, 0f, 16f), 180f,
                catalog.Get(ItemKind.Lighter), catalog.Get(ItemKind.Wood));

            // Throws at the player every few seconds, so body armour can be felt.
            var trainer = (GameObject)PrefabUtility.InstantiatePrefab(bot, scene);
            trainer.name = "TrainingThrower";
            trainer.transform.SetPositionAndRotation(new Vector3(14f, 0f, -8f), Quaternion.Euler(0f, -60f, 0f));
            SnowballCarrier carrier = trainer.AddComponent<SnowballCarrier>();
            SnowballThrower thrower = trainer.AddComponent<SnowballThrower>();
            trainer.AddComponent<TrainingThrower>();
            SetReferences(carrier, ("_settings", snowballSettings));
            SetReferences(thrower, ("_settings", snowballSettings), ("_carrier", carrier), ("_owner", trainer.transform));

            EditorSceneManager.SaveScene(scene, ScenePath);
            if (EditorBuildSettings.scenes.All(s => s.path != ScenePath))
            {
                EditorBuildSettings.scenes = EditorBuildSettings.scenes
                    .Append(new EditorBuildSettingsScene(ScenePath, true))
                    .ToArray();
            }

            Debug.Log($"[ItemSetup] Wrote {ScenePath}");
        }

        private static void PlaceCabin(Scene scene, GameObject prefab, string name, Vector3 position, float yaw, params ItemSO[] contents)
        {
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
            instance.name = name;
            instance.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f));

            var serialized = new SerializedObject(instance.GetComponent<LootContainer>());
            serialized.FindProperty("_rollOnAwake").boolValue = false;
            SerializedProperty list = serialized.FindProperty("_contents");
            list.arraySize = contents.Length;
            for (int i = 0; i < contents.Length; i++)
            {
                list.GetArrayElementAtIndex(i).objectReferenceValue = contents[i];
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static T Item<T>(string id, string japanese, string english, Color color) where T : ItemSO
        {
            T item = EnsureAsset<T>($"{ConfigDir}/Item_{id}.asset");
            if (string.IsNullOrEmpty(item.DisplayName(Language.Japanese)) || item.DisplayName(Language.Japanese) == item.Kind.ToString())
            {
                item.SetPresentation(japanese, english, color);
                EditorUtility.SetDirty(item);
            }

            return item;
        }
    }
}
