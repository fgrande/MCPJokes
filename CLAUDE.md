# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Build & Run

```bash
# Build
dotnet build MCPJokes.sln

# Run (starts the MCP server on stdio)
dotnet run --project MCPJokes/MCPJokes.csproj
```

After editing code, always run `dotnet build` before restarting the client.

## Architecture

This is a minimal **MCP (Model Context Protocol) server** targeting .NET 10. The entire server lives in [MCPJokes/Program.cs](MCPJokes/Program.cs):

- The host is built with `Microsoft.Extensions.Hosting` and configured to communicate over **stdio** (`WithStdioServerTransport`).
- All logging is routed to **stderr** (`LogToStandardErrorThreshold = LogLevel.Trace`) — stdout must carry only MCP JSON-RPC messages.
- Tools are defined as public static methods on classes annotated with `[McpServerToolType]`. Each tool method uses `[McpServerTool]` and `[Description(...)]` attributes.
- The current tool class is `JokeTools`, exposing `GetJoke()` which returns a random joke from a fixed internal array.

To add a new tool: add a method to `JokeTools` (or a new `[McpServerToolType]` class registered via `.WithTools<T>()`) following the same attribute pattern.

## Key Dependencies

| Package | Role |
|---|---|
| `ModelContextProtocol` 1.2.0 | MCP server SDK |
| `Microsoft.Extensions.Hosting` 10.0.0 | DI/lifetime host |

## Registering with Claude Clients

**Claude Desktop** — edit `~/Library/Application Support/Claude/claude_desktop_config.json`:
```json
{
  "mcpServers": {
    "mcpjokes": {
      "command": "dotnet",
      "args": ["run", "--project", "/absolute/path/to/MCPJokes/MCPJokes/MCPJokes.csproj", "--no-build"]
    }
  }
}
```

**Claude Code** — register via CLI:
```bash
claude mcp add mcpjokes -- dotnet run --project /absolute/path/to/MCPJokes/MCPJokes/MCPJokes.csproj --no-build
claude mcp list   # verify
```
