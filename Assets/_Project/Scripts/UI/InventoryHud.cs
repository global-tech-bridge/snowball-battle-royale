using System.Collections.Generic;
using System.Linq;
using SnowballBattleRoyale.Domain;
using SnowballBattleRoyale.Items;
using SnowballBattleRoyale.Player;
using UnityEngine;

namespace SnowballBattleRoyale.UI
{
    /// <summary>
    /// Placeholder inventory HUD (IMGUI, replaced by UI Toolkit in Phase 10): the 8 slots with item
    /// name, stack count, an equipped check mark and the selected slot; the flashlight battery; the
    /// "search cabin" prompt and pickup / use messages. Text follows <see cref="GameLanguage"/>.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class InventoryHud : MonoBehaviour
    {
        private const float SlotSize = 64f;
        private const float SlotGap = 6f;
        private const float MessageSeconds = 2f;

        [SerializeField]
        private InventoryHolder _holder;

        [SerializeField]
        private PlayerInteractor _interactor;

        [SerializeField]
        private PlayerItems _items;

        private GUIStyle _nameStyle;
        private GUIStyle _countStyle;
        private GUIStyle _messageStyle;

        /// <summary>The cabin prompt currently shown, or null.</summary>
        public string Prompt { get; private set; }

        /// <summary>The pickup / use message currently shown, or null.</summary>
        public string Message { get; private set; }

        private static Language Lang => GameLanguage.Current;

        private void Awake()
        {
            if (_holder == null)
            {
                _holder = GetComponentInParent<InventoryHolder>();
            }

            if (_interactor == null)
            {
                _interactor = GetComponentInParent<PlayerInteractor>();
            }

            if (_items == null)
            {
                _items = GetComponentInParent<PlayerItems>();
            }
        }

        private void Update()
        {
            Prompt = BuildPrompt();
            Message = BuildMessage();
        }

        /// <summary>Localized display name for an item, as the slots show it.</summary>
        public static string NameOf(IItemDefinition item) => item?.DisplayName(Lang);

        private string BuildPrompt()
        {
            if (_interactor == null || _interactor.Target == null)
            {
                return null;
            }

            string names = string.Join(Text("・", ", "), _interactor.Target.Contents.Select(NameOf));
            return Text($"[E] 小屋を調べる（{names}）", $"[E] Search cabin ({names})");
        }

        private string BuildMessage()
        {
            float now = Time.time;
            string pickup = null;
            float pickupTime = float.NegativeInfinity;

            if (_interactor != null && now - _interactor.LastSearchTime < MessageSeconds)
            {
                pickupTime = _interactor.LastSearchTime;
                IReadOnlyList<ItemSO> taken = _interactor.LastTaken;
                pickup = taken.Count == 0
                    ? Text("持ち物がいっぱいです", "Inventory full")
                    : Text($"{string.Join("・", taken.Select(NameOf))} を手に入れた", $"Picked up {string.Join(", ", taken.Select(NameOf))}");
            }

            string use = null;
            float useTime = float.NegativeInfinity;
            if (_items != null && now - _items.LastUseTime < MessageSeconds)
            {
                useTime = _items.LastUseTime;
                use = _items.LastUse switch
                {
                    ItemUseResult.CampfireLit => Text("焚き火をつけた", "Campfire lit"),
                    ItemUseResult.NeedLighterAndWood => Text("焚き火にはライターと木材が必要です", "Need a lighter and wood"),
                    ItemUseResult.NoRoomForFire => Text("ここには焚き火を置けません", "No room for a fire here"),
                    ItemUseResult.BatteryEmpty => Text("電池が切れています", "Battery is empty"),
                    _ => null,
                };
            }

            // Show whichever happened last.
            return useTime > pickupTime ? use ?? pickup : pickup ?? use;
        }

        private void OnGUI()
        {
            if (_holder == null)
            {
                return;
            }

            EnsureStyles();
            InventorySystem inventory = _holder.Inventory;
            int count = inventory.Slots.Count;
            float width = (count * SlotSize) + ((count - 1) * SlotGap);
            float x0 = (Screen.width - width) * 0.5f;
            float y0 = Screen.height - SlotSize - 24f;

            for (int i = 0; i < count; i++)
            {
                DrawSlot(new Rect(x0 + (i * (SlotSize + SlotGap)), y0, SlotSize, SlotSize), i, inventory);
            }

            if (Prompt != null)
            {
                GUI.Label(new Rect((Screen.width * 0.5f) - 300f, y0 - 70f, 600f, 26f), Prompt, _messageStyle);
            }

            if (Message != null)
            {
                GUI.Label(new Rect((Screen.width * 0.5f) - 300f, y0 - 40f, 600f, 26f), Message, _messageStyle);
            }
        }

        private void DrawSlot(Rect rect, int index, InventorySystem inventory)
        {
            InventorySlot slot = inventory.Slots[index];
            bool selected = index == inventory.SelectedIndex;

            Fill(rect, selected ? new Color(1f, 0.85f, 0.3f, 0.9f) : new Color(1f, 1f, 1f, 0.25f));
            Rect inner = new Rect(rect.x + 2f, rect.y + 2f, rect.width - 4f, rect.height - 4f);
            Fill(inner, new Color(0f, 0f, 0f, 0.6f));

            GUI.Label(new Rect(rect.x + 4f, rect.y + 2f, 12f, 14f), (index + 1).ToString(), _countStyle);

            if (slot.IsEmpty)
            {
                return;
            }

            var item = slot.Item as ItemSO;
            Fill(new Rect(inner.x + 18f, inner.y + 6f, inner.width - 36f, 14f), item != null ? item.IconColor : Color.white);
            GUI.Label(new Rect(inner.x + 1f, inner.y + 22f, inner.width - 2f, 30f), NameOf(slot.Item), _nameStyle);

            if (slot.Count > 1)
            {
                GUI.Label(new Rect(rect.xMax - 26f, rect.yMax - 18f, 24f, 16f), slot.Count.ToString(), _countStyle);
            }

            if (slot.IsEquipped)
            {
                Color previous = GUI.color;
                GUI.color = new Color(0.4f, 1f, 0.45f);
                GUI.Label(new Rect(rect.xMax - 18f, rect.y + 1f, 18f, 18f), "✓", _countStyle);
                GUI.color = previous;
            }

            if (slot.Item.Kind == ItemKind.Flashlight)
            {
                // Battery bar along the bottom edge.
                Rect bar = new Rect(rect.x + 4f, rect.yMax + 3f, rect.width - 8f, 4f);
                Fill(bar, new Color(0f, 0f, 0f, 0.6f));
                Fill(new Rect(bar.x, bar.y, bar.width * slot.Charge, bar.height), slot.Charge > 0.2f ? new Color(1f, 0.9f, 0.4f) : new Color(1f, 0.35f, 0.3f));
            }
        }

        private static string Text(string japanese, string english) => Lang == Language.Japanese ? japanese : english;

        private static void Fill(Rect rect, Color color)
        {
            Color previous = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = previous;
        }

        private void EnsureStyles()
        {
            _nameStyle ??= new GUIStyle(GUI.skin.label)
            {
                fontSize = 10,
                alignment = TextAnchor.UpperCenter,
                wordWrap = true,
                normal = { textColor = Color.white },
            };

            _countStyle ??= new GUIStyle(GUI.skin.label)
            {
                fontSize = 12,
                fontStyle = FontStyle.Bold,
                normal = { textColor = Color.white },
            };

            _messageStyle ??= new GUIStyle(GUI.skin.label)
            {
                fontSize = 16,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = Color.white },
            };
        }
    }
}
