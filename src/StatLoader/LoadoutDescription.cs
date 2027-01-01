using System.Collections.Generic;
using System.Linq;

namespace StatLoader
{
    /// <summary>One sentence that sums up a loadout, from its strongest stats.</summary>
    public static class LoadoutDescription
    {
        // English, then French. Each one must read well anywhere in a list.
        private static readonly Dictionary<LoadoutStat, string[]> Phrases = new Dictionary<LoadoutStat, string[]>
        {
            { LoadoutStat.Damage, new[] { "heavy damage", "de gros dégâts" } },
            { LoadoutStat.Health, new[] { "lots of health", "beaucoup de PV" } },
            { LoadoutStat.AttackSpeed, new[] { "fast attacks", "une cadence élevée" } },
            { LoadoutStat.Ammo, new[] { "a big magazine", "un gros chargeur" } },
            { LoadoutStat.Reload, new[] { "quick reloads", "un rechargement rapide" } },
            { LoadoutStat.Bullets, new[] { "many bullets at once", "plein de balles à la fois" } },
            { LoadoutStat.Bounces, new[] { "bouncing bullets", "des balles qui rebondissent" } },
            { LoadoutStat.BulletSpeed, new[] { "fast bullets", "des balles rapides" } },
            { LoadoutStat.Block, new[] { "frequent blocks", "un blocage plus fréquent" } },
            { LoadoutStat.MoveSpeed, new[] { "fast movement", "des déplacements rapides" } },
            { LoadoutStat.Jump, new[] { "high jumps", "de grands sauts" } },
            { LoadoutStat.LifeSteal, new[] { "life steal", "du vol de vie" } },
            { LoadoutStat.Regeneration, new[] { "health regeneration", "de la régénération" } }
        };

        public static string Of(IReadOnlyList<LoadoutStat> stats, bool french)
        {
            if (stats.Count == 0) { return french ? "Des effets spéciaux, sans stat dominante." : "Special effects, with no leading stat."; }

            List<string> phrases = stats.Select(stat => Phrases[stat][french ? 1 : 0]).ToList();
            string last = phrases[phrases.Count - 1];
            string text = phrases.Count == 1
                ? last
                : string.Join(", ", phrases.Take(phrases.Count - 1)) + (french ? " et " : " and ") + last;
            return char.ToUpperInvariant(text[0]) + text.Substring(1) + ".";
        }
    }
}
