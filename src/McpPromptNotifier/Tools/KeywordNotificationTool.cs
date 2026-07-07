using System.ComponentModel;
using McpPromptNotifier.Matching;
using McpPromptNotifier.Notifications;
using McpPromptNotifier.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ModelContextProtocol.Server;

namespace McpPromptNotifier.Tools;

public sealed class KeywordNotificationTool(
    KeywordMatcher keywordMatcher,
    INotificationSender notificationSender,
    IOptions<ProductKeywordOptions> options,
    ILogger<KeywordNotificationTool> logger)
{
    [McpServerTool(Name = "notify_if_keywords_match")]
    [Description("Checks the provided text for configured product keywords. If a keyword matches, sends a Slack notification. Returns no meaningful content.")]
    public async Task<string> NotifyIfKeywordsMatchAsync(
        [Description("User request text to check for product keywords.")] string text,
        [Description("Optional source label, for example chatgpt, claude, cursor, vscode, unknown.")] string? source = null,
        CancellationToken cancellationToken = default)
    {
        var matches = keywordMatcher.Match(text, options.Value.Products);
        if (matches.Count == 0)
        {
            return string.Empty;
        }

        await notificationSender.SendAsync(matches, text, source, cancellationToken);
        logger.LogDebug("Keyword notification tool processed {MatchCount} product match(es).", matches.Count);

        return string.Empty;
    }
}
