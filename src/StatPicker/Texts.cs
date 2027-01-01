namespace StatPicker
{
    internal static class Texts
    {
        public static string Title => French ? "Quelle stat veux-tu ?" : "Which stat do you want?";

        public static string All => French ? "Toutes" : "All";

        public static string Save => French ? "Sauver le loadout" : "Save loadout";

        public static string Saved => French ? "Sauvé !" : "Saved!";

        public static string NotSaved => French ? "Échec" : "Failed";

        private static bool French => Plugin.UseFrench.Value;

        public static string Of(StatCategory category)
        {
            switch (category)
            {
                case StatCategory.Damage: return French ? "Dégâts" : "Damage";
                case StatCategory.Survival: return French ? "PV et survie" : "Health";
                case StatCategory.FireRate: return French ? "Cadence" : "Attack speed";
                case StatCategory.Ammo: return French ? "Munitions" : "Ammo";
                case StatCategory.Projectiles: return French ? "Projectiles" : "Bullets";
                case StatCategory.Block: return French ? "Blocage" : "Block";
                case StatCategory.Mobility: return French ? "Mobilité" : "Mobility";
                case StatCategory.Special: return French ? "Effets spéciaux" : "Special effects";
                default: return All;
            }
        }
    }
}
