using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StatPicker
{
    /// <summary>Row of categories, used with the same controls as the cards, or with the mouse.</summary>
    internal class CategoryMenu : MonoBehaviour
    {
        // None stands for "All".
        private static readonly StatCategory[] Entries =
        {
            StatCategory.None, StatCategory.Damage, StatCategory.Survival, StatCategory.FireRate, StatCategory.Ammo,
            StatCategory.Projectiles, StatCategory.Block, StatCategory.Mobility, StatCategory.Special
        };

        private static readonly Color Idle = new Color(0.16f, 0.17f, 0.22f, 0.96f);
        private static readonly Color Selected = new Color(1f, 0.69f, 0.18f, 1f);
        private static readonly Color Empty = new Color(0.12f, 0.12f, 0.14f, 0.7f);

        private const float ButtonWidth = 194f;
        private const float ButtonHeight = 130f;
        private const float Gap = 12f;

        // Same threshold as the game's card selection.
        private const float StickThreshold = 0.7f;

        private static readonly Dictionary<int, StatCategory> LastChoices = new Dictionary<int, StatCategory>();
        private static CategoryMenu current;

        private readonly List<Image> buttons = new List<Image>();
        private readonly List<TextMeshProUGUI> labels = new List<TextMeshProUGUI>();
        private bool[] available;
        private CardChoice choice;
        private Player player;
        private int pickerId;
        private int selected;
        private int lastDirection;
        private Vector3 lastMouse;
        private bool cursorWasVisible;

        public bool IsOpen { get; private set; }

        /// <summary>None when the draw must not be filtered.</summary>
        public StatCategory Choice { get; private set; }

        public static CategoryMenu Open(CardChoice choice, Player player, List<CardInfo> allowed)
        {
            if (current) { Destroy(current.gameObject); }

            current = new GameObject("StatPicker Menu").AddComponent<CategoryMenu>();
            current.Build(choice, player, allowed);
            return current;
        }

        private void Build(CardChoice cardChoice, Player picker, List<CardInfo> allowed)
        {
            choice = cardChoice;
            player = picker;
            pickerId = cardChoice.pickrID;

            List<StatCategory> categories = allowed.Select(CardClassifier.Classify).ToList();
            int[] counts = Entries.Select(e => e == StatCategory.None ? allowed.Count : categories.Count(c => (c & e) != 0)).ToArray();
            available = counts.Select(c => c > 0).ToArray();

            LastChoices.TryGetValue(player.playerID, out StatCategory last);
            selected = System.Array.IndexOf(Entries, last);
            if (!available[selected]) { selected = 0; }

            Canvas canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 50;
            CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);

            AddText(transform, Texts.Title, new Vector2(0f, 130f), new Vector2(1200f, 80f), 52f);

            float firstX = -(Entries.Length - 1) * (ButtonWidth + Gap) / 2f;
            for (int i = 0; i < Entries.Length; i++)
            {
                Image button = new GameObject(Entries[i].ToString()).AddComponent<Image>();
                Place(button.rectTransform, transform, new Vector2(firstX + i * (ButtonWidth + Gap), 0f), new Vector2(ButtonWidth, ButtonHeight));
                buttons.Add(button);
                labels.Add(AddText(button.transform, $"{Texts.Of(Entries[i])}\n({counts[i]})", Vector2.zero, new Vector2(ButtonWidth - 16f, ButtonHeight - 16f), 30f));
            }

            lastDirection = ReadDirection();
            lastMouse = Input.mousePosition;
            cursorWasVisible = Cursor.visible;
            Cursor.visible = true;
            IsOpen = true;
            Refresh();
        }

        private void Update()
        {
            if (!IsOpen) { return; }

            // The game can end, or the player leave, while the menu is open.
            if (!choice || !player || !choice.IsPicking || choice.pickrID != pickerId)
            {
                Close(StatCategory.None);
                return;
            }
            if (EscapeMenuHandler.isEscMenu || DevConsole.isTyping) { return; }

            int direction = ReadDirection();
            if (direction != lastDirection && direction != 0)
            {
                selected = DrawLogic.Move(selected, direction, available);
                Refresh();
            }
            lastDirection = direction;

            bool clicked = Input.GetMouseButtonDown(0);
            if (clicked || Input.mousePosition != lastMouse)
            {
                lastMouse = Input.mousePosition;
                int hovered = buttons.FindIndex(b => RectTransformUtility.RectangleContainsScreenPoint(b.rectTransform, lastMouse, null));
                if (hovered >= 0 && available[hovered])
                {
                    selected = hovered;
                    Refresh();
                    if (clicked)
                    {
                        Confirm();
                        return;
                    }
                }
            }

            if (Controls().Any(a => a.Jump.WasPressed)) { Confirm(); }
        }

        private void Confirm()
        {
            LastChoices[player.playerID] = Entries[selected];
            Close(Entries[selected]);
        }

        private void Close(StatCategory result)
        {
            Choice = result;
            IsOpen = false;
            Cursor.visible = cursorWasVisible;
            GetComponent<Canvas>().enabled = false;
            // Kept for a moment so that the waiting draw can read the choice.
            Destroy(gameObject, 1f);
        }

        private void OnDestroy()
        {
            if (IsOpen) { Cursor.visible = cursorWasVisible; }
        }

        private IEnumerable<PlayerActions> Controls()
        {
            bool byTeam = (PickerType)AccessTools.Field(typeof(CardChoice), "pickerType").GetValue(choice) == PickerType.Team;
            PlayerActions[] actions = byTeam
                ? PlayerManager.instance.GetActionsFromTeam(pickerId)
                : PlayerManager.instance.GetActionsFromPlayer(pickerId);
            return actions.Where(a => a != null);
        }

        private int ReadDirection()
        {
            foreach (PlayerActions actions in Controls())
            {
                if (actions.Right.Value > StickThreshold) { return 1; }
                if (actions.Left.Value > StickThreshold) { return -1; }
            }
            return 0;
        }

        private void Refresh()
        {
            for (int i = 0; i < buttons.Count; i++)
            {
                buttons[i].color = i == selected ? Selected : available[i] ? Idle : Empty;
                labels[i].color = i == selected ? Color.black : available[i] ? Color.white : Color.gray;
                buttons[i].transform.localScale = Vector3.one * (i == selected ? 1.06f : 1f);
            }
        }

        private static TextMeshProUGUI AddText(Transform parent, string content, Vector2 position, Vector2 size, float fontSize)
        {
            TextMeshProUGUI text = new GameObject("Text").AddComponent<TextMeshProUGUI>();
            Place(text.rectTransform, parent, position, size);
            text.text = content;
            text.alignment = TextAlignmentOptions.Center;
            text.enableAutoSizing = true;
            text.fontSizeMin = 14f;
            text.fontSizeMax = fontSize;
            return text;
        }

        private static void Place(RectTransform rect, Transform parent, Vector2 position, Vector2 size)
        {
            rect.SetParent(parent, false);
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
        }
    }
}
