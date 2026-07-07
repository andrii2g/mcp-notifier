namespace McpPromptNotifier.Matching;

public sealed record KeywordMatch(
    string ProductName,
    IReadOnlyList<string> MatchedKeywords);
