using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StatPicker
{
    /// <summary>Hand of category cards, plus one to save the build, used with the same controls as the cards, or with the mouse.</summary>
    internal class CategoryMenu : MonoBehaviour
    {
        private const float FadeTime = 0.15f;

        // Same threshold as the game's card selection.
        private const float StickThreshold = 0.7f;

        private static readonly Dictionary<int, StatCategory> LastChoices = new Dictionary<int, StatCategory>();
        private static readonly System.Random Random = new System.Random();
        private static CategoryMenu current;

        private readonly List<CategoryCard> cards = new List<CategoryCard>();
        private List<MenuEntry> entries;
        private CanvasGroup group;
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
            int CountOf(StatCategory entry) => entry == StatCategory.None ? allowed.Count : categories.Count(c => (c & entry) != 0);

            StatCategory[] shown = CategoryStyle.Order;
            if (Plugin.RandomStats.Value)
            {
                List<StatCategory> filled = shown.Where(e => e != StatCategory.None && CountOf(e) > 0).ToList();
                List<StatCategory> offer = DrawLogic.Offer(filled, Plugin.MinStats.Value, Plugin.MaxStats.Value, Random);
                Plugin.Log.LogInfo($"Stats offered to player {player.playerID}: {string.Join(", ", offer.Select(c => c.ToString()).ToArray())}");
                // "All" is always there, for a normal draw.
                shown = shown.Where(e => e == StatCategory.None || offer.Contains(e)).ToArray();
            }

            CategoryStyle.Load();
            entries = shown.Select(e => MenuEntry.Of(e, CountOf(e))).ToList();
            entries.Add(MenuEntry.Save(player));
            available = entries.Select(e => e.Cards > 0).ToArray();

            LastChoices.TryGetValue(player.playerID, out StatCategory last);
            selected = System.Array.IndexOf(shown, last);
            // The last choice may not be offered this time.
            if (selected < 0 || !available[selected]) { selected = 0; }

            group = gameObject.AddComponent<CanvasGroup>();
            Canvas canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 50;
            CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);

            Image shade = MenuParts.Picture(transform, null, Vector2.zero, new Vector2(4000f, 4000f));
            shade.color = new Color(0.07f, 0.063f, 0.11f, 0.55f);

            TMP_FontAsset font = CardFont(allowed);
            MenuParts.Text(transform, Texts.Title, new Vector2(0f, 350f), new Vector2(1400f, 100f), 72f, font);

            // Cards change their drawing order, so they get a parent of their own.
            var hand = new GameObject("Cards").AddComponent<RectTransform>();
            MenuParts.Place(hand, transform, Vector2.zero, Vector2.zero);
            for (int i = 0; i < entries.Count; i++)
            {
                cards.Add(CategoryCard.Create(hand, i, entries.Count, entries[i], font));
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
            if (!IsOpen)
            {
                group.alpha -= Time.unscaledDeltaTime / FadeTime;
                if (group.alpha <= 0f) { Destroy(gameObject); }
                return;
            }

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
                int hovered = IsUnderMouse(cards[selected]) ? selected : cards.FindIndex(IsUnderMouse);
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
            // Saving disables its own entry, which stays selected until the player moves.
            if (!available[selected]) { return; }

            if (entries[selected].IsSave)
            {
                Save();
                return;
            }
            LastChoices[player.playerID] = entries[selected].Category;
            Close(entries[selected].Category);
        }

        /// <summary>Does not use up the pick: the menu stays open.</summary>
        private void Save()
        {
            Loadout saved = LoadoutStore.Save(player);
            if (saved == null)
            {
                cards[selected].SetTexts(Texts.Save, Texts.NotSaved);
                return;
            }
            cards[selected].SetTexts(saved.Name, Texts.Saved);
            available[selected] = false;
        }

        private void Close(StatCategory result)
        {
            Choice = result;
            IsOpen = false;
            Cursor.visible = cursorWasVisible;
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
            for (int i = 0; i < cards.Count; i++) { cards[i].Select(i == selected); }
        }

        private bool IsUnderMouse(CategoryCard card)
        {
            return RectTransformUtility.RectangleContainsScreenPoint(card.Rect, lastMouse, null);
        }

        /// <summary>Font of the card names, or null if it cannot be found.</summary>
        private static TMP_FontAsset CardFont(List<CardInfo> allowed)
        {
            return allowed
                .Where(card => card.cardBase)
                .Select(card => card.cardBase.GetComponent<CardInfoDisplayer>())
                .Where(displayer => displayer && displayer.nameText)
                .Select(displayer => displayer.nameText.font)
                .FirstOrDefault();
        }
    }
}
