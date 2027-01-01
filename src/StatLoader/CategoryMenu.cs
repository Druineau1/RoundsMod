using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StatLoader
{
    /// <summary>Hand of small cards to choose a category and equip a loadout, used with the same controls as the cards, or with the mouse.</summary>
    internal class CategoryMenu : MonoBehaviour
    {
        private const float FadeTime = 0.15f;

        // Same threshold as the game's card selection.
        private const float StickThreshold = 0.7f;

        private const int LoadoutsPerPage = 8;

        private static readonly Dictionary<int, StatCategory> LastChoices = new Dictionary<int, StatCategory>();
        private static readonly System.Random Random = new System.Random();
        private static CategoryMenu current;

        private readonly List<CategoryCard> cards = new List<CategoryCard>();
        private List<MenuEntry> entries;
        private List<MenuEntry> firstHand;
        private List<Loadout> loadouts;
        private List<CardInfo> allowed;
        private RectTransform hand;
        private TextMeshProUGUI title;
        private TextMeshProUGUI description;
        private TMP_FontAsset font;
        private int page;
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

        /// <summary>None when the draw must not be filtered by category.</summary>
        public StatCategory Choice { get; private set; }

        public static CategoryMenu Open(CardChoice choice, Player player, List<CardInfo> allowed)
        {
            if (current) { Destroy(current.gameObject); }

            current = new GameObject("StatLoader Menu").AddComponent<CategoryMenu>();
            current.Build(choice, player, allowed);
            return current;
        }

        private void Build(CardChoice cardChoice, Player picker, List<CardInfo> allowedCards)
        {
            choice = cardChoice;
            player = picker;
            allowed = allowedCards;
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
            firstHand = shown.Select(e => MenuEntry.Of(e, CountOf(e))).ToList();
            if (Plugin.Loadouts.Value)
            {
                firstHand.Add(LoadoutsEntry());
                firstHand.Add(MenuEntry.Save(LoadoutStore.CardsOf(player).Count, false));
            }

            group = gameObject.AddComponent<CanvasGroup>();
            Canvas canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 50;
            CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);

            Image shade = MenuParts.Picture(transform, null, Vector2.zero, new Vector2(4000f, 4000f));
            shade.color = new Color(0.07f, 0.063f, 0.11f, 0.55f);

            font = CardFont(allowed);
            title = MenuParts.Text(transform, Texts.Title, new Vector2(0f, 350f), new Vector2(1400f, 100f), 72f, font);
            description = MenuParts.Text(transform, "", new Vector2(0f, -360f), new Vector2(1400f, 80f), 42f, font);

            // Cards change their drawing order, so they get a parent of their own.
            hand = new GameObject("Cards").AddComponent<RectTransform>();
            MenuParts.Place(hand, transform, Vector2.zero, Vector2.zero);

            lastDirection = ReadDirection();
            lastMouse = Input.mousePosition;
            cursorWasVisible = Cursor.visible;
            Cursor.visible = true;
            IsOpen = true;

            ShowFirstHand();
        }

        /// <summary>Selects the last stat chosen, if it is offered this time.</summary>
        private void ShowFirstHand()
        {
            LastChoices.TryGetValue(player.playerID, out StatCategory last);
            ShowFirstHand(MenuAction.DrawCategory, last);
        }

        private MenuEntry LoadoutsEntry()
        {
            Loadout equipped = LoadoutDraws.EquippedBy(player);
            return equipped == null
                ? MenuEntry.OpenLoadouts(LoadoutStore.All().Count)
                : MenuEntry.OpenLoadouts(equipped, LoadoutDraws.Left(player, equipped).Count);
        }

        private void ShowFirstHand(MenuAction action, StatCategory category)
        {
            Show(Texts.Title, firstHand, firstHand.FindIndex(e => e.Action == action && e.Category == category));
        }

        private void ShowLoadouts()
        {
            int pages = (loadouts.Count + LoadoutsPerPage - 1) / LoadoutsPerPage;
            var shown = new List<MenuEntry> { MenuEntry.Back() };
            foreach (Loadout loadout in loadouts.Skip(page * LoadoutsPerPage).Take(LoadoutsPerPage))
            {
                List<string> left = LoadoutDraws.Left(player, loadout);
                shown.Add(MenuEntry.Of(loadout, left.Count, CardFilter.Drawable(allowed, left).Count > 0, LoadoutDraws.IsEquipped(player, loadout)));
            }
            if (pages > 1) { shown.Add(MenuEntry.NextPage(page, pages)); }

            Show(Texts.LoadoutTitle, shown, shown.FindIndex(e => e.Loadout != null && e.Available));
        }

        /// <param name="preferred">Entry to select, if it can be.</param>
        private void Show(string question, List<MenuEntry> newEntries, int preferred)
        {
            foreach (CategoryCard card in cards) { Destroy(card.gameObject); }
            cards.Clear();

            entries = newEntries;
            available = entries.Select(e => e.Available).ToArray();
            selected = preferred >= 0 && available[preferred] ? preferred : 0;
            MenuParts.Write(title, question, font);
            for (int i = 0; i < entries.Count; i++)
            {
                cards.Add(CategoryCard.Create(hand, i, entries.Count, entries[i], font));
            }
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

            MenuEntry entry = entries[selected];
            switch (entry.Action)
            {
                case MenuAction.DrawCategory:
                    LastChoices[player.playerID] = entry.Category;
                    Close(entry.Category);
                    break;
                case MenuAction.ToggleLoadout:
                    LoadoutDraws.Toggle(player, entry.Loadout);
                    firstHand[firstHand.FindIndex(e => e.Action == MenuAction.OpenLoadouts)] = LoadoutsEntry();
                    ShowFirstHand();
                    break;
                case MenuAction.OpenLoadouts:
                    loadouts = LoadoutStore.All();
                    page = 0;
                    ShowLoadouts();
                    break;
                case MenuAction.Save:
                    Save();
                    break;
                case MenuAction.Back:
                    ShowFirstHand(MenuAction.OpenLoadouts, StatCategory.None);
                    break;
                case MenuAction.NextPage:
                    page = (page + 1) * LoadoutsPerPage < loadouts.Count ? page + 1 : 0;
                    ShowLoadouts();
                    break;
            }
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

            // Coming back to this hand must not allow a second save.
            firstHand[selected] = MenuEntry.Save(saved.Cards.Count, true);
            // The list may have been empty, so its card is drawn again.
            int list = firstHand.FindIndex(e => e.Action == MenuAction.OpenLoadouts);
            firstHand[list] = LoadoutsEntry();
            available[list] = firstHand[list].Available;
            Destroy(cards[list].gameObject);
            cards[list] = CategoryCard.Create(hand, list, firstHand.Count, firstHand[list], font);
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
            MenuParts.Write(description, entries[selected].Description, font);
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
