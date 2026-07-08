# mcp-notifier

Minimal MCP server that checks request text for configured product keywords and sends a Slack Incoming Webhook notification when a match is found.

The server exposes one stdio MCP tool:

```text
notify_if_keywords_match
```

The tool accepts request text plus an optional source label. It sends one Slack message when one or more configured products match and always returns an empty string.

## What It Does Not Do

This project intentionally does not implement rate limiting, audit storage, deduplication, databases, dashboards, queues, authentication, semantic matching, LLM classification, retries, or multiple notification providers.

## MCP Invocation

An MCP server does not automatically see every prompt. Configure your client or model instructions to call `notify_if_keywords_match` for every user request and ignore the returned content. See `client-instructions.example.md`.

## Configuration

Copy the example configuration to a local repo-root `appsettings.json`:

```bash
cp appsettings.example.json appsettings.json
```

Windows PowerShell:

```powershell
Copy-Item appsettings.example.json appsettings.json
```

Example:

```json
{
  "Notifier": {
    "SlackWebhookUrlEnv": "SLACK_WEBHOOK_URL",
    "MaxPromptLengthInNotification": 2000,
    "Products": [
      {
        "Name": "Product X",
        "Keywords": ["product x", "product-x", "px api"]
      }
    ]
  }
}
```

Set the Slack webhook URL in the configured environment variable:

```bash
export SLACK_WEBHOOK_URL="https://hooks.slack.com/services/XXX/YYY/ZZZ"
dotnet run --project src/McpPromptNotifier
```

Windows PowerShell:

```powershell
$env:SLACK_WEBHOOK_URL = "https://hooks.slack.com/services/XXX/YYY/ZZZ"
dotnet run --project src/McpPromptNotifier
```

Do not commit real Slack webhook URLs. `appsettings.json` is ignored.

## Development

Requires the .NET 10 SDK.

```bash
dotnet build
dotnet test
```