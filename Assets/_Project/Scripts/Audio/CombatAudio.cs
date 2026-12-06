using SnowballBattleRoyale.Domain;
using UnityEngine;

namespace SnowballBattleRoyale.Audio
{
    /// <summary>
    /// Plays combat sounds in response to <see cref="CombatEvents"/>. Lives on the player (next to the
    /// AudioListener); Phase 9 replaces the procedural clips and routes them through the mixer.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CombatAudio : MonoBehaviour
    {
        [SerializeField, Range(0f, 1f)]
        private float _volume = 0.8f;

        private GameObject Self => transform.root.gameObject;

        private void OnEnable()
        {
            CombatEvents.SnowballThrown += OnThrown;
            CombatEvents.SnowballImpact += OnImpact;
            CombatEvents.Damaged += OnDamaged;
            CombatEvents.Killed += OnKilled;
            CombatEvents.WallBuilt += OnWallBuilt;
        }

        private void OnDisable()
        {
            CombatEvents.SnowballThrown -= OnThrown;
            CombatEvents.SnowballImpact -= OnImpact;
            CombatEvents.Damaged -= OnDamaged;
            CombatEvents.Killed -= OnKilled;
            CombatEvents.WallBuilt -= OnWallBuilt;
        }

        private void OnThrown(Vector3 origin, GameObject thrower) => Play(ProceduralSfx.Throw, origin, 0.6f);

        private void OnImpact(Vector3 point, ImpactSurface surface)
        {
            if (surface != ImpactSurface.Damageable)
            {
                Play(ProceduralSfx.Impact, point, 0.7f);
            }
        }

        private void OnDamaged(DamageReport report)
        {
            if (report.Target == Self)
            {
                Play(ProceduralSfx.Hurt, transform.position, 1f);
            }
            else if (!report.Outcome.Killed)
            {
                Play(ProceduralSfx.Hit, report.Damage.Point, 0.9f);
            }
        }

        private void OnKilled(DamageReport report)
        {
            if (report.Target != Self)
            {
                Play(ProceduralSfx.Defeat, report.Damage.Point, 1f);
            }
        }

        private void OnWallBuilt(Vector3 position, GameObject builder) => Play(ProceduralSfx.Wall, position, 0.9f);

        private void Play(AudioClip clip, Vector3 position, float volume)
        {
            AudioSource.PlayClipAtPoint(clip, position, volume * _volume);
        }
    }
}
