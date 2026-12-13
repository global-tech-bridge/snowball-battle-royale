using SnowballBattleRoyale.Domain;
using SnowballBattleRoyale.Player;
using UnityEngine;

namespace SnowballBattleRoyale.UI
{
    /// <summary>
    /// Cold feedback (placeholder IMGUI, replaced in Phase 10): frost creeping in from the screen
    /// edges as cold rises, and a warning for each debuff stage. State is exposed for tests.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ColdHud : MonoBehaviour
    {
        private const float MaxFrostAlpha = 0.55f;

        [SerializeField]
        private PlayerCold _cold;

        [SerializeField]
        private PlayerMovement _movement;

        private Texture2D _vignette;
        private GUIStyle _warningStyle;

        /// <summary>Strength of the blue frost overlay, 0 below the first debuff stage.</summary>
        public float ScreenFrost01 { get; private set; }

        /// <summary>The warning currently shown, or null.</summary>
        public string Warning { get; private set; }

        private void Awake()
        {
            if (_cold == null)
            {
                _cold = GetComponentInParent<PlayerCold>();
            }

            if (_movement == null)
            {
                _movement = GetComponentInParent<PlayerMovement>();
            }
        }

        private void OnDestroy()
        {
            if (_vignette != null)
            {
                Destroy(_vignette);
            }
        }

        private void Update()
        {
            float cold = _movement != null && _movement.Stats != null ? _movement.Stats.Cold : 0f;
            ColdSystem system = _cold != null ? _cold.System : null;
            if (system == null)
            {
                ScreenFrost01 = 0f;
                Warning = null;
                return;
            }

            // Frost starts at the first debuff and is full at 100%.
            float threshold = system.Config.SlowThreshold;
            ScreenFrost01 = Mathf.Clamp01((cold - threshold) / Mathf.Max(1f, ColdSystem.MaxCold - threshold));

            Warning = system.StageFor(cold) switch
            {
                ColdStage.Freezing => "FREEZING!  Get to a fire",
                ColdStage.StaminaDrain => "Cold: sprinting costs double stamina",
                ColdStage.Slowed => "Cold: moving slower, throws scatter",
                _ => null,
            };

            if (_cold.CurrentRate < 0f && cold > 0f)
            {
                Warning = Warning == null ? "Warming up" : Warning + "  (warming up)";
            }
        }

        private void OnGUI()
        {
            if (ScreenFrost01 > 0f)
            {
                Color previous = GUI.color;
                GUI.color = new Color(0.55f, 0.75f, 1f, MaxFrostAlpha * ScreenFrost01);
                GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Vignette, ScaleMode.StretchToFill);
                GUI.color = previous;
            }

            if (Warning == null)
            {
                return;
            }

            _warningStyle ??= new GUIStyle(GUI.skin.label)
            {
                fontSize = 18,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
            };

            bool freezing = _cold != null && _cold.Stage == ColdStage.Freezing;

            // Freezing blinks so it cannot be missed.
            bool visible = !freezing || Mathf.Repeat(Time.time, 0.8f) < 0.55f;
            if (visible)
            {
                _warningStyle.normal.textColor = freezing ? new Color(0.55f, 0.8f, 1f) : new Color(0.85f, 0.92f, 1f);
                GUI.Label(new Rect((Screen.width * 0.5f) - 250f, Screen.height * 0.22f, 500f, 30f), Warning, _warningStyle);
            }
        }

        /// <summary>White at the edges, clear in the middle; tinted blue when drawn.</summary>
        private Texture2D Vignette
        {
            get
            {
                if (_vignette != null)
                {
                    return _vignette;
                }

                const int size = 128;
                _vignette = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
                var pixels = new Color[size * size];
                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        float dx = ((x + 0.5f) / size * 2f) - 1f;
                        float dy = ((y + 0.5f) / size * 2f) - 1f;
                        float edge = Mathf.Clamp01((Mathf.Sqrt((dx * dx) + (dy * dy)) - 0.45f) / 0.75f);
                        pixels[(y * size) + x] = new Color(1f, 1f, 1f, 0.25f + (0.75f * edge * edge));
                    }
                }

                _vignette.SetPixels(pixels);
                _vignette.Apply();
                return _vignette;
            }
        }
    }
}
