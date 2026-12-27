using System;
using System.IO;
using SnowballBattleRoyale.Items;
using SnowballBattleRoyale.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SnowballBattleRoyale.EditorTools
{
    /// <summary>
    /// Renders reference shots of <c>Sandbox_Items</c>: the three cabins with their beacons, and the
    /// flashlight beam at dusk, so the item visuals can be reviewed without entering Play Mode.
    ///
    ///   Unity -batchmode -quit -projectPath . \
    ///         -executeMethod SnowballBattleRoyale.EditorTools.ItemsPreviewCapture.Capture [-previewOut path]
    ///
    /// Needs graphics (no -nographics). Output defaults to Logs/ItemsPreview. The scene is not saved.
    /// </summary>
    public static class ItemsPreviewCapture
    {
        private const string ScenePath = "Assets/_Project/Scenes/Sandbox_Items.unity";

        [MenuItem("Tools/Snowball/Capture Items Preview")]
        public static void Capture()
        {
            string output = GetArg("-previewOut") ?? "Logs/ItemsPreview";
            Directory.CreateDirectory(output);

            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            // Runtime-only setup the scene does on Awake: the snowfield and the beacons.
            Object.FindAnyObjectByType<FlatTerrainSandbox>().Build();
            foreach (LootContainer container in Object.FindObjectsByType<LootContainer>(FindObjectsSortMode.None))
            {
                container.GetComponentInChildren<CabinBeacon>(true).SetVisible(container.HasItems);
            }

            var cameraObject = new GameObject("PreviewCamera") { hideFlags = HideFlags.DontSave };
            try
            {
                Camera camera = cameraObject.AddComponent<Camera>();
                camera.fieldOfView = 60f;
                camera.Render();

                Shot(camera, Path.Combine(output, "01_cabins_from_start.png"), new Vector3(0f, 1.6f, -4f), new Vector3(0f, 2f, 12f));
                Shot(camera, Path.Combine(output, "02_cabins_overview.png"), new Vector3(0f, 16f, -14f), new Vector3(0f, 0f, 10f));

                // Dim the sun and light the player's flashlight beam.
                Light sun = Object.FindAnyObjectByType<Light>();
                foreach (Light light in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
                {
                    if (light.type == LightType.Directional)
                    {
                        sun = light;
                    }
                }

                float sunIntensity = sun.intensity;
                sun.intensity = 0.05f;
                Color ambient = RenderSettings.ambientLight;
                RenderSettings.ambientLight = new Color(0.05f, 0.06f, 0.09f);
                Flashlight flashlight = Object.FindAnyObjectByType<Flashlight>();
                Light beam = null;
                foreach (Light light in flashlight.GetComponentsInChildren<Light>(true))
                {
                    if (light.type == LightType.Spot)
                    {
                        beam = light;
                    }
                }

                beam.transform.parent.rotation = Quaternion.Euler(25f, 0f, 0f);
                beam.enabled = true;
                Shot(camera, Path.Combine(output, "03_flashlight_at_dusk.png"), beam.transform.position + new Vector3(0f, 0.1f, -0.4f), beam.transform.position + (Quaternion.Euler(20f, 0f, 0f) * Vector3.forward * 8f));
                beam.enabled = false;
                sun.intensity = sunIntensity;
                RenderSettings.ambientLight = ambient;

                Debug.Log($"[ItemsPreview] Wrote previews to {Path.GetFullPath(output)}");
            }
            finally
            {
                Object.DestroyImmediate(cameraObject);
            }
        }

        private static void Shot(Camera camera, string path, Vector3 eye, Vector3 target)
        {
            camera.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(target - eye));

            const int width = 1280;
            const int height = 720;
            var texture = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 };
            RenderTexture previous = RenderTexture.active;
            try
            {
                camera.targetTexture = texture;
                camera.Render();
                RenderTexture.active = texture;
                var image = new Texture2D(width, height, TextureFormat.RGB24, false);
                image.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                image.Apply();
                File.WriteAllBytes(path, image.EncodeToPNG());
                Object.DestroyImmediate(image);
            }
            finally
            {
                camera.targetTexture = null;
                RenderTexture.active = previous;
                texture.Release();
                Object.DestroyImmediate(texture);
            }
        }

        private static string GetArg(string name)
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
            {
                if (args[i] == name)
                {
                    return args[i + 1];
                }
            }

            return null;
        }
    }
}
