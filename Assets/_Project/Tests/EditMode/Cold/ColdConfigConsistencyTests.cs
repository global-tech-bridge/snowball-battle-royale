using NUnit.Framework;
using SnowballBattleRoyale.Player;
using SnowballBattleRoyale.World;
using UnityEngine;

namespace SnowballBattleRoyale.Tests.EditMode.Cold
{
    /// <summary>
    /// The 75% stamina stage is applied by PlayerStats (Phase 2) but announced by the cold HUD
    /// (Phase 5); the two configs must agree or the warning would lie.
    /// </summary>
    public sealed class ColdConfigConsistencyTests
    {
        [Test]
        public void StaminaDrainThreshold_MatchesThePlayerStatsDefault()
        {
            var cold = ScriptableObject.CreateInstance<ColdSystemConfigSO>();
            var stats = ScriptableObject.CreateInstance<PlayerStatsSO>();
            try
            {
                Assert.That(cold.StaminaDrainThreshold, Is.EqualTo(stats.ColdStaminaPenaltyThreshold));
            }
            finally
            {
                Object.DestroyImmediate(cold);
                Object.DestroyImmediate(stats);
            }
        }
    }
}
