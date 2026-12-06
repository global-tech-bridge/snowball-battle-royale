using System.Linq;
using SnowballBattleRoyale.AI;
using SnowballBattleRoyale.Items;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using static SnowballBattleRoyale.EditorTools.SetupUtility;

namespace SnowballBattleRoyale.EditorTools
{
    /// <summary>
    /// Builds the Phase 4 combat assets: snowball and impact-effect prefabs, the snow wall, the
    /// dummy bot, the combat ScriptableObjects, and the <c>Sandbox_Combat</c> scene. Idempotent.
    /// </summary>
    public static class CombatSetup
    {
        public const string SnowballSettingsPath = ConfigDir + "/SnowballSettingsSO.asset";
        public const string SnowWallSettingsPath = ConfigDir + "/SnowWallSettingsSO.asset";

        private const string ConfigDir = "Assets/_Project/Configs/Combat";
        private const string PrefabDir = "Assets/_Project/Prefabs/Combat";
        private const string MaterialDir = "Assets/_Project/Art/Materials/Combat";
        private const string SoftDotPath = "Assets/_Project/Art/Terrain/Textures/Particle_SoftDot.asset";
        private const string PlayerPrefabPath = "Assets/_Project/Prefabs/Player/Player.prefab";
        private const string DummyBotPath = PrefabDir + "/DummyBot.prefab";
        private const string ScenePath = "Assets/_Project/Scenes/Sandbox_Combat.unity";

        [MenuItem("Tools/Snowball/Build Combat Assets (Phase 4)")]
        public static void BuildCombatAssets()
        {
            EnsureFolder(ConfigDir);
            EnsureFolder(PrefabDir);
            EnsureFolder(MaterialDir);

            Material snow = Lit($"{MaterialDir}/Combat_Snow.mat", new Color(0.95f, 0.97f, 1f), 0.25f);
            Material parka = Lit($"{MaterialDir}/Combat_BotParka.mat", new Color(0.86f, 0.33f, 0.22f));
            Material face = Lit($"{MaterialDir}/Combat_BotFace.mat", new Color(0.93f, 0.80f, 0.68f));
            Material hat = Lit($"{MaterialDir}/Combat_BotHat.mat", new Color(0.18f, 0.30f, 0.55f));
            Material particles = ParticleMaterial($"{MaterialDir}/Combat_SnowParticles.mat");

            Snowball snowball = BuildSnowball(snow);
            PooledEffect impact = BuildBurst("SnowImpact", particles, count: 18, speed: (1.5f, 4f), size: (0.05f, 0.14f), life: (0.35f, 0.7f));
            PooledEffect defeat = BuildBurst("SnowDefeat", particles, count: 45, speed: (2.5f, 6f), size: (0.1f, 0.26f), life: (0.6f, 1.1f));
            SnowWall wall = BuildSnowWall(snow);
            BuildDummyBot(parka, face, hat);

            var snowballSettings = EnsureAsset<SnowballSettingsSO>(SnowballSettingsPath);
            SetReferences(snowballSettings, ("_snowballPrefab", snowball), ("_impactEffect", impact), ("_defeatEffect", defeat));

            var wallSettings = EnsureAsset<SnowWallSettingsSO>(SnowWallSettingsPath);
            SetReferences(wallSettings, ("_wallPrefab", wall));

            AssetDatabase.SaveAssets();
            Debug.Log("[CombatSetup] Combat assets are up to date.");
        }

        // ------------------------------------------------------------------ prefabs

        private static Snowball BuildSnowball(Material snow)
        {
            var root = new GameObject("Snowball");
            GameObject ball = Primitive(root.transform, PrimitiveType.Sphere, "Ball", Vector3.zero, Vector3.one * 0.24f, snow);
            ball.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
            root.AddComponent<Snowball>();
            return SavePrefab(root, $"{PrefabDir}/Snowball.prefab").GetComponent<Snowball>();
        }

        private static PooledEffect BuildBurst(
            string name,
            Material material,
            int count,
            (float Min, float Max) speed,
            (float Min, float Max) size,
            (float Min, float Max) life)
        {
            var root = new GameObject(name);
            var particles = root.AddComponent<ParticleSystem>();
            particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            ParticleSystem.MainModule main = particles.main;
            main.playOnAwake = false;
            main.loop = false;
            main.duration = life.Max;
            main.startLifetime = new ParticleSystem.MinMaxCurve(life.Min, life.Max);
            main.startSpeed = new ParticleSystem.MinMaxCurve(speed.Min, speed.Max);
            main.startSize = new ParticleSystem.MinMaxCurve(size.Min, size.Max);
            main.startColor = new ParticleSystem.MinMaxGradient(Color.white, new Color(0.85f, 0.9f, 1f));
            main.gravityModifier = 1.2f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = count;

            ParticleSystem.EmissionModule emission = particles.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });

            ParticleSystem.ShapeModule shape = particles.shape;
            shape.shapeType = ParticleSystemShapeType.Hemisphere;
            shape.radius = 0.1f;
            shape.rotation = new Vector3(-90f, 0f, 0f);

