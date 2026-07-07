using McpPromptNotifier.Matching;

namespace McpPromptNotifier.Notifications;

public interface INotificationSender
{
    Task SendAsync(
        IReadOnlyList<KeywordMatch> matches,
        string text,
        string? source,
        CancellationToken cancellationToken);
}
