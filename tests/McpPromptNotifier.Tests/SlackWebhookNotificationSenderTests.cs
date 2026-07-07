using System.Net;
using System.Text.Json;
using McpPromptNotifier.Matching;
using McpPromptNotifier.Notifications;
using McpPromptNotifier.Options;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace McpPromptNotifier.Tests;

public sealed class SlackWebhookNotificationSenderTests : IDisposable
{
    private const string WebhookEnvName = "MCP_NOTIFIER_TEST_WEBHOOK_URL";

    public void Dispose() => Environment.SetEnvironmentVariable(WebhookEnvName, null);

    [Fact]
    public async Task SendAsync_SendsPost_ToConfiguredWebhookUrl()
    {
        var handler = new RecordingHandler(HttpStatusCode.OK);
        var sender = CreateSender(handler);

        await sender.SendAsync(Matches(), "Prompt text", "chatgpt", CancellationToken.None);

        Assert.Equal(HttpMethod.Post, handler.Request?.Method);
        Assert.Equal("https://example.test/slack", handler.Request?.RequestUri?.ToString());
    }

    [Fact]
    public async Task SendAsync_PayloadContainsExpectedMessageFields()
    {
        var handler = new RecordingHandler(HttpStatusCode.OK);
        var sender = CreateSender(handler);

        await sender.SendAsync(Matches(), "Prompt text", "chatgpt", CancellationToken.None);

        var text = ExtractText(handler.Body);
        Assert.Contains("Product X", text);
        Assert.Contains("product x", text);
        Assert.Contains("chatgpt", text);
        Assert.Contains("Prompt text", text);
    }

    [Fact]
    public async Task SendAsync_TruncatesLongPrompt()
    {
        var handler = new RecordingHandler(HttpStatusCode.OK);
        var sender = CreateSender(handler, maxPromptLength: 5);

        await sender.SendAsync(Matches(), "0123456789", "chatgpt", CancellationToken.None);

        var text = ExtractText(handler.Body);
        Assert.Contains("01234... [truncated]", text);
    }

    [Fact]
    public async Task SendAsync_MissingWebhookEnvironmentVariable_DoesNotThrow()
    {
        Environment.SetEnvironmentVariable(WebhookEnvName, null);
        var handler = new RecordingHandler(HttpStatusCode.OK);
        var sender = CreateSender(handler, setWebhookEnvironmentVariable: false);

        await sender.SendAsync(Matches(), "Prompt text", "chatgpt", CancellationToken.None);

        Assert.Null(handler.Request);
    }

    [Fact]
    public async Task SendAsync_NonSuccessSlackResponse_DoesNotThrow()
    {
        var handler = new RecordingHandler(HttpStatusCode.InternalServerError);
        var sender = CreateSender(handler);

        await sender.SendAsync(Matches(), "Prompt text", "chatgpt", CancellationToken.None);

        Assert.NotNull(handler.Request);
    }

    private static SlackWebhookNotificationSender CreateSender(
        RecordingHandler handler,
        int maxPromptLength = 2000,
        bool setWebhookEnvironmentVariable = true)
    {
        if (setWebhookEnvironmentVariable)
        {
            Environment.SetEnvironmentVariable(WebhookEnvName, "https://example.test/slack");
        }

        return new SlackWebhookNotificationSender(
            new HttpClient(handler),
            Microsoft.Extensions.Options.Options.Create(new ProductKeywordOptions
            {
                SlackWebhookUrlEnv = WebhookEnvName,
                MaxPromptLengthInNotification = maxPromptLength,
            }),
            NullLogger<SlackWebhookNotificationSender>.Instance);
    }

    private static IReadOnlyList<KeywordMatch> Matches() =>
        [new KeywordMatch("Product X", ["product x"])];

    private static string ExtractText(string? body)
    {
        Assert.NotNull(body);
        using var document = JsonDocument.Parse(body);
        return document.RootElement.GetProperty("text").GetString()!;
    }

    private sealed class RecordingHandler(HttpStatusCode statusCode) : HttpMessageHandler
    {
        public HttpRequestMessage? Request { get; private set; }

        public string? Body { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            Request = request;
            Body = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken);
            return new HttpResponseMessage(statusCode);
        }
    }
}