            ParticleSystem.SizeOverLifetimeModule sizeOverLife = particles.sizeOverLifetime;
            sizeOverLife.enabled = true;
            sizeOverLife.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));

            var renderer = root.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;

            root.AddComponent<PooledEffect>();
            return SavePrefab(root, $"{PrefabDir}/{name}.prefab").GetComponent<PooledEffect>();
        }

        private static SnowWall BuildSnowWall(Material snow)
        {
            var root = new GameObject("SnowWall");
            root.AddComponent<BoxCollider>();
            GameObject visual = Primitive(root.transform, PrimitiveType.Cube, "Visual", Vector3.zero, Vector3.one, snow);
            SnowWall wall = root.AddComponent<SnowWall>();
            SetReferences(wall, ("_visual", visual.transform));
            return SavePrefab(root, $"{PrefabDir}/SnowWall.prefab").GetComponent<SnowWall>();
        }

        /// <summary>A 1.8 m snow-suited figure with a beanie; topples from its feet when defeated.</summary>
        private static void BuildDummyBot(Material parka, Material face, Material hat)
        {
            var root = new GameObject("DummyBot");
            var collider = root.AddComponent<CapsuleCollider>();
            collider.radius = 0.35f;
            collider.height = 1.8f;
            collider.center = new Vector3(0f, 0.9f, 0f);

            var body = new GameObject("Body").transform;
            body.SetParent(root.transform, false);
            Primitive(body, PrimitiveType.Capsule, "Torso", new Vector3(0f, 0.72f, 0f), new Vector3(0.7f, 0.62f, 0.7f), parka);
            Primitive(body, PrimitiveType.Sphere, "Head", new Vector3(0f, 1.56f, 0f), Vector3.one * 0.38f, face);
            Primitive(body, PrimitiveType.Cylinder, "Beanie", new Vector3(0f, 1.74f, 0f), new Vector3(0.36f, 0.06f, 0.36f), hat);
            Primitive(body, PrimitiveType.Sphere, "Pompom", new Vector3(0f, 1.83f, 0f), Vector3.one * 0.1f, hat);

            DummyBot bot = root.AddComponent<DummyBot>();
            SetReferences(bot, ("_body", body));
            SavePrefab(root, DummyBotPath);
        }

        private static Material ParticleMaterial(string path)
        {
            var material = new Material(Shader.Find(ParticleShader));
            material.SetColor("_BaseColor", Color.white);
            var softDot = AssetDatabase.LoadAssetAtPath<Texture2D>(SoftDotPath);
            if (softDot != null)
            {
                material.SetTexture("_BaseMap", softDot);
            }

            material.SetFloat("_Surface", 1f);
            material.SetFloat("_Blend", 0f);
            material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            material.SetFloat("_ZWrite", 0f);
            material.SetOverrideTag("RenderType", "Transparent");
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.renderQueue = (int)RenderQueue.Transparent;
            return SaveAsset(material, path);
        }

        // ------------------------------------------------------------------ scene

        [MenuItem("Tools/Snowball/Build Combat Sandbox Scene (Phase 4)")]
        public static void BuildSandboxScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            // Load after NewScene: switching scenes unloads unused assets and stale references
            // would serialize as null.
            var player = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefabPath);
            var bot = AssetDatabase.LoadAssetAtPath<GameObject>(DummyBotPath);
            var snow = AssetDatabase.LoadAssetAtPath<Material>($"{MaterialDir}/Combat_Snow.mat");

            foreach (GameObject root in scene.GetRootGameObjects())
            {
                if (root.GetComponent<Camera>() != null)
                {
                    Object.DestroyImmediate(root);
                }
            }

            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "Ground";
            ground.transform.position = new Vector3(0f, -0.5f, 20f);
            ground.transform.localScale = new Vector3(80f, 1f, 100f);
            ground.GetComponent<MeshRenderer>().sharedMaterial = snow;

            var playerInstance = (GameObject)PrefabUtility.InstantiatePrefab(player, scene);
            playerInstance.transform.position = new Vector3(0f, 0.05f, 0f);

            // Targets at increasing range; the third wears body armour (takes half damage).
            var targets = new[]
            {
                (new Vector3(0f, 0f, 8f), false),
                (new Vector3(-4f, 0f, 15f), false),
                (new Vector3(5f, 0f, 22f), true),
                (new Vector3(0f, 0f, 35f), false),
            };

            for (int i = 0; i < targets.Length; i++)
            {
                var instance = (GameObject)PrefabUtility.InstantiatePrefab(bot, scene);
                instance.name = $"DummyBot_{i + 1}";
                instance.transform.SetPositionAndRotation(targets[i].Item1, Quaternion.Euler(0f, 180f, 0f));
                if (targets[i].Item2)
                {
                    var serialized = new SerializedObject(instance.GetComponent<DummyBot>());
                    serialized.FindProperty("_hasBodyArmor").boolValue = true;
                    serialized.ApplyModifiedPropertiesWithoutUndo();
                    instance.name += "_Armored";
                }
            }

            EditorSceneManager.SaveScene(scene, ScenePath);
            if (EditorBuildSettings.scenes.All(s => s.path != ScenePath))
            {
                EditorBuildSettings.scenes = EditorBuildSettings.scenes
                    .Append(new EditorBuildSettingsScene(ScenePath, true))
                    .ToArray();
            }

            Debug.Log($"[CombatSetup] Wrote {ScenePath}");
        }
    }
}
