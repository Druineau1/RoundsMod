using UnityEngine;

namespace StatLoader
{
    internal enum MenuAction
    {
        DrawCategory, ToggleLoadout, OpenLoadouts, Save, Back, NextPage
    }

    /// <summary>What a card of the menu shows, and what it does.</summary>
    internal class MenuEntry
    {
        public MenuAction Action { get; private set; }

        public string Label { get; private set; }

        /// <summary>Small text at the bottom, usually a number of cards.</summary>
        public string Detail { get; private set; }

        public Sprite Icon { get; private set; }

        public Color Color { get; private set; }

        public bool Available { get; private set; }

        /// <summary>Sentence shown under the hand while the entry is selected.</summary>
        public string Description { get; private set; } = "";

        /// <summary>For DrawCategory. None means "All".</summary>
        public StatCategory Category { get; private set; }

        /// <summary>For ToggleLoadout.</summary>
        public Loadout Loadout { get; private set; }

        public static MenuEntry Of(StatCategory category, int cards)
        {
            MenuEntry entry = Styled(MenuAction.DrawCategory, category, Texts.Of(category), cards.ToString(), cards > 0);
            entry.Category = category;
            return entry;
        }

        /// <param name="left">Cards not taken yet in this game.</param>
        /// <param name="drawable">False when none of them can be drawn right now.</param>
        /// <param name="equipped">Choosing it again removes it.</param>
        public static MenuEntry Of(Loadout loadout, int left, bool drawable, bool equipped)
        {
            string detail = equipped ? Texts.Equipped(left) : left.ToString();
            MenuEntry entry = Styled(MenuAction.ToggleLoadout, CategoryStyle.CategoryOf(loadout), loadout.Name, detail, drawable || equipped);
            entry.Loadout = loadout;
            entry.Description = Texts.Describe(loadout);
            return entry;
        }

        public static MenuEntry OpenLoadouts(int loadouts)
        {
            return Create(MenuAction.OpenLoadouts, Texts.Loadouts, loadouts.ToString(), CategoryStyle.LoadoutIcon, loadouts > 0);
        }

        /// <summary>Same, but shows the equipped loadout.</summary>
        public static MenuEntry OpenLoadouts(Loadout equipped, int left)
        {
            MenuEntry entry = Styled(MenuAction.OpenLoadouts, CategoryStyle.CategoryOf(equipped), equipped.Name, Texts.Equipped(left), true);
            entry.Description = Texts.Describe(equipped);
            return entry;
        }

        public static MenuEntry Save(int cards, bool alreadySaved)
        {
            return Create(MenuAction.Save, Texts.Save, cards.ToString(), CategoryStyle.SaveIcon, cards > 0 && !alreadySaved);
        }

        public static MenuEntry Back()
        {
            return Create(MenuAction.Back, Texts.Back, "", CategoryStyle.BackIcon, true);
        }

        public static MenuEntry NextPage(int page, int pages)
        {
            return Create(MenuAction.NextPage, Texts.NextPage, $"{page + 1}/{pages}", CategoryStyle.NextIcon, true);
        }

        private static MenuEntry Styled(MenuAction action, StatCategory style, string label, string detail, bool available)
        {
            int index = System.Array.IndexOf(CategoryStyle.Order, style);
            MenuEntry entry = Create(action, label, detail, CategoryStyle.Icons[index], available);
            entry.Color = CategoryStyle.Colors[index];
            return entry;
        }

        private static MenuEntry Create(MenuAction action, string label, string detail, Sprite icon, bool available)
        {
            return new MenuEntry { Action = action, Label = label, Detail = detail, Icon = icon, Color = CategoryStyle.LoadoutColor, Available = available };
        }
    }
}
