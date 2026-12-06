using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using SnowballBattleRoyale.AI;
using SnowballBattleRoyale.Domain;
using SnowballBattleRoyale.Items;
using SnowballBattleRoyale.Player;
using SnowballBattleRoyale.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.TestTools;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace SnowballBattleRoyale.Tests.PlayMode
{
    /// <summary>
    /// Phase 4 acceptance, driven through the real Player prefab with synthetic input: left click
    /// throws and hurts a bot, defeating it gives feedback, Q raises a wall that stops snowballs and
    /// the player, and cold hands scatter throws.
    /// </summary>
    public sealed class CombatPlayModeTests : InputTestFixture
    {
        private const string PlayerPrefabPath = "Assets/_Project/Prefabs/Player/Player.prefab";
        private const string BotPrefabPath = "Assets/_Project/Prefabs/Combat/DummyBot.prefab";
        private const float FrameTime = 1f / 60f;

        private readonly List<GameObject> _spawned = new List<GameObject>();
        private readonly List<DamageReport> _damaged = new List<DamageReport>();
        private readonly List<DamageReport> _killed = new List<DamageReport>();
        private readonly List<ImpactSurface> _impacts = new List<ImpactSurface>();

        private Keyboard _keyboard;
        private Mouse _mouse;
        private GameObject _player;
        private PlayerMovement _movement;
        private SnowballCarrier _carrier;
        private SnowballThrower _thrower;
        private CombatHud _hud;

        public override void Setup()
        {
            base.Setup();
            Time.captureDeltaTime = FrameTime;

            // NUnit reuses one fixture instance for every test: start each test with empty records,
            // before anything is spawned into them.
            _damaged.Clear();
            _killed.Clear();
            _impacts.Clear();
            _spawned.Clear();

            _keyboard = InputSystem.AddDevice<Keyboard>();
            _mouse = InputSystem.AddDevice<Mouse>();

            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "TestGround";
            ground.transform.position = new Vector3(0f, -0.5f, 0f);
            ground.transform.localScale = new Vector3(200f, 1f, 200f);
            _spawned.Add(ground);

            _player = Spawn(PlayerPrefabPath, new Vector3(0f, 0.05f, 0f));
            _movement = _player.GetComponent<PlayerMovement>();
            _carrier = _player.GetComponentInChildren<SnowballCarrier>();
            _thrower = _player.GetComponentInChildren<SnowballThrower>();
            _hud = _player.GetComponentInChildren<CombatHud>();

            CombatEvents.Damaged += _damaged.Add;
            CombatEvents.Killed += _killed.Add;
            CombatEvents.SnowballImpact += OnImpact;
        }

        public override void TearDown()
        {
            CombatEvents.Damaged -= _damaged.Add;
            CombatEvents.Killed -= _killed.Add;
            CombatEvents.SnowballImpact -= OnImpact;

            foreach (GameObject go in _spawned)
            {
                if (go != null)
                {
                    Object.DestroyImmediate(go);
                }
            }

            foreach (SnowWall wall in new List<SnowWall>(SnowWall.All))
            {
                Object.DestroyImmediate(wall.gameObject);
            }

            Time.captureDeltaTime = 0f;
            base.TearDown();
        }

        private void OnImpact(Vector3 point, ImpactSurface surface) => _impacts.Add(surface);

        // ---------- throwing ----------

        [UnityTest]
        public IEnumerator LeftClick_ThrowsASnowballForwardAtFiftyMetresPerSecond()
        {
            yield return Frames(5);
            Snowball thrown = null;
            _thrower.Thrown += ball => thrown = ball;

            yield return Click(_mouse.leftButton);

            Assert.That(thrown, Is.Not.Null, "Left click did not throw.");
            Assert.That(thrown.Velocity.z, Is.EqualTo(50f).Within(1f));
            Assert.That(Mathf.Abs(thrown.Velocity.x), Is.LessThan(0.5f));
        }

        [UnityTest]
        public IEnumerator Throwing_UsesOneSnowball()
        {
            yield return Frames(5);
            int before = _carrier.Count;

            yield return Click(_mouse.leftButton);

            Assert.That(_carrier.Count, Is.EqualTo(before - 1));
        }

        [UnityTest]
        public IEnumerator WithNoSnowballs_NothingIsThrown()
        {
            yield return Frames(5);
            _carrier.Pouch.TryConsume(_carrier.Count);
            int thrown = 0;
            _thrower.Thrown += _ => thrown++;

            yield return Click(_mouse.leftButton);

            Assert.That(thrown, Is.EqualTo(0));
        }

        [UnityTest]
        public IEnumerator HittingABot_DamagesIt()
        {
            DummyBot bot = SpawnBot(new Vector3(0f, 0f, 10f));
            yield return Frames(5);

            yield return Click(_mouse.leftButton);
            for (int i = 0; i < 60 && _damaged.Count == 0; i++)
            {
                yield return null;
            }

            // The hit marker only flashes briefly, so check it the moment the hit lands.
            Assert.That(_hud.HitMarkerVisible, Is.True, "Hitting something should flash the hit marker.");

            float damage = _thrower.Settings.Damage;
            Assert.That(bot.Health.Current, Is.EqualTo(bot.Health.Max - damage).Within(0.01f));
            Assert.That(_damaged, Has.Count.EqualTo(1));
            Assert.That(_damaged[0].Damage.Source, Is.SameAs(_player), "The hit should be credited to the player.");
        }

        [UnityTest]
        public IEnumerator ArmouredBot_TakesHalfDamage()
        {
            DummyBot bot = SpawnBot(new Vector3(0f, 0f, 10f));
            bot.HasBodyArmor = true;
            yield return Frames(5);

            yield return Click(_mouse.leftButton);
            yield return Frames(30);

            Assert.That(bot.Health.Current, Is.EqualTo(bot.Health.Max - (_thrower.Settings.Damage * 0.5f)).Within(0.01f));
        }

        [UnityTest]
        public IEnumerator DefeatingABot_GivesFeedback()
        {
            DummyBot bot = SpawnBot(new Vector3(0f, 0f, 10f));
            yield return Frames(5);

            int throwsNeeded = Mathf.CeilToInt(bot.Health.Max / _thrower.Settings.Damage);
            for (int i = 0; i < throwsNeeded; i++)
            {
                yield return Click(_mouse.leftButton);
                yield return Seconds(_thrower.Settings.ThrowCooldown + 0.05f);
            }

            yield return Frames(10);

            Assert.That(bot.IsDead, Is.True);
            Assert.That(_killed, Has.Count.EqualTo(1));
            Assert.That(_killed[0].Target, Is.SameAs(bot.gameObject));
            Assert.That(_hud.DefeatMarkerVisible, Is.True, "Defeating a bot should show the defeat marker.");
            Assert.That(bot.GetComponent<Collider>().enabled, Is.False, "A defeated bot should no longer block shots.");
        }

        [UnityTest]
        public IEnumerator Snowball_DisappearsAfterThreeSeconds()
        {
            yield return LookUp();
            Snowball thrown = null;
            _thrower.Thrown += ball => thrown = ball;

            yield return Click(_mouse.leftButton);
            Assume.That(thrown, Is.Not.Null);

            yield return Seconds(2.8f);
            Assert.That(thrown.IsFlying, Is.True, "Still in the air before three seconds.");

            yield return Seconds(0.4f);
            Assert.That(thrown.IsFlying, Is.False, "Gone after three seconds.");
            Assert.That(thrown.gameObject.activeSelf, Is.False, "Returned to the pool.");
        }

        [UnityTest]
        public IEnumerator Snowballs_AreReusedFromThePool()
        {
            var thrown = new List<Snowball>();
            _thrower.Thrown += thrown.Add;
            yield return LookUp();

            yield return Click(_mouse.leftButton);
            yield return Seconds(3.3f);
            yield return Click(_mouse.leftButton);

            Assume.That(thrown, Has.Count.EqualTo(2));
            Assert.That(thrown[1], Is.SameAs(thrown[0]), "The expired snowball should be reused.");
        }

        [UnityTest]
        public IEnumerator Snowball_PassesThroughItsOwnThrower()
        {
            DummyBot bot = SpawnBot(new Vector3(0f, 0f, 10f));
            yield return Frames(5);
            float playerHealth = _movement.Stats.Health;

            // Launched from behind the player, straight through them, at the bot.
            Snowball.Launch(_thrower.Settings, new Vector3(0f, 1.2f, -3f), Vector3.forward, _player);
            yield return Frames(30);

            Assert.That(_movement.Stats.Health, Is.EqualTo(playerHealth), "The thrower must not hit themselves.");
            Assert.That(bot.Health.Current, Is.LessThan(bot.Health.Max), "The snowball should carry on to the bot.");
        }

        [UnityTest]
        public IEnumerator BeingHit_HurtsThePlayerAndFlashesTheScreen()
        {
            yield return Frames(5);
            var attacker = new GameObject("Attacker");
            _spawned.Add(attacker);

            Snowball.Launch(_thrower.Settings, new Vector3(0f, 1.2f, 10f), Vector3.back, attacker);
            yield return Frames(30);

            Assert.That(_movement.Stats.Health, Is.EqualTo(_movement.Stats.MaxHealth - _thrower.Settings.Damage).Within(0.01f));
            Assert.That(_hud.DamageFlash01, Is.GreaterThan(0f), "Getting hit should flash the screen.");
        }

        // ---------- snow walls ----------

        [UnityTest]
        public IEnumerator PressingQ_BuildsAWallInFrontForThreeSnowballs()
        {
            yield return Frames(5);
            int before = _carrier.Count;

            yield return Click(_keyboard.qKey);

            Assert.That(SnowWall.All, Has.Count.EqualTo(1));
            SnowWall wall = SnowWall.All[0];
            Assert.That(_carrier.Count, Is.EqualTo(before - 3));
            Assert.That(wall.Box.Center.z, Is.EqualTo(2.2f).Within(0.1f), "Wall should stand 2.2 m ahead.");
            Assert.That(wall.Box.HalfExtents * 2f, Is.EqualTo(new Vector3(3f, 1.5f, 0.8f)));
        }

        [UnityTest]
        public IEnumerator PressingQ_WithFewerThanThreeSnowballs_BuildsNothing()
        {
            yield return Frames(5);
            _carrier.Pouch.TryConsume(_carrier.Count - 2);

            yield return Click(_keyboard.qKey);

            Assert.That(SnowWall.All, Is.Empty);
            Assert.That(_carrier.Count, Is.EqualTo(2), "A refused wall must not cost anything.");
        }

        [UnityTest]
        public IEnumerator WallsCannotBeStackedOnEachOther()
        {
            yield return Frames(5);
            yield return Click(_keyboard.qKey);
            int afterFirst = _carrier.Count;

            yield return Click(_keyboard.qKey);

            Assert.That(SnowWall.All, Has.Count.EqualTo(1));
            Assert.That(_carrier.Count, Is.EqualTo(afterFirst));
        }

        [UnityTest]
        public IEnumerator Wall_StopsSnowballsThrownAtTheBuilder()
        {
            yield return Frames(5);
            yield return Click(_keyboard.qKey);
            Assume.That(SnowWall.All, Has.Count.EqualTo(1));
            float health = _movement.Stats.Health;

            // An attacker 15 m away on the far side throws at the builder's chest.
            yield return LaunchAtPlayerFrom(Vector3.forward * 15f);

            Assert.That(_movement.Stats.Health, Is.EqualTo(health), "The wall should take the hit.");
            Assert.That(_impacts, Has.Member(ImpactSurface.Wall));
        }

        [UnityTest]
        public IEnumerator CrouchingBehindTheWall_OwnThrowsHitTheWall()
        {
            // The wall is 1.5 m tall: a standing thrower (eyes at 1.6 m) can throw over it, a
            // crouching one (eyes at 0.95 m) is fully behind it.
            DummyBot bot = SpawnBot(new Vector3(0f, 0f, 10f));
            yield return Frames(5);
            yield return Click(_keyboard.qKey);
            yield return Click(_keyboard.cKey);
            yield return Seconds(0.6f);

            yield return Click(_mouse.leftButton);
            yield return Frames(30);

            Assert.That(bot.Health.Current, Is.EqualTo(bot.Health.Max));
            Assert.That(_impacts, Has.Member(ImpactSurface.Wall));
        }

        [UnityTest]
        public IEnumerator StandingThrower_CanThrowOverTheWall()
        {
            DummyBot bot = SpawnBot(new Vector3(0f, 0f, 10f));
            yield return Frames(5);
            yield return Click(_keyboard.qKey);
            yield return Seconds(0.5f);

            yield return Click(_mouse.leftButton);
            yield return Frames(30);

            Assert.That(bot.Health.Current, Is.LessThan(bot.Health.Max), "Eyes at 1.6 m clear a 1.5 m wall.");
        }

        [UnityTest]
        public IEnumerator Wall_StopsThePlayer()
        {
            yield return Frames(5);
            yield return Click(_keyboard.qKey);
            Assume.That(SnowWall.All, Has.Count.EqualTo(1));
            float nearFace = SnowWall.All[0].Box.Center.z - SnowWall.All[0].Box.HalfExtents.z;

            Press(_keyboard.wKey);
            yield return Seconds(2f);
            Release(_keyboard.wKey);

            Assert.That(_player.transform.position.z, Is.LessThan(nearFace), "The player must not pass through the wall.");
        }

        [UnityTest]
        public IEnumerator Wall_BlocksShotsFromAnyAngle()
        {
            // Turned 45 degrees: a wall blocking only by its axis-aligned bounds would leak here.
            yield return Frames(5);
            Set(_mouse.delta, new Vector2(45f / 0.12f, 0f));
            yield return Frames(3);
            yield return Click(_keyboard.qKey);
            Assume.That(SnowWall.All, Has.Count.EqualTo(1));
            Assume.That(SnowWall.All[0].Box.YawDegrees, Is.EqualTo(45f).Within(1f));
            float health = _movement.Stats.Health;

            Vector3 diagonal = new Vector3(1f, 0f, 1f).normalized;
            yield return LaunchAtPlayerFrom(diagonal * 15f);

            Assert.That(_movement.Stats.Health, Is.EqualTo(health));
            Assert.That(_impacts, Has.Member(ImpactSurface.Wall));
        }

        // ---------- cold accuracy ----------

        [UnityTest]
        public IEnumerator WarmHands_ThrowExactly()
        {
            yield return Frames(5);
            _movement.Stats.SetCold(0f);

            List<float> errors = null;
            yield return MeasureThrowErrors(5, result => errors = result);

            Assert.That(errors, Is.All.LessThan(0.01f));
        }

        [UnityTest]
        public IEnumerator ColdHands_AtTwentyFivePercentOrMore_ScatterThrows()
        {
            yield return Frames(5);
            _movement.Stats.SetCold(90f);

            List<float> errors = null;
            yield return MeasureThrowErrors(8, result => errors = result);

            Assert.That(errors, Has.Some.GreaterThan(0.5f), "Cold throws should stray from the aim.");
            float maxSpread = _thrower.Settings.SpreadAtMaxCold + 0.01f;
            Assert.That(errors, Is.All.LessThanOrEqualTo(maxSpread), "But never outside the cold spread cone.");
        }

        // ---------- helpers ----------

        /// <summary>Angle (degrees) between the camera's aim and each thrown snowball's launch direction.</summary>
        private IEnumerator MeasureThrowErrors(int throws, System.Action<List<float>> done)
        {
            var errors = new List<float>();
            Transform aim = _player.GetComponentInChildren<Camera>().transform;
            _thrower.Thrown += ball => errors.Add(Vector3.Angle(aim.forward, ball.Velocity));
            _carrier.Pouch.Add(_carrier.Pouch.Capacity);

            for (int i = 0; i < throws; i++)
            {
                yield return Click(_mouse.leftButton);
                yield return Seconds(_thrower.Settings.ThrowCooldown + 0.05f);
                _carrier.Pouch.Add(1);
            }

            done(errors);
        }

        /// <summary>Throws a snowball at the player's chest from <paramref name="offset"/> metres away.</summary>
        private IEnumerator LaunchAtPlayerFrom(Vector3 offset)
        {
            var attacker = new GameObject("Attacker");
            _spawned.Add(attacker);
            Vector3 chest = _player.transform.position + (Vector3.up * 1.0f);
            Vector3 origin = chest + offset;
            Snowball.Launch(_thrower.Settings, origin, (chest - origin).normalized, attacker);
            yield return Frames(40);
        }

        private GameObject Spawn(string path, Vector3 position)
        {
            GameObject prefab = Load<GameObject>(path);
            Assert.That(prefab, Is.Not.Null, $"Missing {path}");
            GameObject instance = Object.Instantiate(prefab, position, Quaternion.identity);
            _spawned.Add(instance);
            return instance;
        }

        private DummyBot SpawnBot(Vector3 position)
        {
            return Spawn(BotPrefabPath, position).GetComponent<DummyBot>();
        }

        private IEnumerator LookUp()
        {
            yield return Frames(3);
            Set(_mouse.delta, new Vector2(0f, 600f));
            yield return Frames(3);
        }

        private IEnumerator Click(ButtonControl button)
        {
            Press(button);
            yield return null;
            Release(button);
            yield return null;
        }

        private static IEnumerator Frames(int count)
        {
            for (int i = 0; i < count; i++)
            {
                yield return null;
            }
        }

        private static IEnumerator Seconds(float seconds) => Frames(Mathf.CeilToInt(seconds / FrameTime));

        private static T Load<T>(string path) where T : Object
        {
#if UNITY_EDITOR
            return AssetDatabase.LoadAssetAtPath<T>(path);
#else
            return null;
#endif
        }
    }
}
