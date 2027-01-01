using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using ModdingUtils.Patches;
using ModdingUtils.Utils;

namespace StatLoader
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
            // The game refuses a second weapon that locks the gun, after the validation used here.
            bool locked = player.data.weaponHandler.gun.lockGunToDefault;
            return choice.cards
                .Where(card => card && Cards.instance.PlayerIsAllowedCard(player, card) && !(locked && LocksGun(card)))
                .ToList();
        }

        /// <summary>
        /// Cards the draw may use, or null for a normal draw. With a guaranteed card, this is exactly
        /// one hand: a hand never holds the same card twice, so they all come out.
        /// </summary>
        /// <param name="guaranteed">Null when there is none.</param>
        public static HashSet<CardInfo> BuildPool(CardChoice choice, List<CardInfo> allowed, StatCategory category, CardInfo guaranteed)
        {
            int handSize = Slots(choice).Length;
            bool Matches(CardInfo card) => category == StatCategory.None || (CardClassifier.Classify(card) & category) != 0;

            if (guaranteed) { return DrawLogic.Hand(guaranteed, allowed, Matches, handSize, PickRandom); }
            return category == StatCategory.None ? null : DrawLogic.BuildPool(allowed, Matches, handSize, PickRandom);
        }

        /// <summary>First card of the loadout that can be drawn right now, or null.</summary>
        public static CardInfo Next(List<CardInfo> allowed, List<string> left)
        {
            string id = Drawable(allowed, left).FirstOrDefault();
            return id == null ? null : allowed.First(card => CardClassifier.CardId(card) == id);
        }

        /// <summary>Loadout cards that can be drawn right now: their mod may be missing, or they may be disabled.</summary>
        public static List<string> Drawable(List<CardInfo> allowed, List<string> left)
        {
            var ids = new HashSet<string>(allowed.Select(CardClassifier.CardId));
            return left.Where(ids.Contains).ToList();
        }

        private static CardInfo PickRandom(List<CardInfo> cards)
        {
            return CardChoicePatchGetRanomCard.OrignialGetRanomCard(cards.ToArray()).GetComponent<CardInfo>();
        }

        private static bool LocksGun(CardInfo card)
        {
            Gun gun = card.GetComponent<Gun>();
            return gun && gun.lockGunToDefault;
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
