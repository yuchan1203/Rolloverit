# Roll Over It 2 agent entrypoint

This file is for coding agents, not for the player or level designer.

Before changing gameplay, scenes, prefabs, or stage data, read:

1. `Docs/Agent/README.md`
2. `Docs/Agent/code_review_2026-08-08.md`
3. The relevant current guide under `Docs/User/`

Treat `Docs/Archive/` as historical evidence only. Do not implement from an archived plan without reconciling it with the current code and assets.

Preserve uncommitted Unity scene and prefab edits. Validate C# through Unity `6000.3.15f1`; a generic `dotnet build` is not authoritative for this project.
