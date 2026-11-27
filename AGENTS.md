# NoClippy Taiwan API 13 branch

`api13` keeps UnknownX7/NoClippy at its last Dalamud API 13 revision for the Taiwan client (game 7.3), plus the changes in `docs/TW_API13_CHANGES.md`. Read that record before changing this branch.

## Invariants

- `Game.cs` hooks five functions through hard-coded byte signatures in `Game.Initialize`, and `Structures/ActionManager.cs` reads `ActionManager` fields at hard-coded offsets. Both are tied to the game binary, not the Dalamud API: never copy a signature or offset from a newer upstream revision without scanning the Taiwan `ffxiv_dx11.exe` first.
