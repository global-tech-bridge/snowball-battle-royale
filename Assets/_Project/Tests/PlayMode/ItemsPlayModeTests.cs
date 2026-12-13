using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using SnowballBattleRoyale.Domain;
using SnowballBattleRoyale.Items;
using SnowballBattleRoyale.Player;
using SnowballBattleRoyale.UI;
using SnowballBattleRoyale.World;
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
    /// Phase 6 acceptance on the real Player prefab with synthetic input: E searches a cabin, F
    /// switches gear and the effect is immediate, and every item's effect is measurable (speed,
    /// damage, cold, digging, snow collection, flashlight, campfire).
    /// </summary>
    public sealed class ItemsPlayModeTests : InputTestFixture
    {
        private const string PlayerPrefabPath = "Assets/_Project/Prefabs/Player/Player.prefab";
        private const string CabinPrefabPath = "Assets/_Project/Prefabs/World/Cabin.prefab";
        private const string WorldPrefabsPath = "Assets/_Project/Configs/World/WorldPrefabsSO.asset";
        private const string CatalogPath = "Assets/_Project/Configs/Items/ItemCatalogSO.asset";
        private const float FrameTime = 1f / 60f;

        private readonly List<GameObject> _spawned = new List<GameObject>();

        private Keyboard _keyboard;
        private Mouse _mouse;
        private ItemCatalogSO _catalog;
        private GameObject _player;
        private PlayerMovement _movement;
        private InventorySystem _inventory;
        private PlayerItems _items;
        private InventoryHud _hud;

        private PlayerStats Stats => _movement.Stats;

        public override void Setup()
        {
            base.Setup();
            Time.captureDeltaTime = FrameTime;
            _spawned.Clear();
            Climate.Reset();
            GameLanguage.Current = Language.Japanese;

            _keyboard = InputSystem.AddDevice<Keyboard>();
            _mouse = InputSystem.AddDevice<Mouse>();
            _catalog = Load<ItemCatalogSO>(CatalogPath);
            Assert.That(_catalog, Is.Not.Null, $"Missing {CatalogPath}");

            var field = new GameObject("TestSnowfield");
            _spawned.Add(field);
            FlatTerrainSandbox sandbox = field.AddComponent<FlatTerrainSandbox>();
            sandbox.Configure(Load<WorldPrefabsSO>(WorldPrefabsPath), 60f);
            sandbox.Build();

            _player = Spawn(PlayerPrefabPath, new Vector3(0f, 0.05f, 0f));
            _movement = _player.GetComponent<PlayerMovement>();
            _inventory = _player.GetComponent<InventoryHolder>().Inventory;
            _items = _player.GetComponent<PlayerItems>();
            _hud = _player.GetComponent<InventoryHud>();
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

            foreach (Campfire fire in Object.FindObjectsByType<Campfire>(FindObjectsSortMode.None))
            {
                Object.DestroyImmediate(fire.gameObject);
            }

            foreach (MeltZone zone in new List<MeltZone>(MeltZone.All))
            {
                Object.DestroyImmediate(zone.gameObject);
            }

            Climate.Reset();
            GameLanguage.Current = Language.Japanese;
            Time.captureDeltaTime = 0f;
            base.TearDown();
        }

        // ---------- searching cabins ----------

        [UnityTest]
        public IEnumerator InsideACabin_APromptShowsAndEPicksEverythingUp()
        {
            LootContainer cabin = SpawnCabin(new Vector3(0f, 0f, 0f), ItemKind.Boots, ItemKind.Flashlight);
            Teleport(new Vector3(0f, 0.25f, 0f));
            yield return Frames(5);

            Assert.That(_hud.Prompt, Does.Contain("[E]").And.Contain("長靴"), "Standing in a stocked cabin should prompt.");
            Assert.That(Beacon(cabin).IsVisible, Is.True);

            yield return Click(_keyboard.eKey);
            yield return Frames(2);

            Assert.That(_inventory.HasKind(ItemKind.Boots), Is.True);
            Assert.That(_inventory.HasKind(ItemKind.Flashlight), Is.True);
            Assert.That(cabin.HasItems, Is.False);
            Assert.That(Beacon(cabin).IsVisible, Is.False, "An emptied cabin's beacon goes out.");
            Assert.That(_hud.Prompt, Is.Null);
            Assert.That(_hud.Message, Does.Contain("を手に入れた"));
        }

        [UnityTest]
        public IEnumerator FarFromACabin_ThereIsNoPromptAndENothing()
        {
            LootContainer cabin = SpawnCabin(new Vector3(0f, 0f, 12f), ItemKind.Boots);
            yield return Frames(5);

            Assert.That(_hud.Prompt, Is.Null);
            yield return Click(_keyboard.eKey);

            Assert.That(cabin.HasItems, Is.True);
        }

        [UnityTest]
        public IEnumerator WithAFullInventory_ItemsStayInTheCabin()
        {
            for (int i = 0; i < 8; i++)
            {
                _inventory.TryAdd(_catalog.Get(ItemKind.Wood));
            }

            LootContainer cabin = SpawnCabin(Vector3.zero, ItemKind.Boots);
            Teleport(new Vector3(0f, 0.25f, 0f));
            yield return Frames(5);

            yield return Click(_keyboard.eKey);

            Assert.That(cabin.HasItems, Is.True);
            Assert.That(Beacon(cabin).IsVisible, Is.True, "Something is still inside.");
            Assert.That(_hud.Message, Does.Contain("いっぱい"));
        }

        // ---------- selecting and switching gear ----------

        [UnityTest]
        public IEnumerator NumberKeys_SelectSlots()
        {
            yield return Frames(3);

            yield return Click(_keyboard.digit3Key);

            Assert.That(_inventory.SelectedIndex, Is.EqualTo(2));
        }

        [UnityTest]
        public IEnumerator F_SwitchesBootsOnAndOff_AndSpeedFollowsImmediately()
        {
            yield return Give(ItemKind.Boots);

            float bare = 0f;
            yield return MeasureWalkingSpeed(s => bare = s);

            yield return Click(_keyboard.fKey);
            Assert.That(_inventory.IsEquipped(ItemKind.Boots), Is.True);
            float booted = 0f;
            yield return MeasureWalkingSpeed(s => booted = s);

            yield return Click(_keyboard.fKey);
            Assert.That(_inventory.IsEquipped(ItemKind.Boots), Is.False);
            float off = 0f;
            yield return MeasureWalkingSpeed(s => off = s);

            Assert.That(bare, Is.EqualTo(8f).Within(0.2f));
            Assert.That(booted, Is.EqualTo(9.6f).Within(0.2f), "Boots: +20% speed.");
            Assert.That(off, Is.EqualTo(8f).Within(0.2f), "Taking them off undoes it at once.");
        }

        // ---------- each item's effect ----------

        [UnityTest]
        public IEnumerator BodyArmor_HalvesSnowballDamageAndSlowsYou()
        {
            yield return Give(ItemKind.BodyArmor);
            yield return Click(_keyboard.fKey);

            float speed = 0f;
            yield return MeasureWalkingSpeed(s => speed = s);

            var settings = _player.GetComponent<SnowballThrower>().Settings;
            float before = Stats.Health;
            var attacker = new GameObject("Attacker");
            _spawned.Add(attacker);
            Vector3 chest = _player.transform.position + Vector3.up;
            Snowball.Launch(settings, chest + (Vector3.forward * 10f), Vector3.back, attacker);
            yield return Frames(30);

            Assert.That(before - Stats.Health, Is.EqualTo(settings.Damage * 0.5f).Within(0.01f), "Body armour: -50% damage.");
            Assert.That(speed, Is.EqualTo(8f * 0.85f).Within(0.2f), "Body armour: -15% speed.");
        }

        [UnityTest]
        public IEnumerator ColdArmor_HalvesColdAndSlowsYouSlightly()
        {
            Climate.TemperatureCelsius = -17f;
            yield return Give(ItemKind.ColdArmor);

            float bare = 0f;
            yield return MeasureColdGain(g => bare = g);
            yield return Click(_keyboard.fKey);
            float worn = 0f;
            yield return MeasureColdGain(g => worn = g);
            float speed = 0f;
            yield return MeasureWalkingSpeed(s => speed = s);

            Assert.That(worn / bare, Is.EqualTo(0.5f).Within(0.03f), "Cold armour: -50% cold.");
            Assert.That(speed, Is.EqualTo(8f * 0.9f).Within(0.2f), "Cold armour: -10% speed.");
        }

        [UnityTest]
        public IEnumerator Boots_CutColdByTwentyPercent()
        {
            Climate.TemperatureCelsius = -17f;
            yield return Give(ItemKind.Boots);

            float bare = 0f;
            yield return MeasureColdGain(g => bare = g);
            yield return Click(_keyboard.fKey);
            float worn = 0f;
            yield return MeasureColdGain(g => worn = g);

            Assert.That(worn / bare, Is.EqualTo(0.8f).Within(0.03f));
        }

        [UnityTest]
        public IEnumerator Shovel_DigsTwiceAsDeep()
        {
            yield return Give(ItemKind.Shovel);
            yield return Click(_keyboard.fKey);
            yield return LookDown();

            var digger = _player.GetComponent<PlayerDigger>();
            Assume.That(digger.TryGetDigTarget(out RaycastHit target), Is.True);
            yield return Click(_mouse.rightButton);
            yield return Frames(3);

            float depth = TerrainDigSystem.Active.DepthAt(target.point);
            Assert.That(depth, Is.EqualTo(TerrainDigSystem.Active.Settings.Amount * 2f).Within(0.05f));
        }

        [UnityTest]
        public IEnumerator SnowballMaker_TriplesTheSnowballsFromDigging()
        {
            var carrier = _player.GetComponent<SnowballCarrier>();
            yield return Give(ItemKind.SnowballMaker);
            carrier.Pouch.TryConsume(carrier.Count);
            yield return LookDown();

            int plain = 0;
            yield return DigFor(0.6f, n => plain = n);

            // Fresh ground for a fair comparison.
            yield return TurnAround();
            carrier.Pouch.TryConsume(carrier.Count);
            yield return Click(_keyboard.fKey);
            int withMaker = 0;
            yield return DigFor(0.6f, n => withMaker = n);

            Assume.That(plain, Is.GreaterThan(0));
            Assert.That(withMaker, Is.GreaterThanOrEqualTo(plain * 2), $"plain {plain}, with maker {withMaker}");
        }

        [UnityTest]
        public IEnumerator Flashlight_LightsUpAndDrainsFourPercentASecond()
        {
            yield return Give(ItemKind.Flashlight);
            int slot = _inventory.FindKind(ItemKind.Flashlight);

            yield return Click(_keyboard.fKey);
            var flashlight = _player.GetComponent<Flashlight>();
            Assert.That(flashlight.IsOn, Is.True);
            Assert.That(BeamEnabled(), Is.True, "The beam should be lit.");

            yield return Seconds(2.5f);

            Assert.That(_inventory.Slots[slot].Charge * 100f, Is.EqualTo(90f).Within(1f));
        }

        [UnityTest]
        public IEnumerator Flashlight_MeltsTheGroundAndDrainsFaster()
        {
            yield return Give(ItemKind.Flashlight);
            int slot = _inventory.FindKind(ItemKind.Flashlight);
            yield return LookDown();

            yield return Click(_keyboard.fKey);
            yield return Seconds(2.5f);

            Assert.That(MeltZone.All, Has.Count.EqualTo(1), "Pointing at the ground melts it.");
            Assert.That(_inventory.Slots[slot].Charge * 100f, Is.EqualTo(85f).Within(1.5f), "Melting drains 6%/s.");
        }

        [UnityTest]
        public IEnumerator Flashlight_GoesOutWhenTheBatteryDies()
        {
            yield return Give(ItemKind.Flashlight);
            int slot = _inventory.FindKind(ItemKind.Flashlight);
            _inventory.SetCharge(slot, 0.04f);

            yield return Click(_keyboard.fKey);
            yield return Seconds(1.5f);

            Assert.That(_player.GetComponent<Flashlight>().IsOn, Is.False);
            Assert.That(_inventory.IsEquipped(ItemKind.Flashlight), Is.False);

            yield return Click(_keyboard.fKey);
            Assert.That(_inventory.IsEquipped(ItemKind.Flashlight), Is.False, "A dead flashlight will not switch back on.");
            Assert.That(_items.LastUse, Is.EqualTo(ItemUseResult.BatteryEmpty));
        }

        [UnityTest]
        public IEnumerator LighterAndWood_LightACampfireAndAreUsedUp()
        {
            yield return Give(ItemKind.Lighter);
            _inventory.TryAdd(_catalog.Get(ItemKind.Wood));

            yield return Click(_keyboard.fKey);
            yield return Frames(2);

            Campfire[] fires = Object.FindObjectsByType<Campfire>(FindObjectsSortMode.None);
            Assert.That(fires, Has.Length.EqualTo(1));
            Assert.That(fires[0].IsLit, Is.True);
            Assert.That(Vector3.Distance(fires[0].transform.position, _player.transform.position), Is.EqualTo(1.5f).Within(0.3f));
            Assert.That(_inventory.HasKind(ItemKind.Lighter), Is.False);
            Assert.That(_inventory.HasKind(ItemKind.Wood), Is.False);
        }

        [UnityTest]
        public IEnumerator LighterWithoutWood_LightsNothing()
        {
            yield return Give(ItemKind.Lighter);

            yield return Click(_keyboard.fKey);

            Assert.That(Object.FindObjectsByType<Campfire>(FindObjectsSortMode.None), Is.Empty);
            Assert.That(_inventory.HasKind(ItemKind.Lighter), Is.True);
            Assert.That(_hud.Message, Does.Contain("木材"));
        }

        // ---------- language ----------

        [UnityTest]
        public IEnumerator L_SwitchesItemNamesBetweenJapaneseAndEnglish()
        {
            yield return Frames(3);
            ItemSO boots = _catalog.Get(ItemKind.Boots);
            Assume.That(InventoryHud.NameOf(boots), Is.EqualTo("長靴"));

            yield return Click(_keyboard.lKey);
            Assert.That(InventoryHud.NameOf(boots), Is.EqualTo("Boots"));

            yield return Click(_keyboard.lKey);
            Assert.That(InventoryHud.NameOf(boots), Is.EqualTo("長靴"));
        }

        // ---------- helpers ----------

        /// <summary>Puts an item in the inventory and selects its slot with the number key.</summary>
        private IEnumerator Give(ItemKind kind)
        {
            yield return Frames(3);
            _inventory.TryAdd(_catalog.Get(kind));
            int slot = _inventory.FindKind(kind);
            Assume.That(slot, Is.GreaterThanOrEqualTo(0));
            yield return Click((KeyControl)_keyboard[(slot + 1).ToString()]);
            Assume.That(_inventory.SelectedIndex, Is.EqualTo(slot));
        }

        private LootContainer SpawnCabin(Vector3 position, params ItemKind[] contents)
        {
            LootContainer cabin = Spawn(CabinPrefabPath, position).GetComponent<LootContainer>();
            var items = new List<ItemSO>();
            foreach (ItemKind kind in contents)
            {
                items.Add(_catalog.Get(kind));
            }

            cabin.SetContents(items);
            return cabin;
        }

        /// <summary>Moves the player; a CharacterController ignores transform writes while enabled.</summary>
        private void Teleport(Vector3 position)
        {
            var controller = _player.GetComponent<CharacterController>();
            controller.enabled = false;
            _player.transform.position = position;
            controller.enabled = true;
            Physics.SyncTransforms();
        }

        private static CabinBeacon Beacon(LootContainer cabin) => cabin.GetComponentInChildren<CabinBeacon>(true);

        private bool BeamEnabled()
        {
            foreach (Light light in _player.GetComponentsInChildren<Light>(true))
            {
                if (light.type == LightType.Spot && light.enabled)
                {
                    return true;
                }
            }

            return false;
        }

        private IEnumerator MeasureWalkingSpeed(System.Action<float> done)
        {
            Press(_keyboard.wKey);
            yield return Seconds(0.5f);
            done(_movement.CurrentSpeed);
            Release(_keyboard.wKey);
            yield return Seconds(0.3f);
        }

        private IEnumerator MeasureColdGain(System.Action<float> done)
        {
            Stats.SetCold(0f);
            yield return null;
            float start = Stats.Cold;
            yield return Seconds(3f);
            done(Stats.Cold - start);
        }

        private IEnumerator DigFor(float seconds, System.Action<int> done)
        {
            var carrier = _player.GetComponent<SnowballCarrier>();
            int before = carrier.Count;
            Press(_mouse.rightButton);
            yield return Seconds(seconds);
            Release(_mouse.rightButton);
            yield return Frames(2);
            done(carrier.Count - before);
        }

        private IEnumerator LookDown()
        {
            yield return Frames(3);
            Set(_mouse.delta, new Vector2(0f, -380f));
            yield return Frames(3);
        }

        private IEnumerator TurnAround()
        {
            Set(_mouse.delta, new Vector2(180f / 0.12f, 0f));
            yield return Frames(3);
        }

        private IEnumerator Click(ButtonControl button)
        {
            Press(button);
            yield return null;
            Release(button);
            yield return null;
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
