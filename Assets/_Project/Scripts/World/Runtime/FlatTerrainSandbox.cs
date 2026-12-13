using System.Collections.Generic;
using UnityEngine;

namespace SnowballBattleRoyale.World
{
    /// <summary>
    /// A small flat snowfield built at runtime, with digging enabled. For sandbox scenes and tests
    /// that need real terrain (digging, melting) without generating the whole 700 m world.
    /// The surface sits at this object's Y position.
    /// </summary>
    [DefaultExecutionOrder(-200)]
    [DisallowMultipleComponent]
    public sealed class FlatTerrainSandbox : MonoBehaviour
    {
        private const float Depth = 20f;

        [SerializeField]
        private WorldPrefabsSO _prefabs;

        [SerializeField, Min(8f)]
        private float _size = 80f;

        public Terrain Terrain { get; private set; }

        public TerrainDigSystem DigSystem { get; private set; }

        private void Awake()
        {
            Build();
        }

        public void Configure(WorldPrefabsSO prefabs, float size)
        {
            _prefabs = prefabs;
            _size = size;
        }

        public void Build()
        {
            if (Terrain != null || _prefabs == null)
            {
                return;
            }

            const int resolution = 129;
            const float height = Depth * 2f;

            var data = new TerrainData { heightmapResolution = resolution };
            data.size = new Vector3(_size, height, _size);

            var heights = new float[resolution, resolution];
            for (int z = 0; z < resolution; z++)
            {
                for (int x = 0; x < resolution; x++)
                {
                    heights[z, x] = Depth / height;
                }
            }

            data.SetHeights(0, 0, heights);
            data.terrainLayers = _prefabs.TerrainLayers;
            data.alphamapResolution = 128;

            var alphas = new float[128, 128, data.alphamapLayers];
            for (int z = 0; z < 128; z++)
            {
                for (int x = 0; x < 128; x++)
                {
                    alphas[z, x, (int)TerrainLayerId.Snow] = 1f;
                }
            }

            data.SetAlphamaps(0, 0, alphas);

            GameObject terrainObject = Terrain.CreateTerrainGameObject(data);
            terrainObject.name = "FlatTerrain";
            terrainObject.transform.SetParent(transform, false);
            terrainObject.transform.position = transform.position + new Vector3(-_size * 0.5f, -Depth, -_size * 0.5f);

            Terrain = terrainObject.GetComponent<Terrain>();
            Terrain.materialTemplate = _prefabs.TerrainMaterial;

            DigSystem = terrainObject.AddComponent<TerrainDigSystem>();
            var openPlain = new BiomeMap(new List<BiomeRegion>(), BiomeDefinition.CreateDefaults(), seed: 1);
            DigSystem.Initialize(Terrain, openPlain, new DigSettings(), new SoilSettings());
        }
    }
}
