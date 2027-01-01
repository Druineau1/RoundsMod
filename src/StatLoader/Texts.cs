namespace StatLoader
{
    internal static class Texts
    {
        public static string Title => French ? "Quelle stat veux-tu ?" : "Which stat do you want?";

        public static string All => French ? "Toutes" : "All";

        public static string LoadoutTitle => French ? "Quel loadout équiper ?" : "Which loadout do you equip?";

        public static string Loadouts => "Loadouts";

        public static string Equipped(int cards) => French ? $"Équipé : {cards}" : $"Equipped: {cards}";

        public static string Describe(Loadout loadout) => LoadoutDescription.Of(loadout.Stats, French);

        public static string Back => French ? "Retour" : "Back";

        public static string NextPage => French ? "Suite" : "More";

        public static string Save => French ? "Sauver le loadout" : "Save loadout";

        public static string Saved => French ? "Sauvé !" : "Saved!";

        public static string NotSaved => French ? "Échec" : "Failed";

        public static string ManageTitle => French ? "Choisis un loadout pour voir ses cartes" : "Choose a loadout to see its cards";

        public static string NoLoadout => French ? "Aucun loadout sauvegardé" : "No saved loadout";

        public static string CardsTitle(int cards) => French ? $"{cards} cartes, dans l'ordre où elles reviennent :" : $"{cards} cards, in the order they come back:";

        public static string MissingCard(string id) => French ? $"{id}\n\nIntrouvable, mod absent ?" : $"{id}\n\nNot found, missing mod?";

        public static string Delete => French ? "Supprimer" : "Delete";

        public static string ConfirmDelete(Loadout loadout) => French ? $"Supprimer {loadout.Name} ? Clique encore" : $"Delete {loadout.Name}? Click again";

        public static string NotDeleted => French ? "Échec, réessaie" : "Failed, try again";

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
