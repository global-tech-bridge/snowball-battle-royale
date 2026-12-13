using SnowballBattleRoyale.World;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using static SnowballBattleRoyale.EditorTools.SetupUtility;

namespace SnowballBattleRoyale.EditorTools
{
    /// <summary>Builds the Phase 5 cold assets: the cold tuning asset and the melt zone prefab. Idempotent.</summary>
    public static class ColdSetup
    {
        public const string ColdConfigPath = ConfigDir + "/ColdSystemConfigSO.asset";
        public const string MeltZonePrefabPath = PrefabDir + "/MeltZone.prefab";

        private const string ConfigDir = "Assets/_Project/Configs/Cold";
        private const string PrefabDir = "Assets/_Project/Prefabs/Cold";
        private const string MaterialDir = "Assets/_Project/Art/Materials/Cold";

        [MenuItem("Tools/Snowball/Build Cold Assets (Phase 5)")]
        public static void BuildColdAssets()
        {
            EnsureFolder(ConfigDir);
            EnsureFolder(PrefabDir);
            EnsureFolder(MaterialDir);

            EnsureAsset<ColdSystemConfigSO>(ColdConfigPath);
            BuildMeltZone(WetSnowMaterial());

            AssetDatabase.SaveAssets();
            Debug.Log("[ColdSetup] Cold assets are up to date.");
        }

        /// <summary>Dark, glossy, semi-transparent: melted snow over frozen ground.</summary>
        private static Material WetSnowMaterial()
        {
            var material = new Material(Shader.Find(LitShader));
            material.SetColor("_BaseColor", new Color(0.32f, 0.38f, 0.46f, 0.75f));
            material.SetFloat("_Smoothness", 0.85f);
            material.SetFloat("_Surface", 1f);
            material.SetFloat("_Blend", 0f);
            material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            material.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
            material.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
            material.SetFloat("_ZWrite", 0f);
            material.SetOverrideTag("RenderType", "Transparent");
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.renderQueue = (int)RenderQueue.Transparent;
            return SaveAsset(material, $"{MaterialDir}/Cold_MeltedSnow.mat");
        }

        private static void BuildMeltZone(Material material)
        {
            var root = new GameObject("MeltZone");

            // A thin disc just above the ground; MeltZone scales it to its radius.
            GameObject disc = Primitive(root.transform, PrimitiveType.Cylinder, "Visual", new Vector3(0f, 0.03f, 0f), new Vector3(1f, 0.01f, 1f), material);
            disc.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;

            MeltZone zone = root.AddComponent<MeltZone>();
            SetReferences(zone, ("_visual", disc.GetComponent<MeshRenderer>()));
            SavePrefab(root, MeltZonePrefabPath);
        }
    }
}
