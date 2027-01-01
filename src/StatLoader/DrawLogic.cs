using System;
using System.Collections.Generic;

namespace StatLoader
{
    /// <summary>Rules of the filtered draw, kept free of game types so they can be tested.</summary>
    public static class DrawLogic
    {
        /// <summary>
        /// Cards the draw may use: every match, plus just enough other cards to fill the hand.
        /// </summary>
        /// <param name="pickRandom">Picks one card among the given ones, respecting rarity.</param>
        public static HashSet<T> BuildPool<T>(IEnumerable<T> allowed, Func<T, bool> matches, int handSize, Func<List<T>, T> pickRandom)
        {
            var pool = new HashSet<T>();
            var others = new List<T>();
            foreach (T card in allowed)
            {
                if (matches(card)) { pool.Add(card); }
                else { others.Add(card); }
            }

            Fill(pool, others, handSize, pickRandom);
            return pool;
        }

        /// <summary>
        /// Exactly one hand: the guaranteed card, then matching cards, then others if they run out.
        /// </summary>
        /// <param name="pickRandom">Picks one card among the given ones, respecting rarity.</param>
        public static HashSet<T> Hand<T>(T guaranteed, IEnumerable<T> allowed, Func<T, bool> matches, int handSize, Func<List<T>, T> pickRandom)
        {
            var hand = new HashSet<T> { guaranteed };
            var matching = new List<T>();
            var others = new List<T>();
            foreach (T card in allowed)
            {
                if (!hand.Contains(card)) { (matches(card) ? matching : others).Add(card); }
            }

            Fill(hand, matching, handSize, pickRandom);
            Fill(hand, others, handSize, pickRandom);
            return hand;
        }

        private static void Fill<T>(HashSet<T> hand, List<T> cards, int handSize, Func<List<T>, T> pickRandom)
        {
            while (hand.Count < handSize && cards.Count > 0)
            {
                T card = pickRandom(cards);
                // Never loop forever if the picker returns something unexpected.
                if (!cards.Remove(card))
                {
                    card = cards[0];
                    cards.RemoveAt(0);
                }
                hand.Add(card);
            }
        }

        /// <summary>The cards minus those already taken, one copy at a time.</summary>
        public static List<T> Without<T>(IEnumerable<T> cards, IEnumerable<T> taken)
        {
            var left = new List<T>(cards);
            foreach (T card in taken) { left.Remove(card); }
            return left;
        }

        /// <summary>
        /// Random selection of min to max entries, each number being equally likely, in their original order.
        /// Everything is returned when there are not enough entries.
        /// </summary>
        public static List<T> Offer<T>(IEnumerable<T> entries, int min, int max, Random random)
        {
            var offer = new List<T>(entries);
            int size = random.Next(min, Math.Max(min, max) + 1);
            while (offer.Count > size) { offer.RemoveAt(random.Next(offer.Count)); }
            return offer;
        }

        /// <summary>Next enabled entry in a direction, or the current one if there is none.</summary>
        public static int Move(int current, int direction, IReadOnlyList<bool> enabled)
        {
            for (int i = current + direction; i >= 0 && i < enabled.Count; i += direction)
            {
                if (enabled[i]) { return i; }
            }
            return current;
        }
    }
}
