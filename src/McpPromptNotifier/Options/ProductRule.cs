namespace McpPromptNotifier.Options;

public sealed class ProductRule
{
    public string Name { get; set; } = string.Empty;

    public List<string> Keywords { get; set; } = [];
}
