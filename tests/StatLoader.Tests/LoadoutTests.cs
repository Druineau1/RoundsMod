using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace StatLoader.Tests
{
    public class LoadoutTests
    {
        private static readonly LoadoutStat[] All = System.Enum.GetValues<LoadoutStat>();

        [Fact]
        public void Strongest_keeps_the_three_best_gains_in_order()
        {
            var gains = new Dictionary<LoadoutStat, double>
            {
                { LoadoutStat.Jump, 1.2 }, { LoadoutStat.Health, 2 }, { LoadoutStat.Damage, 4 }, { LoadoutStat.AttackSpeed, 2.5 }, { LoadoutStat.Block, 0.5 }
            };

            List<LoadoutStat> stats = LoadoutName.Strongest(gains);

            Assert.Equal(new[] { LoadoutStat.Damage, LoadoutStat.AttackSpeed, LoadoutStat.Health }, stats);
            Assert.Equal("Dravoxum", LoadoutName.Of(stats));
        }

        [Fact]
        public void Strongest_ignores_stats_that_did_not_improve()
        {
            var gains = new Dictionary<LoadoutStat, double>
            {
                { LoadoutStat.Damage, 1 }, { LoadoutStat.Health, 0.7 }, { LoadoutStat.Ammo, double.NaN }, { LoadoutStat.Jump, 1.5 }
            };

            Assert.Equal(new[] { LoadoutStat.Jump }, LoadoutName.Strongest(gains));
        }

        [Fact]
        public void Every_combination_has_its_own_short_name()
        {
            var combinations = new List<LoadoutStat[]> { new LoadoutStat[0] };
            foreach (LoadoutStat a in All)
            {
                combinations.Add(new[] { a });
                foreach (LoadoutStat b in All.Where(s => s != a))
                {
                    combinations.Add(new[] { a, b });
                    combinations.AddRange(All.Where(s => s != a && s != b).Select(c => new[] { a, b, c }));
                }
            }

            List<string> names = combinations.Select(c => LoadoutName.Of(c)).ToList();

            Assert.Equal(names.Count, names.Distinct().Count());
            Assert.All(names, name => Assert.InRange(name.Length, 3, 9));
            // Syllables that read badly once joined.
            Assert.DoesNotContain(names, name => name.Contains("sex") || name.StartsWith("Fag"));
        }

        [Theory]
        [InlineData(0, "Drax")]
        [InlineData(1, "Drax II")]
        [InlineData(3, "Drax IV")]
        [InlineData(8, "Drax IX")]
        [InlineData(13, "Drax XIV")]
        public void Unique_numbers_repeated_names(int alreadySaved, string expected)
        {
            var taken = new HashSet<string>();
            for (int i = 0; i < alreadySaved; i++) { taken.Add(LoadoutName.Unique("Drax", taken.Contains)); }

            Assert.Equal(expected, LoadoutName.Unique("Drax", taken.Contains));
        }

        [Fact]
        public void Description_lists_the_stats_in_both_languages()
        {
            var stats = new[] { LoadoutStat.Health, LoadoutStat.LifeSteal, LoadoutStat.Block };

            Assert.Equal("Lots of health, life steal and frequent blocks.", LoadoutDescription.Of(stats, false));
            Assert.Equal("Beaucoup de PV, du vol de vie et un blocage plus fréquent.", LoadoutDescription.Of(stats, true));
            Assert.Equal("Beaucoup de PV.", LoadoutDescription.Of(stats.Take(1).ToList(), true));
        }

        [Fact]
        public void Every_loadout_has_a_description()
        {
            Assert.All(All, stat => Assert.NotEmpty(LoadoutDescription.Of(new[] { stat }, true)));
            Assert.NotEmpty(LoadoutDescription.Of(new LoadoutStat[0], false));
        }

        [Fact]
        public void Text_gives_the_same_loadout_back()
        {
            var saved = new Loadout("Dravox II", new[] { LoadoutStat.Damage, LoadoutStat.AttackSpeed }, new[] { "Huge", "__Mod__A = B", "Huge" });

            // As if it had been edited with Notepad.
            Assert.True(Loadout.TryParse(saved.ToText().Replace("\n", "\r\n"), out Loadout read));

            Assert.Equal(saved.Name, read.Name);
            Assert.Equal(saved.Stats, read.Stats);
            Assert.Equal(saved.Cards, read.Cards);
        }

        [Theory]
        [InlineData("")]
        [InlineData("name = Drax")]
        [InlineData("card = Huge")]
        public void Incomplete_text_is_refused(string text)
        {
            Assert.False(Loadout.TryParse(text, out _));
        }
    }
}
