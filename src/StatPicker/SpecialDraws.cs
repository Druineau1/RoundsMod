using System;
using System.Linq;
using System.Reflection;
using HarmonyLib;

namespace StatPicker
{
    /// <summary>
    /// Detects draws with their own rules ("pick a rare card"), which cards of other mods create
    /// through PickPhaseImprovements. They must not be filtered.
    /// </summary>
    internal static class SpecialDraws
    {
        private static FieldInfo limitedDraw;
        private static FieldInfo condition;

        public static void Init()
        {
            Type manager = AccessTools.TypeByName("PickPhaseImprovements.PickManager");
            if (manager == null) { return; }

            limitedDraw = AccessTools.Field(manager, "ActiveLimitedDraw");
            condition = AccessTools.Field(manager, "ActiveCondition");
            if (limitedDraw == null || condition == null)
            {
                Plugin.Log.LogWarning("This version of PickPhaseImprovements is not recognised: special draws may be filtered.");
            }
        }

        public static bool IsActive(CardChoice choice)
        {
            if (limitedDraw?.GetValue(null) != null) { return true; }

            // The default condition accepts everything, so a rejected card means a special draw.
            return condition?.GetValue(null) is Func<CardInfo, bool> accepts
                && choice.cards.Any(card => card && !accepts(card));
        }
    }
}
