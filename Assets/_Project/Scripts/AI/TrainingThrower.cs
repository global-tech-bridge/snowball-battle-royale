using SnowballBattleRoyale.Items;
using UnityEngine;

namespace SnowballBattleRoyale.AI
{
    /// <summary>
    /// A sandbox target that throws back: every few seconds it lobs a snowball at the player if they
    /// are in range. Lets body armour's damage reduction be felt before Phase 7's bots exist.
    /// </summary>
    [RequireComponent(typeof(SnowballThrower))]
    public sealed class TrainingThrower : MonoBehaviour
    {
        [SerializeField, Min(0.5f)]
        private float _interval = 3f;

        [SerializeField, Min(1f)]
        private float _range = 25f;

        [Tooltip("Height of the throw origin above the feet (m).")]
        [SerializeField]
        private float _eyeHeight = 1.55f;

        private SnowballThrower _thrower;
        private DummyBot _body;
        private float _cooldown;

        private void Awake()
        {
            _thrower = GetComponent<SnowballThrower>();
            _body = GetComponent<DummyBot>();
            _cooldown = _interval;
        }

        private void Update()
        {
            if (_body != null && _body.IsDead)
            {
                return;
            }

            _cooldown -= Time.deltaTime;
            if (_cooldown > 0f)
            {
                return;
            }

            _cooldown = _interval;
            GameObject target = GameObject.FindWithTag("Player");
            if (target == null)
            {
                return;
            }

            Vector3 eye = transform.position + (Vector3.up * _eyeHeight);
            Vector3 chest = target.transform.position + (Vector3.up * 1.2f);
            if (Vector3.Distance(eye, chest) > _range)
            {
                return;
            }

            // Never runs dry: this is a training target.
            if (_thrower.Carrier != null)
            {
                _thrower.Carrier.Pouch.Add(1);
            }

            _thrower.TryThrow(eye, chest - eye, cold: 0f);
        }
    }
}
