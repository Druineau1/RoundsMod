using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StatPicker
{
    /// <summary>One entry of the menu, drawn as a small card that lifts when selected.</summary>
    internal class CategoryCard : MonoBehaviour
    {
        private static readonly Color Dark = new Color(0.13f, 0.114f, 0.192f);
        private static readonly Color Ink = new Color(0.09f, 0.078f, 0.122f);

        private static readonly Vector2 Size = new Vector2(180f, 270f);
        private const float MaxSpacing = 195f;
        // Keeps the whole hand on screen, whatever the number of cards.
        private const float MaxWidth = 1700f;
        private const float Drop = 7.5f;
        private const float Tilt = 2.5f;
        private const float Lift = 51f;
        private const float SelectedScale = 1.16f;

        private const float AppearOffset = 700f;
        private const float AppearStagger = 0.03f;
        private const float Speed = 16f;

        private Image fill;
        private Image icon;
        private TextMeshProUGUI title;
        private TextMeshProUGUI count;
        private TMP_FontAsset font;
        private Color color;
        private float fromCenter;
        private float spacing;
        private float delay;
        private bool available;
        private bool selected;

        public RectTransform Rect { get; private set; }

        public static CategoryCard Create(Transform parent, int index, int total, MenuEntry entry, TMP_FontAsset font)
        {
            CategoryCard card = new GameObject(entry.Label).AddComponent<CategoryCard>();
            card.Build(parent, index, total, entry, font);
            return card;
        }

        private void Build(Transform parent, int index, int total, MenuEntry entry, TMP_FontAsset textFont)
        {
            font = textFont;
            color = entry.Color;
            available = entry.Cards > 0;
            fromCenter = index - (total - 1) / 2f;
            spacing = Mathf.Min(MaxSpacing, MaxWidth / Mathf.Max(1, total - 1));
            delay = index * AppearStagger;

            fill = MenuParts.Picture(transform, CategoryStyle.CardFill, Vector2.zero, Size);
            Rect = gameObject.GetComponent<RectTransform>();
            MenuParts.Place(Rect, parent, RestPosition() + Vector2.down * AppearOffset, Size);

            MenuParts.Picture(transform, CategoryStyle.CardBorder, Vector2.zero, Size).color = color;
            icon = MenuParts.Picture(transform, entry.Icon, new Vector2(0f, 62f), new Vector2(88f, 88f));
            title = MenuParts.Text(transform, entry.Label, new Vector2(0f, -38f), new Vector2(156f, 70f), 30f, font);
            count = MenuParts.Text(transform, entry.Cards.ToString(), new Vector2(0f, -98f), new Vector2(156f, 36f), 27f, font);

            gameObject.AddComponent<CanvasGroup>().alpha = available ? 1f : 0.35f;
            Select(false);
        }

        public void SetTexts(string newTitle, string newCount)
        {
            MenuParts.Write(title, newTitle, font);
            MenuParts.Write(count, newCount, font);
        }

        public void Select(bool value)
        {
            selected = value && available;
            fill.color = selected ? color : Dark;
            icon.color = selected ? Ink : color;
            title.color = selected ? Ink : Color.white;
            count.color = selected ? Ink : Color.white;
            // The selected card overlaps its neighbours.
            if (selected) { transform.SetAsLastSibling(); }
        }

        private void Update()
        {
            // Unscaled, because the game can slow time down between rounds.
            delay -= Time.unscaledDeltaTime;
            if (delay > 0f) { return; }

            float step = 1f - Mathf.Exp(-Speed * Time.unscaledDeltaTime);
            Vector2 position = RestPosition() + (selected ? Vector2.up * Lift : Vector2.zero);
            Quaternion rotation = Quaternion.Euler(0f, 0f, selected ? 0f : -fromCenter * Tilt);
            Vector3 scale = Vector3.one * (selected ? SelectedScale : 1f);

            Rect.anchoredPosition = Vector2.Lerp(Rect.anchoredPosition, position, step);
            Rect.localRotation = Quaternion.Slerp(Rect.localRotation, rotation, step);
            Rect.localScale = Vector3.Lerp(Rect.localScale, scale, step);
        }

        private Vector2 RestPosition()
        {
            return new Vector2(fromCenter * spacing, 20f - fromCenter * fromCenter * Drop);
        }
    }
}
