# Roll Over It 2 agent entrypoint

This file is for coding agents, not for the player or level designer.

Before changing gameplay, scenes, prefabs, or stage data, read:

1. `Docs/Agent/README.md`
2. `Docs/Agent/pipeline.md` (ops checklist: MCP, CLI, Git, folders)
3. `Docs/Agent/phase_5_implementation_plan.md` only as the closed Phase 5 plan of record
4. `Docs/Agent/phase_5_1_verification.md` and `Docs/Agent/phase_5_3_verification.md` for the 2026-08-21 live facts
5. `Docs/Agent/phase_4_implementation_plan.md` only as the Phase 4 plan of record
6. `Docs/Agent/phase_3_status_report.md` as a snapshot (counts may be stale)
7. `Docs/Agent/code_review_2026-08-08.md` for still-open P2 items
8. The relevant current guide under `Docs/User/`

Treat `Docs/Archive/` as historical evidence only. Do not implement from an archived plan without reconciling it with the current code and assets.

Preserve uncommitted Unity scene and prefab edits. Validate C# through Unity `6000.3.15f1`; a generic `dotnet build` is not authoritative for this project.

When a Unity Editor is open for this project and `unity status` shows state `ready`, drive scenes, GameObjects, prefabs, and assets with `unity command` (or the Unity MCP server) instead of hand-editing YAML. Project MCP config is `.cursor/mcp.json`. The CLI skill is `.cursor/rules/unity-cli.mdc`.

## Work log

When a task that changes the project is finished, append one entry to `Docs/Agent/work_log.md` in the same change set. Do not rewrite older entries. Follow the template at the top of that file.

If User-facing editor steps changed, update `Docs/User/` in the same change set.

If the overall snapshot of remaining work changed, add a later phase report rather than reopening `phase_5_implementation_plan.md` or silently contradicting `phase_3_status_report.md`. Keep `Docs/Agent/pipeline.md` as the ops checklist.
