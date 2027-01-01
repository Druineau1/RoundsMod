using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnboundLib.Utils;

namespace StatLoader
{
    /// <summary>Writes the categories of every loaded card, to review them outside the game.</summary>
    internal static class CardReport
    {
        public static void Write(string path)
        {
            var text = new StringBuilder("id\tname\tmod\tcategories\tstat lines\n");
            var totals = new SortedDictionary<StatCategory, int>();

            foreach (Card card in CardManager.cards.Values.Where(c => c.cardInfo).OrderBy(c => c.category).ThenBy(c => c.cardInfo.cardName))
            {
                CardInfo info = card.cardInfo;
                StatCategory categories = CardClassifier.Classify(info);

                foreach (StatCategory category in System.Enum.GetValues(typeof(StatCategory)))
                {
                    if (category != StatCategory.None && (categories & category) != 0)
                    {
                        totals.TryGetValue(category, out int count);
                        totals[category] = count + 1;
                    }
                }

                IEnumerable<string> lines = (info.cardStats ?? new CardInfoStat[0]).Where(s => s != null).Select(s => $"{s.amount} {s.stat}");
                text.Append(string.Join("\t", new[]
                {
                    CardClassifier.CardId(info), info.cardName, card.category, categories.ToString(), string.Join(" | ", lines)
                }.Select(Clean))).Append('\n');
            }

            File.WriteAllText(path, text.ToString(), new UTF8Encoding(false));
            Plugin.Log.LogInfo($"Classified {CardManager.cards.Count} cards: {string.Join(", ", totals.Select(t => $"{t.Key} {t.Value}"))}");
        }

        private static string Clean(string value)
        {
            return (value ?? "").Replace('\t', ' ').Replace('\r', ' ').Replace('\n', ' ').Trim();
        }
    }
}
