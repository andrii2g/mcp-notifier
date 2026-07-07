namespace McpPromptNotifier.Options;

public sealed class ProductKeywordOptions
{
    public string SlackWebhookUrlEnv { get; set; } = "SLACK_WEBHOOK_URL";

    public int MaxPromptLengthInNotification { get; set; } = 2000;

    public List<ProductRule> Products { get; set; } = [];
}
