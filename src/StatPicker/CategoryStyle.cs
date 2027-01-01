using System.IO;
using System.Linq;
using UnityEngine;

namespace StatPicker
{
    /// <summary>Order, color and pictures of the category cards.</summary>
    internal static class CategoryStyle
    {
        /// <summary>In display order, which is also the order of the icons in sprites.png. None stands for "All".</summary>
        public static readonly StatCategory[] Order =
        {
            StatCategory.None, StatCategory.Damage, StatCategory.Survival, StatCategory.FireRate, StatCategory.Ammo,
            StatCategory.Projectiles, StatCategory.Block, StatCategory.Mobility, StatCategory.Special
        };

        public static readonly Color[] Colors =
        {
            Hex(0xf4f1ea), Hex(0xff6b5e), Hex(0x4fd88a), Hex(0xffb02e), Hex(0xf0dc52),
            Hex(0x5cbcff), Hex(0x98a2ff), Hex(0x3fd9cb), Hex(0xe08dff)
        };

        public static readonly Color SaveColor = Hex(0xff8fc7);

        private const int IconSize = 128;
        private const int CardWidth = 360;
        private const int CardHeight = 540;

        public static Sprite[] Icons { get; private set; }

        public static Sprite SaveIcon { get; private set; }

        public static Sprite CardFill { get; private set; }

        public static Sprite CardBorder { get; private set; }

        public static void Load()
        {
            if (CardFill) { return; }

            var texture = new Texture2D(2, 2, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
            using (Stream stream = typeof(CategoryStyle).Assembly.GetManifestResourceStream("StatPicker.sprites.png"))
            using (var memory = new MemoryStream())
            {
                stream.CopyTo(memory);
                texture.LoadImage(memory.ToArray(), true);
            }

            Icons = Order.Select((_, i) => Cut(texture, i * IconSize, 0, IconSize, IconSize)).ToArray();
            SaveIcon = Cut(texture, 768, IconSize, IconSize, IconSize);
            CardBorder = Cut(texture, 370, IconSize, CardWidth, CardHeight);
            CardFill = Cut(texture, 0, IconSize, CardWidth, CardHeight);
        }

        // Coordinates start at the top left, as in the source picture. Unity counts from the bottom.
        private static Sprite Cut(Texture2D texture, int x, int top, int width, int height)
        {
            var sprite = Sprite.Create(texture, new Rect(x, texture.height - top - height, width, height), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
            sprite.hideFlags = HideFlags.HideAndDontSave;
            return sprite;
        }

        private static Color Hex(int rgb)
        {
            return new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);
        }
    }
}
