using System;
using System.Collections.Generic;

namespace StatPicker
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

            while (pool.Count < handSize && others.Count > 0)
            {
                T filler = pickRandom(others);
                // Never loop forever if the picker returns something unexpected.
                if (!others.Remove(filler))
                {
                    filler = others[0];
                    others.RemoveAt(0);
                }
                pool.Add(filler);
            }
            return pool;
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
