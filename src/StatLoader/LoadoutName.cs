using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace StatLoader
{
    /// <summary>Stats that can name a loadout. On a tie, the first one wins.</summary>
    public enum LoadoutStat
    {
        Damage, Health, AttackSpeed, Ammo, Reload, Bullets, Bounces, BulletSpeed, Block, MoveSpeed, Jump, LifeSteal, Regeneration
    }

    /// <summary>Turns the strongest stats of a build into one made-up word, such as "Dravoxum".</summary>
    public static class LoadoutName
    {
        private const int StatCount = 3;
        private const double Tolerance = 0.001;
        private const string NoStat = "Nox";

        // Each stat has a syllable for the start, the middle and the end of the word.
        private static readonly Dictionary<LoadoutStat, string[]> Syllables = new Dictionary<LoadoutStat, string[]>
        {
            { LoadoutStat.Damage, new[] { "Dra", "rak", "or" } },
            { LoadoutStat.Health, new[] { "Go", "gon", "um" } },
            { LoadoutStat.AttackSpeed, new[] { "Vi", "vox", "ix" } },
            { LoadoutStat.Ammo, new[] { "Ma", "mag", "en" } },
            { LoadoutStat.Reload, new[] { "Ke", "kel", "ek" } },
            { LoadoutStat.Bullets, new[] { "Tho", "tor", "os" } },
            { LoadoutStat.Bounces, new[] { "Zi", "zig", "iz" } },
            { LoadoutStat.BulletSpeed, new[] { "Fy", "far", "yn" } },
            { LoadoutStat.Block, new[] { "Ba", "bas", "ard" } },
            { LoadoutStat.MoveSpeed, new[] { "Ve", "vel", "el" } },
            { LoadoutStat.Jump, new[] { "Lu", "lun", "ul" } },
            { LoadoutStat.LifeSteal, new[] { "Sa", "san", "ir" } },
            { LoadoutStat.Regeneration, new[] { "Ny", "nym", "ia" } }
        };

        /// <summary>The most improved stats, strongest first. Stats that did not improve are left out.</summary>
        /// <param name="gains">Each stat compared to a player without cards: 2 means twice as good.</param>
        public static List<LoadoutStat> Strongest(IDictionary<LoadoutStat, double> gains)
        {
            return gains
                .Where(g => g.Value > 1 + Tolerance)
                .OrderByDescending(g => g.Value)
                .ThenBy(g => g.Key)
                .Take(StatCount)
                .Select(g => g.Key)
                .ToList();
        }

        public static string Of(IReadOnlyList<LoadoutStat> stats)
        {
            if (stats.Count == 0) { return NoStat; }
            if (stats.Count == 1) { return Syllables[stats[0]][0] + "x"; }
            return string.Concat(stats.Take(StatCount).Select((stat, position) => Syllables[stat][position]));
        }

        /// <summary>Adds a Roman numeral when the name is already used: "Dravoxum II".</summary>
        public static string Unique(string name, Func<string, bool> isTaken)
        {
            string candidate = name;
            for (int number = 2; isTaken(candidate); number++) { candidate = $"{name} {Roman(number)}"; }
            return candidate;
        }

        private static string Roman(int number)
        {
            int[] values = { 100, 90, 50, 40, 10, 9, 5, 4, 1 };
            string[] symbols = { "C", "XC", "L", "XL", "X", "IX", "V", "IV", "I" };
            var text = new StringBuilder();
            for (int i = 0; i < values.Length; i++)
            {
                for (; number >= values[i]; number -= values[i]) { text.Append(symbols[i]); }
            }
            return text.ToString();
        }
    }
}
