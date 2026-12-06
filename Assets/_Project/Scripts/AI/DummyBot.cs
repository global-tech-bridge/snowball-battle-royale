using System.Collections.Generic;
using SnowballBattleRoyale.Domain;
using UnityEngine;

namespace SnowballBattleRoyale.AI
{
    /// <summary>
    /// A stand-in bot for Phase 4: it can be hit, wears optional body armour, shows its health,
    /// topples over when defeated and stands back up after a delay. Phase 7 replaces it with bots
    /// that move, think and throw back; they implement <see cref="IDamageable"/> the same way.
    /// </summary>
    [RequireComponent(typeof(CapsuleCollider))]
    public sealed class DummyBot : MonoBehaviour, IDamageable
    {
        private static readonly List<DummyBot> Bots = new List<DummyBot>();

        [SerializeField, Min(1f)]
        private float _maxHealth = 100f;

        [Tooltip("Takes half damage, like a player wearing body armour (Phase 6).")]
        [SerializeField]
        private bool _hasBodyArmor;

        [Tooltip("Seconds after defeat before it stands back up. 0 stays down.")]
        [SerializeField, Min(0f)]
        private float _respawnDelay = 5f;

        [Tooltip("Visual root that topples when defeated.")]
        [SerializeField]
        private Transform _body;

        [SerializeField]
        private bool _showHealthBar = true;

        private Health _health;
        private CapsuleCollider _collider;
        private float _downTime;
        private float _toppleElapsed;
        private Quaternion _uprightRotation;
        private Vector3 _toppleAxis;

        public static IReadOnlyList<DummyBot> All => Bots;

        public Health Health => _health ??= new Health(_maxHealth);

        public bool IsDead => Health.IsDead;

        public bool HasBodyArmor
        {
            get => _hasBodyArmor;
            set => _hasBodyArmor = value;
        }

        private void Awake()
        {
            _collider = GetComponent<CapsuleCollider>();
            if (_body != null)
            {
                _uprightRotation = _body.localRotation;
            }
        }

        private void OnEnable() => Bots.Add(this);

        private void OnDisable() => Bots.Remove(this);

        public DamageOutcome ApplyDamage(DamageInfo damage)
        {
            DamageOutcome outcome = Health.TakeDamage(DamageCalculator.Compute(damage.Amount, _hasBodyArmor));
            if (outcome.Killed)
            {
                GoDown(damage.Direction);
            }

            return outcome;
        }

        private void GoDown(Vector3 hitDirection)
        {
            // No longer an obstacle or a target once it is down.
            _collider.enabled = false;
            _downTime = 0f;
            _toppleElapsed = 0f;

            // Fall away from the hit.
            Vector3 away = Vector3.ProjectOnPlane(hitDirection, Vector3.up);
            _toppleAxis = away.sqrMagnitude > 1e-4f ? Vector3.Cross(Vector3.up, away.normalized) : transform.right;
        }

        private void Update()
        {
            if (!IsDead)
            {
                return;
            }

            _downTime += Time.deltaTime;

            if (_body != null && _toppleElapsed < 1f)
            {
                _toppleElapsed = Mathf.Min(1f, _toppleElapsed + (Time.deltaTime / 0.4f));
                float angle = 90f * _toppleElapsed * _toppleElapsed;
                Vector3 localAxis = transform.InverseTransformDirection(_toppleAxis);
                _body.localRotation = Quaternion.AngleAxis(angle, localAxis) * _uprightRotation;
            }

            if (_respawnDelay > 0f && _downTime >= _respawnDelay)
            {
                StandUp();
            }
        }

        private void StandUp()
        {
            Health.Revive();
            _collider.enabled = true;
            if (_body != null)
            {
                _body.localRotation = _uprightRotation;
            }
        }

        private void OnGUI()
        {
            if (!_showHealthBar || IsDead)
            {
                return;
            }

            Camera viewer = Camera.main;
            if (viewer == null)
            {
                return;
            }

            Vector3 screen = viewer.WorldToScreenPoint(transform.position + (Vector3.up * 2.1f));
            if (screen.z <= 0f || screen.z > 60f)
            {
                return;
            }

            const float width = 60f;
            const float height = 7f;
            var rect = new Rect(screen.x - (width * 0.5f), Screen.height - screen.y, width, height);

            Color previous = GUI.color;
            GUI.color = new Color(0f, 0f, 0f, 0.6f);
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = _hasBodyArmor ? new Color(0.45f, 0.65f, 1f) : new Color(0.9f, 0.3f, 0.3f);
            GUI.DrawTexture(new Rect(rect.x, rect.y, width * Health.Normalized, height), Texture2D.whiteTexture);
            GUI.color = previous;
        }
    }
}
