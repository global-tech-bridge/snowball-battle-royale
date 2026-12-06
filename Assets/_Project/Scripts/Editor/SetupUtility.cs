using System.IO;
using UnityEditor;
using UnityEngine;

namespace SnowballBattleRoyale.EditorTools
{
    /// <summary>Shared helpers for the asset-building setup scripts.</summary>
    internal static class SetupUtility
    {
        public const string LitShader = "Universal Render Pipeline/Lit";
        public const string ParticleShader = "Universal Render Pipeline/Particles/Unlit";

        public static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
            {
                return;
            }

            string parent = Path.GetDirectoryName(path)!.Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }

        /// <summary>Creates the asset, or overwrites an existing one in place so its GUID survives.</summary>
        public static T SaveAsset<T>(T asset, string path) where T : Object
        {
            var existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing == null)
            {
                AssetDatabase.CreateAsset(asset, path);
                return asset;
            }

            EditorUtility.CopySerialized(asset, existing);
            existing.name = Path.GetFileNameWithoutExtension(path);
            EditorUtility.SetDirty(existing);
            Object.DestroyImmediate(asset);
            return existing;
        }

        /// <summary>Loads a tuning asset, creating it with defaults only if it does not exist.</summary>
        public static T EnsureAsset<T>(string path) where T : ScriptableObject
        {
            var existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing != null)
            {
                return existing;
            }

            var created = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(created, path);
            Debug.Log($"[Setup] Created {path}");
            return created;
        }

        public static void SetReferences(Object target, params (string Field, Object Value)[] fields)
        {
            var serialized = new SerializedObject(target);
            foreach ((string field, Object value) in fields)
            {
                SerializedProperty property = serialized.FindProperty(field);
                if (property == null)
                {
                    throw new System.InvalidOperationException($"{target.GetType().Name} has no serialized field '{field}'.");
                }

                property.objectReferenceValue = value;
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(target);

            // Assigning a stale (unloaded) asset silently stores null; fail loudly instead.
            var verify = new SerializedObject(target);
            foreach ((string field, Object value) in fields)
            {
                if (value != null && verify.FindProperty(field).objectReferenceValue == null)
                {
                    throw new System.InvalidOperationException($"{target.GetType().Name}.{field} is null after assignment.");
                }
            }
        }

        public static Material Lit(string path, Color color, float smoothness = 0.15f)
        {
            var material = new Material(Shader.Find(LitShader)) { enableInstancing = true };
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Smoothness", smoothness);
            return SaveAsset(material, path);
        }

        public static GameObject Primitive(
            Transform parent,
            PrimitiveType type,
            string name,
            Vector3 position,
            Vector3 scale,
            Material material,
            bool collider = false)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localScale = scale;
            go.GetComponent<MeshRenderer>().sharedMaterial = material;
            if (!collider)
            {
                Object.DestroyImmediate(go.GetComponent<Collider>());
            }

            return go;
        }

        public static GameObject SavePrefab(GameObject root, string path)
        {
            try
            {
                return PrefabUtility.SaveAsPrefabAsset(root, path);
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }
    }
}
