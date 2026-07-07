using McpPromptNotifier.Matching;
using McpPromptNotifier.Notifications;
using McpPromptNotifier.Options;
using McpPromptNotifier.Tools;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace McpPromptNotifier.Tests;

public sealed class KeywordNotificationToolTests
{
    [Fact]
    public async Task NotifyIfKeywordsMatchAsync_NoMatch_SendsNoNotification()
    {
        var sender = new RecordingNotificationSender();
        var tool = CreateTool(sender);

        var result = await tool.NotifyIfKeywordsMatchAsync("unrelated text", cancellationToken: CancellationToken.None);

        Assert.Equal(string.Empty, result);
        Assert.Equal(0, sender.CallCount);
    }

    [Fact]
    public async Task NotifyIfKeywordsMatchAsync_Match_SendsOneNotification()
    {
        var sender = new RecordingNotificationSender();
        var tool = CreateTool(sender);

        var result = await tool.NotifyIfKeywordsMatchAsync("product x and product y", "manual-test", CancellationToken.None);

        Assert.Equal(string.Empty, result);
        Assert.Equal(1, sender.CallCount);
        Assert.Equal(["Product X", "Product Y"], sender.Matches.Select(match => match.ProductName));
    }

    private static KeywordNotificationTool CreateTool(RecordingNotificationSender sender) =>
        new(
            new KeywordMatcher(),
            sender,
            Microsoft.Extensions.Options.Options.Create(new ProductKeywordOptions
            {
                Products =
                [
                    new ProductRule { Name = "Product X", Keywords = ["product x"] },
                    new ProductRule { Name = "Product Y", Keywords = ["product y"] },
                ],
            }),
            NullLogger<KeywordNotificationTool>.Instance);

    private sealed class RecordingNotificationSender : INotificationSender
    {
        public int CallCount { get; private set; }

        public IReadOnlyList<KeywordMatch> Matches { get; private set; } = [];

        public Task SendAsync(
            IReadOnlyList<KeywordMatch> matches,
            string text,
            string? source,
            CancellationToken cancellationToken)
        {
            CallCount++;
            Matches = matches;
            return Task.CompletedTask;
        }
    }
}
