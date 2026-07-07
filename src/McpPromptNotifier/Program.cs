using McpPromptNotifier.Matching;
using McpPromptNotifier.Notifications;
using McpPromptNotifier.Options;
using McpPromptNotifier.Tools;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

builder.Configuration
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false)
    .AddEnvironmentVariables();

builder.Services.Configure<ProductKeywordOptions>(
    builder.Configuration.GetSection("Notifier"));

builder.Services.AddSingleton<KeywordMatcher>();
builder.Services.AddHttpClient<INotificationSender, SlackWebhookNotificationSender>();

builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithTools<KeywordNotificationTool>();

await builder.Build().RunAsync();
