using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace StatLoader
{
    /// <summary>Saved loadouts, one text file each.</summary>
    internal static class LoadoutStore
    {
        private const string Extension = ".txt";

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

        /// <summary>Saved loadouts, last used first. The file name is the name of the loadout.</summary>
        public static List<Loadout> All()
        {
            var loadouts = new List<Loadout>();
            try
            {
                foreach (FileInfo file in new DirectoryInfo(folder).GetFiles("*" + Extension).OrderByDescending(f => f.LastWriteTimeUtc))
                {
                    if (Loadout.TryParse(File.ReadAllText(file.FullName), out Loadout read))
                    {
                        loadouts.Add(new Loadout(Path.GetFileNameWithoutExtension(file.Name), read.Stats, read.Cards));
                    }
                    else
                    {
                        Plugin.Log.LogWarning($"Ignored loadout {file.Name}: it has no name or no card.");
                    }
                }
            }
            catch (Exception e)
            {
                Plugin.Log.LogError($"Could not read the loadouts: {e}");
            }
            return loadouts;
        }

        /// <summary>Moves the loadout to the front of the list, which follows the dates of the files.</summary>
        public static void MarkUsed(Loadout loadout)
        {
            try
            {
                File.SetLastWriteTimeUtc(PathOf(loadout.Name), DateTime.UtcNow);
            }
            catch (Exception e)
            {
                Plugin.Log.LogWarning($"Could not move {loadout.Name} to the front: {e.Message}");
            }
        }

        /// <summary>Returns false if it failed.</summary>
        public static bool Delete(Loadout loadout)
        {
            try
            {
                File.Delete(PathOf(loadout.Name));
                Plugin.Log.LogInfo($"Deleted loadout {loadout.Name}");
                return true;
            }
            catch (Exception e)
            {
                Plugin.Log.LogError($"Loadout {loadout.Name} not deleted: {e}");
                return false;
            }
        }

        public static List<string> CardsOf(Player player)
        {
            return player.data.currentCards.Where(card => card).Select(CardClassifier.CardId).ToList();
        }

        private static string PathOf(string name)
        {
            return Path.Combine(folder, name + Extension);
        }
    }
}
