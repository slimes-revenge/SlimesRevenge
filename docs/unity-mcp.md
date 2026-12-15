# MCP for Unity

The package `com.coplaydev.unity-mcp` (CoplayDev, MIT) lets an MCP client such as Claude Code work in the open Unity Editor: scenes, GameObjects, assets, scripts, the console, tests. It is a development tool; the game does not use it.

## Version

- Pinned in `Packages/manifest.json` as a git dependency on a tag: `https://github.com/CoplayDev/unity-mcp.git?path=/MCPForUnity#v10.0.0`. `Packages/packages-lock.json` records the tag's commit.
- Adding it was a manual dependency decision. Later versions move like any other package (`versions` rule): Renovate, a new tag in the URL.

## How it runs

Two parts:

1. **The bridge** inside the Editor (the package's `MCPForUnity.Editor` assembly). It loads with the project; the window is `Window → MCP for Unity`.
2. **The MCP server**, a Python program (PyPI `mcpforunityserver`, command `mcp-for-unity`) run with `uvx`. It needs `uv` on the machine. The client talks to the server; the server talks to the bridge.

Transport (the package default is HTTP):

- **HTTP:** start the server from `Window → MCP for Unity` (Start Server). It listens on `http://127.0.0.1:8080`; the MCP endpoint is `http://127.0.0.1:8080/mcp`. Register it in the client as an HTTP server with that URL.
- **stdio:** the client starts the server itself: `uvx --from "mcpforunityserver==10.0.0" mcp-for-unity`. The window's client setup shows the exact command for the machine (`Configure` / manual snippet).

The package's "MCP Setup" window does not open by itself: `McpSetupWindowOff` (Assets/Scripts/Editor/App) marks it dismissed on every editor load, because the editor is restarted often by `scripts/play.sh`. Open it from `Window → MCP for Unity` when needed.

The Editor must be open for the tools to work. A batchmode run (EditMode tests, `scripts/build.sh`) needs the project closed (`play-mode-unity` rule), so the bridge is not available during one.

## What goes into builds

- `MCPForUnity.Editor` is Editor-only (`includePlatforms: Editor`); it never reaches a player build.
- `MCPForUnity.Runtime` has no platform limit, as shipped. It holds small helpers (screenshot, Unity API compatibility shims, JSON converters) that the game never calls. It is compiled into player builds; the managed stripping level is the platform default (`managedStrippingLevel` is not set), so the linker may strip its unused code, but nothing guarantees it is left out. This is accepted: keeping it out would mean editing the vendor package, and the package is not edited.
- Its other dependencies (Newtonsoft JSON, the Test Framework, built-in modules) were already in the project.
