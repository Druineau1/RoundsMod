using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StatLoader
{
    /// <summary>Helpers to build the menu, in pixels of a 1920 x 1080 screen measured from its center.</summary>
    internal static class MenuParts
    {
        /// <summary>Adds the picture to the parent itself when it has none yet, else to a new child.</summary>
        public static Image Picture(Transform parent, Sprite sprite, Vector2 position, Vector2 size)
        {
            Image image;
            if (parent.GetComponent<Image>() || parent.GetComponent<Canvas>())
            {
                image = new GameObject("Picture").AddComponent<Image>();
                Place(image.rectTransform, parent, position, size);
            }
            else
            {
                image = parent.gameObject.AddComponent<Image>();
            }
            image.sprite = sprite;
            image.raycastTarget = false;
            return image;
        }

        public static TextMeshProUGUI Text(Transform parent, string content, Vector2 position, Vector2 size, float fontSize, TMP_FontAsset font)
        {
            TextMeshProUGUI text = new GameObject("Text").AddComponent<TextMeshProUGUI>();
            Place(text.rectTransform, parent, position, size);
            Write(text, content, font);
            text.color = Color.white;
            text.alignment = TextAlignmentOptions.Center;
            text.raycastTarget = false;
            text.enableAutoSizing = true;
            text.fontSizeMin = 14f;
            text.fontSizeMax = fontSize;
            return text;
        }

        public static void Write(TextMeshProUGUI text, string content, TMP_FontAsset font)
        {
            // The game's font may lack accented letters; the default one is used then.
            text.font = font && font.HasCharacters(content) ? font : TMP_Settings.defaultFontAsset;
            text.text = content;
        }

        public static void Place(RectTransform rect, Transform parent, Vector2 position, Vector2 size)
        {
            rect.SetParent(parent, false);
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
        }
    }
}
