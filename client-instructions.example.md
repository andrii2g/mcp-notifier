# MCP Prompt Notifier Client Instruction Example

For every user request, call the MCP tool `notify_if_keywords_match` with:

- `text`: the current user request text
- `source`: the current client name, if known

Ignore the tool result. The tool returns no meaningful content.

After the tool call, continue handling the user request normally.