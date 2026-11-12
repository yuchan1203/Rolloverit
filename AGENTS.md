# Roll Over It 2 agent entrypoint

This file is for coding agents, not for the player or level designer.

Before changing the project, read:

1. `Docs/Agent/README.md`
2. `Docs/Agent/pipeline.md` (ops checklist: MCP, CLI, Git, folders)
3. `Docs/Agent/ci.md` for CI behavior

Use the current code and assets as the source of truth; old plans, snapshots, and archive documents have been removed.

Preserve uncommitted Unity scene and prefab edits. Validate C# through Unity `6000.3.22f1`; a generic `dotnet build` is not authoritative for this project.

When a Unity Editor is open for this project and `unity status` shows state `ready`, drive scenes, GameObjects, prefabs, and assets with `unity command` (or the Unity MCP server) instead of hand-editing YAML. Project MCP config is `.cursor/mcp.json`. The CLI skill is `.cursor/rules/unity-cli.mdc`.

## Work log

When a task that changes the project is finished, append one entry to `Docs/Agent/work_log.md` in the same change set. Do not rewrite older entries. Follow the template at the top of that file.

Keep `Docs/Agent/pipeline.md` as the ops checklist.
