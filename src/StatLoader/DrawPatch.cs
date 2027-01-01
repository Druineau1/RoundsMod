using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using UnityEngine;

namespace StatLoader
{
    /// <summary>
    /// Asks for a category before each hand is drawn. The game only calls ReplaceCards on the
    /// machine of the player who picks, so nothing here needs the network.
    /// </summary>
    [HarmonyPatch(typeof(CardChoice), "ReplaceCards")]
    internal static class DrawPatch
    {
        private static readonly AccessTools.FieldRef<CardChoice, PickerType> PickerTypeOf =
            AccessTools.FieldRefAccess<CardChoice, PickerType>("pickerType");

        // Last, to wrap the version of PickPhaseImprovements when it is installed.
        [HarmonyPriority(Priority.Last)]
        private static void Postfix(CardChoice __instance, ref IEnumerator __result)
        {
            if (__result != null) { __result = AskThenDraw(__instance, __result); }
        }

        private static IEnumerator AskThenDraw(CardChoice choice, IEnumerator draw)
        {
            HashSet<CardInfo> pool = null;
            Loadout loadout = null;
            CardInfo guaranteed = null;
            LoadoutDraws.End();

            if (TryPrepare(choice, out Player player, out List<CardInfo> allowed))
            {
                PickTimerSupport.Pause();
                CategoryMenu menu = CategoryMenu.Open(choice, player, allowed);
                while (menu && menu.IsOpen) { yield return null; }
                PickTimerSupport.Resume();

                if (menu) { pool = TryBuildPool(choice, player, allowed, menu.Choice, out loadout, out guaranteed); }
            }

            while (CardFilter.Step(draw.MoveNext, pool))
            {
                // Cards appear one by one, so the tag waits for its own.
                if (guaranteed && LoadoutTag.TryAdd(choice, guaranteed, loadout)) { guaranteed = null; }
                yield return draw.Current;
            }
        }

        /// <summary>False when the draw must stay untouched.</summary>
        private static bool TryPrepare(CardChoice choice, out Player player, out List<CardInfo> allowed)
        {
            player = null;
            allowed = null;
            try
            {
                // ReplaceCards is also called with no pick left, to end the phase.
                if (!Plugin.FilterEnabled.Value || choice.picks <= 0 || !choice.IsPicking) { return false; }

                player = FindPicker(choice);
                if (!player || IsBot(player) || SpecialDraws.IsActive(choice)) { return false; }

                allowed = CardFilter.AllowedCards(choice, player);
                return allowed.Count > 0;
            }
            catch (Exception e)
            {
                Plugin.Log.LogError($"Category menu skipped: {e}");
                return false;
            }
        }

        private static HashSet<CardInfo> TryBuildPool(CardChoice choice, Player player, List<CardInfo> allowed, StatCategory category,
            out Loadout loadout, out CardInfo guaranteed)
        {
            loadout = null;
            guaranteed = null;
            try
            {
                loadout = LoadoutDraws.EquippedBy(player);
                CardInfo next = loadout == null ? null : CardFilter.Next(allowed, LoadoutDraws.Left(player, loadout));
                HashSet<CardInfo> pool = CardFilter.BuildPool(choice, allowed, category, next);
                LoadoutDraws.Begin(player);
                guaranteed = next;
                if (next) { Plugin.Log.LogInfo($"{loadout.Name} guarantees {CardClassifier.CardId(next)} to player {player.playerID}: {string.Join(", ", pool.Select(CardClassifier.CardId))}"); }
                return pool;
            }
            catch (Exception e)
            {
                Plugin.Log.LogError($"Draw left unfiltered: {e}");
                return null;
            }
        }

        private static Player FindPicker(CardChoice choice)
        {
            List<Player> players = PlayerManager.instance.players;
            return PickerTypeOf(choice) == PickerType.Team
                ? players.FirstOrDefault(p => p.teamID == choice.pickrID)
                : players.FirstOrDefault(p => p.playerID == choice.pickrID);
        }

        private static bool IsBot(Player player)
        {
            // By name, because PlayerAIBase comes from RoundsWithBots, which is optional.
            return player.data.playerActions == null
                || player.GetComponentsInChildren<MonoBehaviour>(true).Any(c => c && c.GetType().Name.StartsWith("PlayerAI"));
        }
    }
}
