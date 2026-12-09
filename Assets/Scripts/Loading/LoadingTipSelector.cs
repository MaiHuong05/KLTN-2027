using System;
using System.Collections.Generic;

namespace CatKnight.Loading
{
    public static class LoadingTipSelector
    {
        public static string SelectLine(string multilineText, Random random)
        {
            if (string.IsNullOrWhiteSpace(multilineText)) return string.Empty;
            return Select(multilineText.Replace("\r", string.Empty).Split('\n'), random, string.Empty);
        }

        public static string Select(IReadOnlyList<string> tips, Random random, string previous)
        {
            if (tips == null || tips.Count == 0 || random == null) return string.Empty;
            var valid = new List<string>();
            for (var i = 0; i < tips.Count; i++)
            {
                var tip = tips[i]?.Trim();
                if (!string.IsNullOrEmpty(tip) && !valid.Contains(tip)) valid.Add(tip);
            }
            if (valid.Count == 0) return string.Empty;
            if (valid.Count == 1) return valid[0];
            valid.Remove(previous?.Trim());
            return valid[random.Next(valid.Count)];
        }
    }
}
