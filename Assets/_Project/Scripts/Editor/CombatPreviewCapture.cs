using System;
using System.IO;
using SnowballBattleRoyale.Domain;
using SnowballBattleRoyale.Items;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SnowballBattleRoyale.EditorTools
{
    /// <summary>
    /// Renders reference shots of <c>Sandbox_Combat</c> with a snow wall, a snowball in flight and an
    /// impact burst, so the combat visuals can be reviewed without entering Play Mode.
    ///
    ///   Unity -batchmode -quit -projectPath . \
    ///         -executeMethod SnowballBattleRoyale.EditorTools.CombatPreviewCapture.Capture [-previewOut path]
    ///
    /// Needs graphics (no -nographics). Output defaults to Logs/CombatPreview.
    /// </summary>
    public static class CombatPreviewCapture
    {
        private const string ScenePath = "Assets/_Project/Scenes/Sandbox_Combat.unity";

        [MenuItem("Tools/Snowball/Capture Combat Preview")]
        public static void Capture()
        {
            string output = GetArg("-previewOut") ?? "Logs/CombatPreview";
            Directory.CreateDirectory(output);

            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            var snowballSettings = AssetDatabase.LoadAssetAtPath<SnowballSettingsSO>(CombatSetup.SnowballSettingsPath);
            var wallSettings = AssetDatabase.LoadAssetAtPath<SnowWallSettingsSO>(CombatSetup.SnowWallSettingsPath);

            var temporary = new GameObject("PreviewObjects") { hideFlags = HideFlags.DontSave };
            try
            {
                // A wall 2.2 m ahead of the player, fully risen.
                SnowWall wall = Object.Instantiate(wallSettings.WallPrefab, temporary.transform);
                var placement = new SnowWallPlacement(wallSettings.Size, wallSettings.Distance);
                wall.Initialize(placement.BoxFor(Vector3.zero, 0f, 0f), wallSettings.SinkDepth, 0f, null);

                // A snowball in flight and a burst where one just hit the wall.
                Object.Instantiate(snowballSettings.SnowballPrefab, new Vector3(0.6f, 1.75f, 4f), Quaternion.identity, temporary.transform);
                PooledEffect burst = Object.Instantiate(snowballSettings.ImpactEffect, new Vector3(-0.6f, 1.0f, 1.8f), Quaternion.LookRotation(Vector3.back), temporary.transform);
                burst.GetComponent<ParticleSystem>().Simulate(0.12f, true, true);

                var cameraObject = new GameObject("PreviewCamera");
                cameraObject.transform.SetParent(temporary.transform);
                Camera camera = cameraObject.AddComponent<Camera>();
                camera.fieldOfView = 60f;

                // The first edit-mode render comes out unlit (lighting is not set up yet); discard it.
                camera.Render();

                Shot(camera, Path.Combine(output, "01_over_the_shoulder.png"), new Vector3(1.2f, 2.2f, -3f), new Vector3(0f, 1f, 8f));
                Shot(camera, Path.Combine(output, "02_wall_and_targets.png"), new Vector3(7f, 3f, -1f), new Vector3(-1f, 0.8f, 9f));
                Shot(camera, Path.Combine(output, "03_target_closeup.png"), new Vector3(1.5f, 1.6f, 5f), new Vector3(0f, 1.1f, 8f));

                Debug.Log($"[CombatPreview] Wrote previews to {Path.GetFullPath(output)}");
            }
            finally
            {
                Object.DestroyImmediate(temporary);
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
