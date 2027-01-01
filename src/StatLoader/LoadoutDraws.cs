using System.Collections;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using UnboundLib.GameModes;
using UnityEngine;

namespace StatLoader
{
    /// <summary>Loadout equipped by each player of this machine, and its cards already taken during the game.</summary>
    internal static class LoadoutDraws
    {
        private static readonly Dictionary<int, Loadout> Equipped = new Dictionary<int, Loadout>();

        // By player and loadout, so that changing loadout and coming back keeps the count.
        private static readonly Dictionary<string, List<string>> Taken = new Dictionary<string, List<string>>();

        // Set while the cards on screen come from our draw.
        private static Player picker;

        public static void Init()
        {
            GameModeManager.AddHook(GameModeHooks.HookGameStart, _ => Reset());
        }

        /// <summary>Null when there is none.</summary>
        public static Loadout EquippedBy(Player player)
        {
            return Plugin.Loadouts.Value && Equipped.TryGetValue(player.playerID, out Loadout loadout) ? loadout : null;
        }

        /// <summary>Equips the loadout, or removes it if it was already equipped.</summary>
        public static void Toggle(Player player, Loadout loadout)
        {
            if (IsEquipped(player, loadout))
            {
                Equipped.Remove(player.playerID);
                return;
            }
            Equipped[player.playerID] = loadout;
            LoadoutStore.MarkUsed(loadout);
        }

        public static bool IsEquipped(Player player, Loadout loadout)
        {
            return EquippedBy(player)?.Name == loadout.Name;
        }

        /// <summary>For a deleted loadout: a later one may reuse its name.</summary>
        public static void Forget(Loadout loadout)
        {
            foreach (int id in Equipped.Where(e => e.Value.Name == loadout.Name).Select(e => e.Key).ToList()) { Equipped.Remove(id); }
            foreach (string key in Taken.Keys.Where(k => k.EndsWith(":" + loadout.Name)).ToList()) { Taken.Remove(key); }
        }

        /// <summary>Ids of the cards not taken yet, in the order of the loadout.</summary>
        public static List<string> Left(Player player, Loadout loadout)
        {
            return Taken.TryGetValue(Key(player, loadout), out List<string> taken)
                ? DrawLogic.Without(loadout.Cards, taken)
                : loadout.Cards.ToList();
        }

        public static void Begin(Player player) { picker = player; }

        public static void End() { picker = null; }

        private static void OnPicked(string cardId)
        {
            Loadout loadout = picker ? EquippedBy(picker) : null;
            // Any card of the loadout counts, even when it came from the chosen stat.
            if (loadout != null && Left(picker, loadout).Contains(cardId))
            {
                string key = Key(picker, loadout);
                if (!Taken.TryGetValue(key, out List<string> taken)) { Taken[key] = taken = new List<string>(); }
                taken.Add(cardId);
                Plugin.Log.LogInfo($"{cardId} taken from {loadout.Name}, {Left(picker, loadout).Count} cards left");
            }
            End();
        }

        private static IEnumerator Reset()
        {
            Equipped.Clear();
            Taken.Clear();
            End();
            yield break;
        }

        private static string Key(Player player, Loadout loadout)
        {
            return $"{player.playerID}:{loadout.Name}";
        }

        [HarmonyPatch(typeof(CardChoice), nameof(CardChoice.Pick))]
        private static class PickPatch
        {
            private static void Prefix(GameObject pickedCard)
            {
                if (!pickedCard) { return; }

                CardInfo card = pickedCard.GetComponent<CardInfo>();
                if (card) { OnPicked(CardClassifier.CardId(card.sourceCard ? card.sourceCard : card)); }
            }
        }
    }
}
