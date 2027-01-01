using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using UnboundLib;
using UnboundLib.Utils;
using UnboundLib.Utils.UI;
using UnityEngine;
using UnityEngine.UI;

namespace StatLoader
{
    /// <summary>Grid of real cards for an options page, drawn like those of the "Toggle Cards" menu.</summary>
    internal static class CardGrid
    {
        private const int Columns = 5;

        // In the units of the options page, which shows about 1580 x 800.
        private static readonly Vector2 Cell = new Vector2(290f, 440f);
        private static readonly Vector2 Gap = new Vector2(20f, 20f);

        // A card is 11 x 15 units, plus its name above.
        private const float CardScale = 23f;
        private const float NumberHeight = 32f;

        // Private in UnboundLib, hence the fallback to text if it ever changes.
        private static readonly MethodInfo DrawCard =
            AccessTools.Method(typeof(ToggleCardsMenuHandler), "SetupCardVisuals", new[] { typeof(CardInfo), typeof(GameObject) });

        /// <summary>Creates the grid, and fills it once the page is open.</summary>
        public static GameObject Create(GameObject page, IReadOnlyList<string> cardIds)
        {
            var grid = new GameObject("Loadout Cards").AddComponent<RectTransform>();
            grid.SetParent(page.transform.Find("Group/Grid/Scroll View/Viewport/Content"), false);

            GridLayoutGroup layout = grid.gameObject.AddComponent<GridLayoutGroup>();
            layout.cellSize = Cell;
            layout.spacing = Gap;
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            layout.constraintCount = Columns;

            Unbound.Instance.StartCoroutine(Fill(grid, cardIds));
            return grid.gameObject;
        }

        private static IEnumerator Fill(RectTransform grid, IReadOnlyList<string> cardIds)
        {
            // Cards build themselves when they wake up, which needs a visible page.
            yield return null;
            if (!grid || !grid.gameObject.activeInHierarchy) { yield break; }

            var known = new Dictionary<string, CardInfo>();
            foreach (Card card in CardManager.cards.Values.Where(c => c != null && c.cardInfo)) { known[CardClassifier.CardId(card.cardInfo)] = card.cardInfo; }

            for (int i = 0; i < cardIds.Count; i++)
            {
                known.TryGetValue(cardIds[i], out CardInfo card);
                AddCell(grid, i + 1, cardIds[i], card);
            }

            // The cards finish building themselves during their first frame.
            yield return null;
            if (!grid) { yield break; }

            foreach (CurveAnimation animation in grid.GetComponentsInChildren<CurveAnimation>())
            {
                // Parts of a card stay hidden until this plays. The game may be paused, and a whole grid would be loud.
                animation.useTimeScale = false;
                animation.soundPlay = new SoundImplementation.SoundAnimationPlay[0];
                animation.PlayIn();
            }
        }

        private static void AddCell(RectTransform grid, int number, string id, CardInfo card)
        {
            var cell = new GameObject(id).AddComponent<RectTransform>();
            cell.SetParent(grid, false);
            MenuParts.Text(cell, number.ToString(), new Vector2(0f, (NumberHeight - Cell.y) / 2f), new Vector2(Cell.x, NumberHeight), 26f, null);

            if (!card)
            {
                AddText(cell, Texts.MissingCard(id));
                return;
            }

            int before = cell.childCount;
            try
            {
                DrawCard.Invoke(null, new object[] { card, cell.gameObject });
                Transform drawn = cell.GetChild(before);
                drawn.localScale = Vector3.one * CardScale;
                // Leaves room for the name above and the number below.
                drawn.localPosition = new Vector3(0f, -5f, 0f);
            }
            catch (Exception e)
            {
                Plugin.Log.LogError($"Card {id} shown as text: {e}");
                // Whatever was drawn before the failure would show behind the text.
                for (int i = before; i < cell.childCount; i++) { UnityEngine.Object.Destroy(cell.GetChild(i).gameObject); }
                AddText(cell, Describe(card));
            }
        }

        private static void AddText(RectTransform cell, string text)
        {
            var background = new GameObject("Background").AddComponent<Image>();
            background.color = new Color(0.16f, 0.16f, 0.16f);
            background.raycastTarget = false;
            MenuParts.Place(background.rectTransform, cell, new Vector2(0f, -5f), new Vector2(11f, 15f) * CardScale);
            MenuParts.Text(background.transform, text, Vector2.zero, new Vector2(10f, 14f) * CardScale, 30f, null);
        }

        private static string Describe(CardInfo card)
        {
            IEnumerable<string> stats = (card.cardStats ?? new CardInfoStat[0]).Where(s => s != null).Select(s => $"{s.amount} {s.stat}");
            return card.cardName.ToUpper() + "\n\n" + string.Join("\n", stats);
        }
    }
}
