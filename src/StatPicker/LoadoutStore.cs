using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace StatPicker
{
    /// <summary>Saved loadouts, one text file each.</summary>
    internal static class LoadoutStore
    {
        private static string folder;

        public static void Init(string path)
        {
            folder = path;
            Directory.CreateDirectory(folder);
        }

        /// <summary>Saves the current cards of the player. Returns null if it failed.</summary>
        public static Loadout Save(Player player)
        {
            try
            {
                Dictionary<LoadoutStat, double> gains = PlayerGains.Of(player);
                List<LoadoutStat> stats = LoadoutName.Strongest(gains);
                string name = LoadoutName.Unique(LoadoutName.Of(stats), taken => File.Exists(PathOf(taken)));
                var loadout = new Loadout(name, stats, CardsOf(player));

                // Written aside first, so that a crash cannot leave half a loadout.
                string draft = PathOf(name) + ".tmp";
                File.WriteAllText(draft, loadout.ToText());
                File.Move(draft, PathOf(name));

                Plugin.Log.LogInfo($"Saved loadout {name}: {loadout.Cards.Count} cards, gains {string.Join(", ", gains.Select(g => $"{g.Key} x{g.Value:0.##}"))}");
                return loadout;
            }
            catch (Exception e)
            {
                Plugin.Log.LogError($"Loadout not saved: {e}");
                return null;
            }
        }

        public static List<string> CardsOf(Player player)
        {
            return player.data.currentCards.Where(card => card).Select(CardClassifier.CardId).ToList();
        }

        private static string PathOf(string name)
        {
            return Path.Combine(folder, name + ".txt");
        }
    }
}
