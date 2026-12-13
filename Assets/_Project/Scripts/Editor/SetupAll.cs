using UnityEditor;

namespace SnowballBattleRoyale.EditorTools
{
    /// <summary>
    /// Regenerates every generated asset in dependency order: the Player prefab uses the combat
    /// settings, and the sandbox scenes use the Player prefab.
    /// </summary>
    public static class SetupAll
    {
        [MenuItem("Tools/Snowball/Rebuild All Generated Assets")]
        public static void RebuildAll()
        {
            CombatSetup.BuildCombatAssets();
            ColdSetup.BuildColdAssets();
            ItemSetup.BuildItemAssets();
            PlayerSetup.BuildPlayerAssets();
            WorldSetup.BuildWorldAssets();
            ItemSetup.WireWorldReferences();
            CombatSetup.BuildSandboxScene();
            ItemSetup.BuildSandboxScene();
        }
    }
}
