using System;
using System.Collections.Generic;
using System.IO;

namespace StatLoader
{
    /// <summary>User corrections, which take priority over detection.</summary>
    internal static class Overrides
    {
        private const string Template =
            "# StatLoader: force the categories of a card.\n"
            + "# One card per line: card id = category, category\n"
            + "# Card ids are in the first column of cards.tsv, next to this file.\n"
            + "# Categories: Damage, Survival, FireRate, Ammo, Projectiles, Block, Mobility, Special\n"
            + "# Example (without the #):\n"
            + "# __MyMod__MyCard = Damage, Mobility\n";

        private static readonly Dictionary<string, StatCategory> Entries = new Dictionary<string, StatCategory>();

        public static bool TryGet(string cardId, out StatCategory categories)
        {
            return Entries.TryGetValue(cardId, out categories);
        }

        public static void Load(string path)
        {
            Entries.Clear();
            if (!File.Exists(path))
            {
                File.WriteAllText(path, Template);
                return;
            }

            foreach (string raw in File.ReadAllLines(path))
            {
                string line = raw.Trim();
                if (line.Length == 0 || line.StartsWith("#")) { continue; }

                int separator = line.LastIndexOf('=');
                if (separator > 0
                    && Enum.TryParse(line.Substring(separator + 1), true, out StatCategory categories)
                    && categories != StatCategory.None)
                {
                    Entries[line.Substring(0, separator).Trim()] = categories;
                }
                else
                {
                    Plugin.Log.LogWarning($"Ignored line in {Path.GetFileName(path)}: {line}");
                }
            }
        }
    }
}
