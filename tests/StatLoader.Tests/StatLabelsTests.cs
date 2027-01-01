using Xunit;

namespace StatLoader.Tests
{
    public class StatLabelsTests
    {
        // Labels found in real card mods.
        [Theory]
        [InlineData("Damage", StatCategory.Damage)]
        [InlineData("DMG", StatCategory.Damage)]
        [InlineData("Damage growth", StatCategory.Damage)]
        [InlineData("Crit Chance", StatCategory.Damage)]
        [InlineData("Bullet damage", StatCategory.Damage)]
        [InlineData("Dmg taken", StatCategory.Survival)]
        [InlineData("HP", StatCategory.Survival)]
        [InlineData("Max HP", StatCategory.Survival)]
        [InlineData("Lifesteal", StatCategory.Survival)]
        [InlineData("Life regen", StatCategory.Survival)]
        [InlineData("Decay", StatCategory.Survival)]
        [InlineData("Attack Speed", StatCategory.FireRate)]
        [InlineData("ATKSPD", StatCategory.FireRate)]
        [InlineData("Atk Spd", StatCategory.FireRate)]
        [InlineData("Atk time", StatCategory.FireRate)]
        [InlineData("AMMO", StatCategory.Ammo)]
        [InlineData("Reload time", StatCategory.Ammo)]
        [InlineData("Reload speed", StatCategory.Ammo)]
        [InlineData("Bullets", StatCategory.Projectiles)]
        [InlineData("Bullet gravity", StatCategory.Projectiles)]
        [InlineData("Projectile speed", StatCategory.Projectiles)]
        [InlineData("Bounces", StatCategory.Projectiles)]
        [InlineData("Bursts", StatCategory.Projectiles)]
        [InlineData("Shots", StatCategory.Projectiles)]
        [InlineData("DMG to jumping enemies", StatCategory.Damage)]
        [InlineData("Block cooldown", StatCategory.Block)]
        [InlineData("Block CD", StatCategory.Block)]
        [InlineData("Additional blocks", StatCategory.Block)]
        [InlineData("Movement Speed", StatCategory.Mobility)]
        [InlineData("Move speed", StatCategory.Mobility)]
        [InlineData("Jump Height", StatCategory.Mobility)]
        [InlineData("Jumps", StatCategory.Mobility)]
        [InlineData("Gravity", StatCategory.Mobility)]
        public void Recognises_real_labels(string label, StatCategory expected)
        {
            Assert.Equal(expected, StatLabels.Classify(label));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("Spell CD")]
        [InlineData("Ability cooldown")]
        [InlineData("Enemy movement speed")]
        [InlineData("Warps")]
        public void Ignores_labels_that_are_not_a_stat_of_the_player(string label)
        {
            Assert.Equal(StatCategory.None, StatLabels.Classify(label));
        }

        [Theory]
        [InlineData("-70%", "Reload time", false, true)]
        [InlineData("+0.25s", "Reload time", true, false)]
        [InlineData("+30%", "Reload speed", false, true)]
        [InlineData("-30%", "Reload speed", true, false)]
        [InlineData("+5", "AMMO", false, true)]
        [InlineData("-2", "AMMO", true, false)]
        [InlineData("<color=red>-50%</color>", "Reload time", false, true)]
        [InlineData("Double", "Ammo", true, true)]
        [InlineData(null, "Ammo", false, false)]
        public void Ammo_only_counts_as_a_bonus(string amount, string label, bool positive, bool expected)
        {
            StatCategory result = StatLabels.Classify(label, amount, positive);
            Assert.Equal(expected ? StatCategory.Ammo : StatCategory.None, result);
        }

        [Fact]
        public void Other_stats_also_count_as_a_malus()
        {
            Assert.Equal(StatCategory.Survival, StatLabels.Classify("HP", "-100%", false));
            Assert.Equal(StatCategory.Block, StatLabels.Classify("Block cooldown", "+0.25s", false));
        }

        [Fact]
        public void Ignores_formatting()
        {
            Assert.Equal(StatCategory.FireRate, StatLabels.Classify("<color=#FF0000>Attack\n Speed</color>"));
        }

        [Fact]
        public void Keeps_every_stat_named_by_a_label()
        {
            Assert.Equal(StatCategory.Damage | StatCategory.Survival, StatLabels.Classify("Damage and HP"));
        }
    }
}
