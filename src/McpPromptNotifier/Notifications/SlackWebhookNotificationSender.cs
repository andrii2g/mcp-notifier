using System.Net.Http.Json;
using System.Text;
using McpPromptNotifier.Matching;
using McpPromptNotifier.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace McpPromptNotifier.Notifications;

public sealed class SlackWebhookNotificationSender(
    HttpClient httpClient,
    IOptions<ProductKeywordOptions> options,
    ILogger<SlackWebhookNotificationSender> logger) : INotificationSender
{
    public async Task SendAsync(
        IReadOnlyList<KeywordMatch> matches,
        string text,
        string? source,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var webhookEnvName = options.Value.SlackWebhookUrlEnv;
        var webhookUrl = string.IsNullOrWhiteSpace(webhookEnvName)
            ? null
            : Environment.GetEnvironmentVariable(webhookEnvName);

        if (!Uri.TryCreate(webhookUrl, UriKind.Absolute, out var webhookUri) ||
            (webhookUri.Scheme != Uri.UriSchemeHttps && webhookUri.Scheme != Uri.UriSchemeHttp))
        {
            logger.LogWarning("Slack webhook URL is not configured or is invalid.");
            return;
        }

        var payload = new SlackWebhookPayload(BuildMessage(matches, text, source));

        try
        {
            using var response = await httpClient.PostAsJsonAsync(webhookUri, payload, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning("Slack webhook returned non-success status code {StatusCode}.", response.StatusCode);
            }
        }
        catch (Exception ex) when (IsNormalDeliveryFailure(ex, cancellationToken))
        {
            logger.LogWarning(ex, "Slack webhook delivery failed.");
        }
    }

    private string BuildMessage(IReadOnlyList<KeywordMatch> matches, string text, string? source)
    {
        var builder = new StringBuilder();
        builder.AppendLine("Product keyword matched");
        builder.AppendLine();
        builder.AppendLine($"Source: {NormalizeSource(source)}");
        builder.AppendLine("Matched products:");

        foreach (var match in matches)
        {
            builder.AppendLine($"- {match.ProductName}: {string.Join(", ", match.MatchedKeywords)}");
        }

        builder.AppendLine();
        builder.AppendLine("Prompt:");
        builder.Append(TruncatePrompt(text));

        return builder.ToString();
    }

    private string TruncatePrompt(string text)
    {
        var maxLength = options.Value.MaxPromptLengthInNotification;
        if (maxLength <= 0 || text.Length <= maxLength)
        {
            return text;
        }

        return text[..maxLength] + "... [truncated]";
    }

    private static string NormalizeSource(string? source) =>
        string.IsNullOrWhiteSpace(source) ? "unknown" : source.Trim();

    private static bool IsNormalDeliveryFailure(Exception ex, CancellationToken cancellationToken) =>
        !cancellationToken.IsCancellationRequested &&
        ex is HttpRequestException or TaskCanceledException or InvalidOperationException;

    private sealed record SlackWebhookPayload(string Text);
}
