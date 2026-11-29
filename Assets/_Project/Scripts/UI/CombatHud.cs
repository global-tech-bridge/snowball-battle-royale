using SnowballBattleRoyale.Domain;
using SnowballBattleRoyale.Items;
using SnowballBattleRoyale.Player;
using UnityEngine;

namespace SnowballBattleRoyale.UI
{
    /// <summary>
    /// Placeholder combat HUD (IMGUI): crosshair, hit marker, defeat marker, damage flash, snowball
    /// count and build messages. Phase 10 rebuilds it in UI Toolkit; the state it shows is exposed
    /// so tests can assert on feedback without reading pixels.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CombatHud : MonoBehaviour
    {
        private const float HitMarkerSeconds = 0.18f;
        private const float DefeatSeconds = 1.2f;
        private const float FlashSeconds = 0.5f;
        private const float BuildMessageSeconds = 1.5f;

        [SerializeField]
        private SnowballCarrier _carrier;

        [SerializeField]
        private PlayerCombat _combat;

        private float _hitMarkerUntil = float.NegativeInfinity;
        private float _defeatUntil = float.NegativeInfinity;
        private float _flashStart = float.NegativeInfinity;
        private GUIStyle _labelStyle;
        private GUIStyle _bannerStyle;

        public bool HitMarkerVisible => Time.time < _hitMarkerUntil;

        public bool DefeatMarkerVisible => Time.time < _defeatUntil;

        /// <summary>Damage flash strength, 1 right after being hit, fading to 0.</summary>
        public float DamageFlash01 => Mathf.Clamp01(1f - ((Time.time - _flashStart) / FlashSeconds));

        private GameObject Self => transform.root.gameObject;

        private void Awake()
        {
            if (_carrier == null)
            {
                _carrier = GetComponentInParent<SnowballCarrier>();
            }

            if (_combat == null)
            {
                _combat = GetComponentInParent<PlayerCombat>();
            }
        }

        private void OnEnable()
        {
            CombatEvents.Damaged += OnDamaged;
            CombatEvents.Killed += OnKilled;
        }

        private void OnDisable()
        {
            CombatEvents.Damaged -= OnDamaged;
            CombatEvents.Killed -= OnKilled;
        }

        private void OnDamaged(DamageReport report)
        {
            if (report.Damage.Source == Self && report.Target != Self)
            {
                _hitMarkerUntil = Time.time + HitMarkerSeconds;
            }

            if (report.Target == Self && report.Outcome.Applied > 0f)
            {
                _flashStart = Time.time;
            }
        }

        private void OnKilled(DamageReport report)
        {
            if (report.Damage.Source == Self && report.Target != Self)
            {
                _defeatUntil = Time.time + DefeatSeconds;
            }
        }

        private void OnGUI()
        {
            EnsureStyles();

            float flash = DamageFlash01;
            if (flash > 0f)
            {
                DrawRect(new Rect(0f, 0f, Screen.width, Screen.height), new Color(0.85f, 0.92f, 1f, 0.45f * flash));
            }

            var center = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
            DrawCrosshair(center);

            if (HitMarkerVisible || DefeatMarkerVisible)
            {
                DrawHitMarker(center, DefeatMarkerVisible ? new Color(1f, 0.3f, 0.25f) : Color.white);
            }

            if (DefeatMarkerVisible)
            {
                GUI.Label(new Rect(center.x - 150f, center.y + 40f, 300f, 40f), "DEFEATED", _bannerStyle);
            }

            if (_carrier != null)
            {
                GUI.Label(
                    new Rect(Screen.width - 220f, Screen.height - 46f, 200f, 30f),
                    $"SNOW  {_carrier.Count} / {_carrier.Pouch.Capacity}",
                    _labelStyle);
            }

            string message = BuildMessage();
            if (message != null)
            {
                GUI.Label(new Rect(center.x - 150f, center.y + 80f, 300f, 30f), message, _labelStyle);
            }
        }

        private string BuildMessage()
        {
            if (_combat == null || _combat.LastBuild == null || Time.time - _combat.LastBuildTime > BuildMessageSeconds)
            {
                return null;
            }

            return _combat.LastBuild switch
            {
                BuildResult.NotEnoughSnow => "Need 3 snowballs for a wall",
                BuildResult.Blocked => "No room for a wall here",
                _ => null,
            };
        }

        private static void DrawCrosshair(Vector2 c)
        {
            var color = new Color(1f, 1f, 1f, 0.85f);
            DrawRect(new Rect(c.x - 1f, c.y - 9f, 2f, 6f), color);
            DrawRect(new Rect(c.x - 1f, c.y + 3f, 2f, 6f), color);
            DrawRect(new Rect(c.x - 9f, c.y - 1f, 6f, 2f), color);
            DrawRect(new Rect(c.x + 3f, c.y - 1f, 6f, 2f), color);
        }

        private static void DrawHitMarker(Vector2 c, Color color)
        {
            Matrix4x4 previous = GUI.matrix;
            foreach (float angle in new[] { 45f, 135f, 225f, 315f })
            {
                GUIUtility.RotateAroundPivot(angle, c);
                DrawRect(new Rect(c.x + 6f, c.y - 1f, 8f, 2f), color);
                GUI.matrix = previous;
            }
        }

        private static void DrawRect(Rect rect, Color color)
        {
            Color previous = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = previous;
        }

        private void EnsureStyles()
        {
            _labelStyle ??= new GUIStyle(GUI.skin.label)
            {
                fontSize = 16,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = Color.white },
            };

            _bannerStyle ??= new GUIStyle(_labelStyle)
            {
                fontSize = 26,
                normal = { textColor = new Color(1f, 0.35f, 0.3f) },
            };
        }
    }
}
