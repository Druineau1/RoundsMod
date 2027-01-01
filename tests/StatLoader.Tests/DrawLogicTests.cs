using System;
using System.Linq;
using Xunit;

namespace StatLoader.Tests
{
    public class DrawLogicTests
    {
        [Fact]
        public void Keeps_only_matches_when_they_fill_the_hand()
        {
            var pool = DrawLogic.BuildPool(Enumerable.Range(1, 20), n => n % 2 == 0, 5, cards => cards[0]);

            Assert.Equal(10, pool.Count);
            Assert.All(pool, n => Assert.Equal(0, n % 2));
        }

        [Fact]
        public void Completes_a_short_hand_with_other_cards()
        {
            var pool = DrawLogic.BuildPool(Enumerable.Range(1, 20), n => n <= 6, 10, cards => cards[cards.Count - 1]);

            Assert.Equal(10, pool.Count);
            Assert.True(Enumerable.Range(1, 6).All(pool.Contains));
        }

        [Fact]
        public void Stops_when_no_card_is_left()
        {
            Assert.Equal(3, DrawLogic.BuildPool(new[] { 1, 2, 3 }, n => n == 1, 10, cards => cards[0]).Count);
        }

        [Fact]
        public void Survives_a_picker_that_returns_an_unknown_card()
        {
            Assert.Equal(3, DrawLogic.BuildPool(new[] { 1, 2, 3 }, n => n == 1, 3, cards => 99).Count);
        }

        [Fact]
        public void Hand_holds_the_guaranteed_card_and_matching_ones()
        {
            // Card 7 does not match, and must be there anyway.
            var hand = DrawLogic.Hand(7, Enumerable.Range(0, 20), n => n % 2 == 0, 5, cards => cards[0]);

            Assert.Equal(new[] { 0, 2, 4, 6, 7 }, hand.OrderBy(n => n));
        }

        [Fact]
        public void Hand_counts_a_matching_guaranteed_card_once()
        {
            Assert.Equal(new[] { 2, 4, 6 }, DrawLogic.Hand(4, new[] { 2, 4, 6 }, n => true, 3, cards => cards[0]).OrderBy(n => n));
        }

        [Fact]
        public void Hand_is_completed_when_the_category_is_short()
        {
            Assert.Equal(new[] { 1, 2, 3, 4 }, DrawLogic.Hand(1, Enumerable.Range(1, 9), n => n == 2, 4, cards => cards[0]).OrderBy(n => n));
        }

        [Fact]
        public void Without_removes_one_copy_at_a_time()
        {
            Assert.Equal(new[] { "b", "a" }, DrawLogic.Without(new[] { "a", "b", "a" }, new[] { "a", "missing" }));
        }

        [Fact]
        public void Offer_varies_in_size_and_content_and_keeps_the_order()
        {
            var random = new Random(1);
            var offers = Enumerable.Range(0, 500).Select(_ => DrawLogic.Offer(Enumerable.Range(1, 8), 3, 6, random)).ToList();

            Assert.Equal(new[] { 3, 4, 5, 6 }, offers.Select(o => o.Count).Distinct().OrderBy(n => n));
            Assert.Equal(Enumerable.Range(1, 8), offers.SelectMany(o => o).Distinct().OrderBy(n => n));
            Assert.All(offers, o => Assert.Equal(o.Distinct().OrderBy(n => n), o));
        }

        [Fact]
        public void Offer_returns_everything_when_entries_are_short()
        {
            Assert.Equal(new[] { 1, 2 }, DrawLogic.Offer(new[] { 1, 2 }, 3, 4, new Random(1)));
        }

        [Fact]
        public void Offer_uses_the_minimum_when_the_maximum_is_lower()
        {
            Assert.Equal(5, DrawLogic.Offer(Enumerable.Range(1, 8), 5, 2, new Random(1)).Count);
        }

        [Theory]
        [InlineData(0, 1, 2)]
        [InlineData(2, -1, 0)]
        [InlineData(2, 1, 2)]
        [InlineData(0, -1, 0)]
        public void Move_skips_disabled_entries_and_stops_at_the_ends(int from, int direction, int expected)
        {
            Assert.Equal(expected, DrawLogic.Move(from, direction, new[] { true, false, true, false }));
        }
    }
}
