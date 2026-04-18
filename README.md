# MCPJokes

A minimal [Model Context Protocol](https://modelcontextprotocol.io) server written in C# / .NET 10. It exposes a single tool, `GetJoke`, which always returns the fixed string `"I am a fun joke"`.

The server communicates over **stdio**, which is the transport Claude Desktop and Claude Code use for local MCP servers.

## Project structure

```
MCPJokes/
├── MCPJokes.sln              # Visual Studio solution
└── MCPJokes/
    ├── MCPJokes.csproj       # Console app project
    └── Program.cs            # MCP server + JokeTools
```

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download) (or newer)
- An MCP-capable client (Claude Desktop, Claude Code, etc.)

## Build & run

From the solution root:

```bash
dotnet build MCPJokes.sln
dotnet run --project MCPJokes
```

The server starts and waits for MCP JSON-RPC messages on stdin. Running it directly from a terminal is mostly useful for smoke-testing — in normal use the client launches the process.

## The tool

| Name      | Description         | Returns             |
| --------- | ------------------- | ------------------- |
| `GetJoke` | Tells a fun joke.   | `"I am a fun joke"` |

## Attach to Claude Desktop

1. Publish or locate the built DLL (e.g. `MCPJokes/bin/Debug/net10.0/MCPJokes.dll`), or just use `dotnet run`.
2. Open Claude Desktop's config file:
   - **macOS:** `~/Library/Application Support/Claude/claude_desktop_config.json`
   - **Windows:** `%APPDATA%\Claude\claude_desktop_config.json`
3. Add an entry under `mcpServers`:

```json
{
  "mcpServers": {
    "mcpjokes": {
      "command": "dotnet",
      "args": [
        "run",
        "--project",
        "/absolute/path/to/MCPJokes/MCPJokes/MCPJokes.csproj",
        "--no-build"
      ]
    }
  }
}
```

Or, if you prefer running the compiled DLL directly (faster startup):

```json
{
  "mcpServers": {
    "mcpjokes": {
      "command": "dotnet",
      "args": [
        "/absolute/path/to/MCPJokes/MCPJokes/bin/Debug/net10.0/MCPJokes.dll"
      ]
    }
  }
}
```

4. Restart Claude Desktop. Ask it for a joke — it should call `GetJoke` and reply with `"I am a fun joke"`.

## Attach to Claude Code

From any project directory, register the server with the `claude mcp add` command:

```bash
claude mcp add mcpjokes -- dotnet /absolute/path/to/MCPJokes/MCPJokes/bin/Debug/net10.0/MCPJokes.dll
```

Or with `dotnet run`:

```bash
claude mcp add mcpjokes -- dotnet run --project /absolute/path/to/MCPJokes/MCPJokes/MCPJokes.csproj --no-build
```

Verify it registered:

```bash
claude mcp list
```

Then start a Claude Code session and ask for a joke. The `GetJoke` tool will be offered and invoked.

## Troubleshooting

- **`dotnet: command not found`** — ensure the .NET SDK is on your `PATH`, or use an absolute path to the `dotnet` binary in the client config.
- **Server never responds** — MCP uses stdio; the process must not write anything to `stdout` that isn't MCP protocol. Logging in this project is routed to `stderr` via `LogToStandardErrorThreshold = LogLevel.Trace`, which is the correct setup.
- **Changes not picked up** — after editing code, run `dotnet build` and restart the client so it relaunches the server.
