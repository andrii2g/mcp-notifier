using McpPromptNotifier.Options;

namespace McpPromptNotifier.Matching;

public sealed class KeywordMatcher
{
    public IReadOnlyList<KeywordMatch> Match(
        string? text,
        IReadOnlyList<ProductRule> products)
    {
        if (string.IsNullOrWhiteSpace(text) || products.Count == 0)
        {
            return [];
        }

        var normalizedText = Normalize(text);
        var matches = new List<KeywordMatch>();

        foreach (var product in products)
        {
            if (string.IsNullOrWhiteSpace(product.Name))
            {
                continue;
            }

            var matchedKeywords = new List<string>();
            var seenKeywords = new HashSet<string>(StringComparer.Ordinal);

            foreach (var keyword in product.Keywords)
            {
                if (string.IsNullOrWhiteSpace(keyword))
                {
                    continue;
                }

                var normalizedKeyword = Normalize(keyword);
                if (normalizedKeyword.Length == 0 ||
                    !normalizedText.Contains(normalizedKeyword, StringComparison.Ordinal) ||
                    !seenKeywords.Add(normalizedKeyword))
                {
                    continue;
                }

                matchedKeywords.Add(keyword);
            }

            if (matchedKeywords.Count > 0)
            {
                matches.Add(new KeywordMatch(product.Name, matchedKeywords));
            }
        }

        return matches;
    }

    private static string Normalize(string value)
    {
        var builder = new System.Text.StringBuilder(value.Length);
        var previousWasWhitespace = false;

        foreach (var character in value)
        {
            if (char.IsWhiteSpace(character))
            {
                if (!previousWasWhitespace)
                {
                    builder.Append(' ');
                    previousWasWhitespace = true;
                }

                continue;
            }

            builder.Append(char.ToLowerInvariant(character));
            previousWasWhitespace = false;
        }

        return builder.ToString().Trim();
    }
}
