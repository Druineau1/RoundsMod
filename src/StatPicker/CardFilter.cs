using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using ModdingUtils.Patches;
using ModdingUtils.Utils;

namespace StatPicker
{
    /// <summary>Restricts which cards can be drawn, through the validation shared by card mods.</summary>
    internal static class CardFilter
    {
        private static readonly AccessTools.FieldRef<CardChoice, UnityEngine.Transform[]> Slots =
            AccessTools.FieldRefAccess<CardChoice, UnityEngine.Transform[]>("children");

        private static HashSet<CardInfo> pool;

        public static void Register()
        {
            Cards.instance.AddCardValidationFunction((player, card) => pool == null || pool.Contains(card));
        }

        /// <summary>Cards the player could draw right now without this mod.</summary>
        public static List<CardInfo> AllowedCards(CardChoice choice, Player player)
        {
            return choice.cards.Where(card => card && Cards.instance.PlayerIsAllowedCard(player, card)).ToList();
        }

        public static HashSet<CardInfo> BuildPool(CardChoice choice, List<CardInfo> allowed, StatCategory category)
        {
            return DrawLogic.BuildPool(
                allowed,
                card => (CardClassifier.Classify(card) & category) != 0,
                Slots(choice).Length,
                others => CardChoicePatchGetRanomCard.OrignialGetRanomCard(others.ToArray()).GetComponent<CardInfo>());
        }

        /// <summary>
        /// Runs one step of a draw with the filter on. It is off between steps, because other mods
        /// use the same validation for unrelated things, such as giving random cards.
        /// </summary>
        public static bool Step(Func<bool> step, HashSet<CardInfo> cards)
        {
            pool = cards;
            try { return step(); }
            finally { pool = null; }
        }
    }
}
