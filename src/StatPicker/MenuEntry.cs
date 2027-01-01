using System.Linq;
using UnityEngine;

namespace StatPicker
{
    /// <summary>What a card of the menu shows, and what it does.</summary>
    internal class MenuEntry
    {
        public string Label { get; private set; }

        public Sprite Icon { get; private set; }

        public Color Color { get; private set; }

        public int Cards { get; private set; }

        /// <summary>None for "All", and for the entry that saves.</summary>
        public StatCategory Category { get; private set; }

        /// <summary>Saves the build instead of drawing cards.</summary>
        public bool IsSave { get; private set; }

        public static MenuEntry Of(StatCategory category, int cards)
        {
            int style = System.Array.IndexOf(CategoryStyle.Order, category);
            return new MenuEntry
            {
                Label = Texts.Of(category),
                Icon = CategoryStyle.Icons[style],
                Color = CategoryStyle.Colors[style],
                Cards = cards,
                Category = category
            };
        }

        public static MenuEntry Save(Player player)
        {
            return new MenuEntry
            {
                Label = Texts.Save,
                Icon = CategoryStyle.SaveIcon,
                Color = CategoryStyle.SaveColor,
                Cards = player.data.currentCards.Count(card => card),
                IsSave = true
            };
        }
    }
}
