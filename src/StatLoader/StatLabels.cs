using System.Text.RegularExpressions;

namespace StatLoader
{
    /// <summary>
    /// Maps the free-text stat labels shown on cards to categories.
    /// Every mod author words them differently ("damage", "DMG", "atkspd", "ATK speed"...).
    /// </summary>
    public static class StatLabels
    {
        private const RegexOptions Options = RegexOptions.CultureInvariant;

        private static readonly Regex RichText = new Regex("<[^>]*>", Options);
        private static readonly Regex Separators = new Regex(@"[\s_\-]+", Options);

        // Stats of someone else, or cooldowns of mod-specific abilities.
        private static readonly Regex NotOwnStat = new Regex(@"^(enemy|enemies|opponents?)\b|\b(spell|ability|gear)\b", Options);

        private static readonly Regex Damage = new Regex(@"damage|\bdmg\b|\bdps\b|\bcrit", Options);
        private static readonly Regex DamageReceived = new Regex(@"(damage|dmg) (taken|received|reduction|resist\w*)", Options);
        private static readonly Regex Survival = new Regex(@"health|\bhps?\b|\blife|regen|\bheal|armou?r|respawn|reviv|decay", Options);
        private static readonly Regex FireRate = new Regex(@"(attack|atk|fire|firing|shoot\w*) ?(speed|spd|rate|time|cooldown|cd)\b|rate of fire", Options);
        private static readonly Regex Ammo = new Regex(@"ammo|reload|magazine", Options);
        private static readonly Regex LowerIsBetter = new Regex(@"time|cooldown|\bcd\b|delay", Options);
        private static readonly Regex Block = new Regex(@"\bblock", Options);
        private static readonly Regex Projectile = new Regex(@"bullet|projectile|\bshots?\b|bounc|spread|\bbursts?\b|\brange\b|knockback", Options);
        private static readonly Regex Mobility = new Regex(@"\bmov\w* ?(speed|spd)|\bjumps?\b|jetpack|\bgravity\b|^(max )?speed$", Options);

        /// <summary>
        /// Categories of a stat line. Ammo only counts when improved: many cards slow the reload a
        /// little in exchange for something unrelated, and would otherwise crowd that category.
        /// </summary>
        /// <param name="positive">Whether the card shows the line as a bonus, used when the amount has no sign.</param>
        public static StatCategory Classify(string label, string amount, bool positive)
        {
            StatCategory result = Classify(label);
            if ((result & StatCategory.Ammo) != 0 && !IsBonus(label, amount, positive)) { result &= ~StatCategory.Ammo; }
            return result;
        }

        private static bool IsBonus(string label, string amount, bool positive)
        {
            string value = Normalise(amount, keepSign: true);
            bool lower = value.StartsWith("-") || value.StartsWith("\u2212");
            if (!lower && !value.StartsWith("+")) { return positive; }

            return lower == LowerIsBetter.IsMatch(Normalise(label));
        }

        private static string Normalise(string value, bool keepSign = false)
        {
            string text = RichText.Replace(value ?? "", "");
            return (keepSign ? text : Separators.Replace(text, " ")).Trim().ToLowerInvariant();
        }

        /// <summary>Categories named by a label, whether the stat goes up or down.</summary>
        public static StatCategory Classify(string label)
        {
            string text = Normalise(label);
            if (text.Length == 0) { return StatCategory.None; }
            if (NotOwnStat.IsMatch(text)) { return StatCategory.None; }

            StatCategory result = StatCategory.None;

            if (DamageReceived.IsMatch(text)) { result |= StatCategory.Survival; }
            else if (Damage.IsMatch(text)) { result |= StatCategory.Damage; }

            if (Survival.IsMatch(text)) { result |= StatCategory.Survival; }
            if (FireRate.IsMatch(text)) { result |= StatCategory.FireRate; }
            if (Ammo.IsMatch(text)) { result |= StatCategory.Ammo; }
            if (Block.IsMatch(text)) { result |= StatCategory.Block; }

            // "Bullet gravity" is about projectiles, "gravity" about the player;
            // "bullet damage" and "bullet reload" already have a more precise category.
            if (Projectile.IsMatch(text))
            {
                if (result == StatCategory.None) { result = StatCategory.Projectiles; }
            }
            else if (Mobility.IsMatch(text)) { result |= StatCategory.Mobility; }

            return result;
        }
    }
}
