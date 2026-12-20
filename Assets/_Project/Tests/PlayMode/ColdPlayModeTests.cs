using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using SnowballBattleRoyale.Domain;
using SnowballBattleRoyale.Player;
using SnowballBattleRoyale.UI;
using SnowballBattleRoyale.World;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace SnowballBattleRoyale.Tests.PlayMode
{
    /// <summary>
    /// Phase 5 acceptance on the real Player prefab: lingering in the cold builds cold and then hurts,
    /// a campfire warms, cold armour slows the build-up, cold slows movement, the HUD frosts over and
    /// warns, and melt zones warm and refreeze.
    /// </summary>
    public sealed class ColdPlayModeTests : InputTestFixture
    {
        private const string PlayerPrefabPath = "Assets/_Project/Prefabs/Player/Player.prefab";
        private const string CampfirePrefabPath = "Assets/_Project/Prefabs/World/Campfire.prefab";
        private const string MeltZonePrefabPath = "Assets/_Project/Prefabs/Cold/MeltZone.prefab";
        private const float FrameTime = 1f / 60f;

        private readonly List<GameObject> _spawned = new List<GameObject>();

        private Keyboard _keyboard;
        private Mouse _mouse;
        private GameObject _player;
        private PlayerMovement _movement;
        private PlayerCold _cold;
        private ColdHud _hud;

        private PlayerStats Stats => _movement.Stats;

        public override void Setup()
        {
            base.Setup();
            Time.captureDeltaTime = FrameTime;
            _spawned.Clear();
            Climate.Reset();

            _keyboard = InputSystem.AddDevice<Keyboard>();
            _mouse = InputSystem.AddDevice<Mouse>();

            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.transform.position = new Vector3(0f, -0.5f, 0f);
            ground.transform.localScale = new Vector3(200f, 1f, 200f);
            _spawned.Add(ground);

            _player = Spawn(PlayerPrefabPath, new Vector3(0f, 0.05f, 0f));
            _movement = _player.GetComponent<PlayerMovement>();
            _cold = _player.GetComponent<PlayerCold>();
            _hud = _player.GetComponent<ColdHud>();
            Assert.That(_cold, Is.Not.Null, "Player prefab has no PlayerCold.");
        }

        public override void TearDown()
        {
            foreach (GameObject go in _spawned)
            {
                if (go != null)
                {
                    Object.DestroyImmediate(go);
                }
            }

            foreach (MeltZone zone in new List<MeltZone>(MeltZone.All))
            {
                Object.DestroyImmediate(zone.gameObject);
            }

            Climate.Reset();
            Time.captureDeltaTime = 0f;
            base.TearDown();
        }

        // ---------- acceptance ----------

        [UnityTest]
        public IEnumerator LingeringInTheCold_BuildsColdAndThenHurts()
        {
            Climate.TemperatureCelsius = -17f;
            yield return Frames(5);
            Stats.SetCold(0f);

            yield return Seconds(5f);
            Assert.That(Stats.Cold, Is.GreaterThan(1f), "Standing in the cold should chill.");

            // Skip ahead to the edge of freezing, then keep standing.
            Stats.SetCold(84f);
            float health = Stats.Health;
            yield return Seconds(4f);

            Assert.That(Stats.Cold, Is.GreaterThanOrEqualTo(85f));
            Assert.That(Stats.Health, Is.LessThan(health), "Freezing should hurt.");
            Assert.That(_cold.Stage, Is.EqualTo(ColdStage.Freezing));
        }

        [UnityTest]
        public IEnumerator ACampfireWithinEightMetres_WarmsYouUp()
        {
            Climate.TemperatureCelsius = -31f;
            SpawnCampfire(new Vector3(0f, 0f, 5f));
            yield return Frames(5);
            Stats.SetCold(60f);

            yield return Seconds(2f);

            Assert.That(Stats.Cold, Is.LessThan(60f));
            Assert.That(_cold.LastConditions.NearCampfire, Is.True);
        }

        [UnityTest]
        public IEnumerator ACampfireFurtherAway_DoesNotWarm()
        {
            Climate.TemperatureCelsius = -31f;
            SpawnCampfire(new Vector3(0f, 0f, 9f));
            yield return Frames(5);
            Stats.SetCold(60f);

            yield return Seconds(2f);

            Assert.That(Stats.Cold, Is.GreaterThan(60f));
            Assert.That(_cold.LastConditions.NearCampfire, Is.False);
        }

        [UnityTest]
        public IEnumerator ABurnedOutCampfire_GivesNoWarmth()
        {
            Climate.TemperatureCelsius = -31f;
            Campfire fire = SpawnCampfire(new Vector3(0f, 0f, 3f));
            fire.Extinguish();
            yield return Frames(5);
            Stats.SetCold(60f);

            yield return Seconds(1f);

            Assert.That(Stats.Cold, Is.GreaterThan(60f));
        }

        [UnityTest]
        public IEnumerator ColdArmor_HalvesTheBuildUp()
        {
            Climate.TemperatureCelsius = -17f;
            yield return Frames(5);

            float bare = 0f;
            yield return MeasureColdGain(3f, gain => bare = gain);

            _cold.HasColdArmor = true;
            float armored = 0f;
            yield return MeasureColdGain(3f, gain => armored = gain);

            Assume.That(bare, Is.GreaterThan(0.5f));
            Assert.That(armored / bare, Is.EqualTo(0.5f).Within(0.03f));
        }

        // ---------- debuffs ----------

        [UnityTest]
        public IEnumerator FromTwentyFivePercent_YouWalkSlower()
        {
            Climate.TemperatureCelsius = 0f;
            yield return Frames(5);

            float warm = 0f;
            yield return MeasureWalkingSpeed(5f, speed => warm = speed);
            float cold = 0f;
            yield return MeasureWalkingSpeed(40f, speed => cold = speed);

            Assert.That(warm, Is.EqualTo(8f).Within(0.2f));
            Assert.That(cold, Is.EqualTo(8f * 0.85f).Within(0.2f));
        }

        // ---------- HUD ----------

        [UnityTest]
        public IEnumerator WarmPlayer_SeesNoFrostAndNoWarning()
        {
            Climate.TemperatureCelsius = 0f;
            Stats.SetCold(10f);
            yield return Frames(3);

            Assert.That(_hud.ScreenFrost01, Is.EqualTo(0f));
            Assert.That(_hud.Warning, Is.Null);
        }

        [UnityTest]
        public IEnumerator FreezingPlayer_SeesFrostAndAFreezingWarning()
        {
            Climate.TemperatureCelsius = -31f;
            Stats.SetCold(92f);
            yield return Frames(3);

            Assert.That(_hud.ScreenFrost01, Is.GreaterThan(0.8f));
            Assert.That(_hud.Warning, Does.Contain("FREEZING"));
        }

        [UnityTest]
        public IEnumerator EachStage_HasItsOwnWarning()
        {
            Climate.TemperatureCelsius = 0f;
            var warnings = new HashSet<string>();
            foreach (float level in new[] { 30f, 78f, 90f })
            {
                Stats.SetCold(level);
                yield return Frames(2);
                warnings.Add(_hud.Warning);
            }

            Assert.That(warnings, Has.Count.EqualTo(3));
        }

        // ---------- melt zones ----------

        [UnityTest]
        public IEnumerator StandingInAMeltZone_WarmsAndItRefreezesAfterFifteenSeconds()
        {
            Climate.TemperatureCelsius = 0f;
            yield return Frames(5);
            MeltZone zone = Object.Instantiate(Load<MeltZone>(MeltZonePrefabPath), _player.transform.position, Quaternion.identity);
            Stats.SetCold(50f);

            yield return Seconds(2f);
            Assert.That(Stats.Cold, Is.LessThan(50f), "A melt zone should warm whoever stands on it.");

            yield return Seconds(13.5f);
            Assert.That(zone == null, Is.True, "The zone should be gone after 15 seconds.");
            Assert.That(MeltZone.All, Is.Empty);
        }

        [UnityTest]
        public IEnumerator ALitEmitter_MeltsTheGroundWhereItPoints()
        {
            yield return Frames(3);
            Set(_mouse.delta, new Vector2(0f, -380f));
            yield return Frames(3);

            var emitter = _player.GetComponent<MeltZoneEmitter>();
            Assume.That(emitter, Is.Not.Null, "Player prefab has no MeltZoneEmitter.");
            emitter.IsEmitting = true;
            yield return Frames(2);

            Assert.That(MeltZone.All, Has.Count.EqualTo(1));
            Vector3 center = MeltZone.All[0].State.Center;
            Assert.That(Vector3.Distance(center, _player.transform.position), Is.InRange(0.5f, 6f), "Melted where the light points.");

            // Keeping the light on the same spot refreshes that zone instead of stacking new ones.
            yield return Seconds(2f);
            Assert.That(MeltZone.All, Has.Count.EqualTo(1));
        }

        // ---------- helpers ----------

        private IEnumerator MeasureColdGain(float seconds, System.Action<float> done)
        {
            Stats.SetCold(0f);
            yield return null;
            float start = Stats.Cold;
            yield return Seconds(seconds);
            done(Stats.Cold - start);
        }

        private IEnumerator MeasureWalkingSpeed(float cold, System.Action<float> done)
        {
            Stats.SetCold(cold);
            Press(_keyboard.wKey);
            yield return Seconds(0.6f);
            done(_movement.CurrentSpeed);
            Release(_keyboard.wKey);
            yield return Seconds(0.4f);
        }

        private Campfire SpawnCampfire(Vector3 position)
        {
            Campfire fire = Spawn(CampfirePrefabPath, position).GetComponent<Campfire>();
            fire.Initialize(CampfireState.Endless);
            return fire;
        }

        private GameObject Spawn(string path, Vector3 position)
        {
            GameObject prefab = Load<GameObject>(path);
            Assert.That(prefab, Is.Not.Null, $"Missing {path}");
            GameObject instance = Object.Instantiate(prefab, position, Quaternion.identity);
            _spawned.Add(instance);
            return instance;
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
