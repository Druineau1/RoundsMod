using System;
using System.Collections.Generic;
using System.Linq;

namespace StatLoader
{
    /// <summary>A saved build. A card taken several times is listed several times.</summary>
    public class Loadout
    {
        private const string NameKey = "name";
        private const string StatsKey = "stats";
        private const string CardKey = "card";

        public Loadout(string name, IEnumerable<LoadoutStat> stats, IEnumerable<string> cards)
        {
            Name = name;
            Stats = stats.ToList();
            Cards = cards.ToList();
        }

        public string Name { get; }

        /// <summary>Strongest first.</summary>
        public IReadOnlyList<LoadoutStat> Stats { get; }

        /// <summary>Card ids, see CardClassifier.CardId.</summary>
        public IReadOnlyList<string> Cards { get; }

        public string ToText()
        {
            var lines = new List<string> { $"{NameKey} = {Name}", $"{StatsKey} = {string.Join(", ", Stats)}" };
            lines.AddRange(Cards.Select(card => $"{CardKey} = {card}"));
            return string.Join("\n", lines) + "\n";
        }

        /// <summary>False when the text has no name or no card. Unknown lines and stats are ignored.</summary>
        public static bool TryParse(string text, out Loadout loadout)
        {
            string name = null;
            var stats = new List<LoadoutStat>();
            var cards = new List<string>();

            foreach (string line in text.Split(new[] { '\n' }))
            {
                // The first one, because a card id may contain the separator too.
                int separator = line.IndexOf('=');
                if (separator < 0) { continue; }

                string value = line.Substring(separator + 1).Trim();
                if (value.Length == 0) { continue; }

                switch (line.Substring(0, separator).Trim())
                {
                    case NameKey: name = value; break;
                    case CardKey: cards.Add(value); break;
                    case StatsKey:
                        foreach (string entry in value.Split(new[] { ',' }))
                        {
                            if (Enum.TryParse(entry.Trim(), out LoadoutStat stat) && Enum.IsDefined(typeof(LoadoutStat), stat)) { stats.Add(stat); }
                        }
                        break;
                }
            }

            loadout = name != null && cards.Count > 0 ? new Loadout(name, stats, cards) : null;
            return loadout != null;
        }
    }
}
