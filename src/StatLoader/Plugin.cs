using System;
using System.Collections;
using System.IO;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnboundLib;
using UnboundLib.Utils.UI;
using UnityEngine;

namespace StatLoader
{
    [BepInDependency("com.willis.rounds.unbound", BepInDependency.DependencyFlags.HardDependency)]
    [BepInDependency("pykess.rounds.plugins.moddingutils", BepInDependency.DependencyFlags.HardDependency)]
    // Makes the base game respect the card validation that the filter relies on.
    [BepInDependency("pykess.rounds.plugins.cardchoicespawnuniquecardpatch", BepInDependency.DependencyFlags.HardDependency)]
    [BepInPlugin(Id, Name, Version)]
    [BepInProcess("Rounds.exe")]
    public class Plugin : BaseUnityPlugin
    {
        public const string Id = "druineau.rounds.statloader";
        public const string Name = "StatLoader";
        public const string Version = "1.2.7";

        internal static ManualLogSource Log { get; private set; }

        internal static ConfigEntry<bool> FilterEnabled { get; private set; }

        internal static ConfigEntry<bool> UseFrench { get; private set; }

        internal static ConfigEntry<bool> RandomStats { get; private set; }

        internal static ConfigEntry<bool> Loadouts { get; private set; }

        internal static ConfigEntry<int> MinStats { get; private set; }

        internal static ConfigEntry<int> MaxStats { get; private set; }

        private string dataFolder;

        private void Awake()
        {
            Log = Logger;
            FilterEnabled = Config.Bind("General", "Enabled", true, "Ask for a stat category before each card draw.");
            UseFrench = Config.Bind("General", "French", false, "Show the category menu in French.");

            RandomStats = Config.Bind("Random stats", "Enabled", true, "Offer only some of the stats, drawn at random before each card.");
            var range = new AcceptableValueRange<int>(1, CategoryStyle.Order.Length - 1);
            MinStats = Config.Bind("Random stats", "Minimum", 3, new ConfigDescription("Fewest stats offered at once, without counting \"All\".", range));
            MaxStats = Config.Bind("Random stats", "Maximum", 6, new ConfigDescription("Most stats offered at once, without counting \"All\".", range));

            Loadouts = Config.Bind("Loadouts", "Enabled", true, "Save your cards as a loadout, and draw from your loadouts in other games.");

            dataFolder = Path.Combine(Paths.ConfigPath, Name);
            Directory.CreateDirectory(dataFolder);
            Overrides.Load(Path.Combine(dataFolder, "overrides.txt"));
            LoadoutStore.Init(Path.Combine(dataFolder, "loadouts"));

            new Harmony(Id).PatchAll();
        }

        private void Start()
        {
            // Only the local player's draw changes, so others do not need the mod.
            Unbound.RegisterClientSideMod(Id);
            Unbound.AddAllCardsCallback(_ => StartCoroutine(WriteReport()));
            Unbound.RegisterMenu(Name, () => { }, BuildOptions, null, true);
            CardFilter.Register();
            LoadoutDraws.Init();
            SpecialDraws.Init();
            PickTimerSupport.Init();
            Log.LogInfo($"{Name} {Version} loaded");
        }

        private static void BuildOptions(GameObject menu)
        {
            MenuHandler.CreateText(Name, menu, out _);
            MenuHandler.CreateToggle(FilterEnabled.Value, "Choose a stat before each card", menu, value => FilterEnabled.Value = value, 40);
            MenuHandler.CreateToggle(RandomStats.Value, "Random stats before each card", menu, value => RandomStats.Value = value, 40);
            MenuHandler.CreateToggle(Loadouts.Value, "Loadouts", menu, value => Loadouts.Value = value, 40);
            LoadoutOptions.AddTo(menu);
            MenuHandler.CreateToggle(UseFrench.Value, "Menu en français", menu, value => UseFrench.Value = value, 40);
        }

        private IEnumerator WriteReport()
        {
            // Some mods still register cards in the frames after this callback.
            yield return new WaitForSecondsRealtime(3f);
            try
            {
                CardReport.Write(Path.Combine(dataFolder, "cards.tsv"));
            }
            catch (Exception e)
            {
                Log.LogError($"Could not write the card report: {e}");
            }
        }
    }
}
