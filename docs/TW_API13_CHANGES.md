# NoClippy Taiwan API 13 maintenance

## Lineage

- Upstream: <https://github.com/UnknownX7/NoClippy> (remote `upstream`, default branch `master`). The fork is <https://github.com/EnderWolf50/NoClippy> (remote `origin`), default branch `api13`.
- Base: `d32ae7af7d76b630eb1ab92f8d36260d6dd0080c` (tag `v0.5.0.19`, "Bump version", 2025-08-09). At this commit `NoClippy.csproj` uses `Dalamud.NET.Sdk/13.0.0`, `net9.0-windows`, `Version` `0.5.0.19`, and lockfile restore with `DalamudPackager` 13.0.0.
- Evidence: the next upstream commit moving `Dalamud.NET.Sdk` is `a0fead8e29f817272a411afe390fc09688e4ec47` ("API14 Update (#71)", 2025-12-20), whose first parent is the base. It moves the SDK from `Dalamud.NET.Sdk/13.0.0` to `Dalamud.NET.SDK/14.0.1`.
- Submodules: none.
- Other remotes compared: `reference`, <https://github.com/cycleapple/NoClippy> branch `api13-tw`. Its merge base with upstream is this same base, and its one commit since then, `934ab0f` ("Localize NoClippy interface for zh-TW"), translates the interface and manifest text and raises `Version` to `0.5.0.20`. It changes no signature, offset, hook, or game-data handling, so none of it is ported.

## Changes

- Traditional Chinese (Taiwan) interface localization: added `Loc.cs`, embedded `Localization/zh-TW.json` (42 catalog entries) in `NoClippy.csproj`, recorded the string audit in `docs/zh-TW-inventory.tsv`, and wrapped player-facing UI/chat/error strings in `NoClippy.cs`, `ConfigUI.cs`, `Modules/AnimationLock.cs`, `Modules/Logging.cs`, `Modules/Stats.cs`, and `Modules/StatusPrediction.cs` with `Loc.T`/`Loc.F` (active only when Dalamud's `UiLanguage == "tw"`, falling back to English otherwise). Hard-coded the three strings the catalog cannot reach: the `[HelpMessage]` attribute argument in `NoClippy.cs` and `Punchline`/`Description` in `NoClippy.json`.
- Traditional Chinese, gap round: the `/noclippy` `[HelpMessage]` is English again (the pilot had hard-coded the Chinese, which an English Dalamud also showed) and `DalamudApi.cs` passes it through `Loc.T` when it registers the command; `Loc.Init` now runs before `DalamudApi.Initialize` so the catalog is ready then. The Log Chat Type combo in `Modules/Logging.cs` maps each `XivChatType` to a `Loc.T` literal (the enum name, as before, is the English text; IDs stay stable with `###<type>`), with channel names from the Taiwan chat log filter rows.
- Traditional Chinese, review fixes: the Log Chat Type selectables in `Modules/Logging.cs` have upstream's IDs again (the enum name, no `###<type>` suffix); `ChatTypeName` returns `Loc.Label`, so the English is unchanged and under `tw` the ID stays the enum name.
- Traditional Chinese kept-English decisions (2026-12-01): replaced `AnimationLock` with `硬直` in `Localization/zh-TW.json` (`Error in AnimationLock Module` → `硬直模組發生錯誤`).

## Build and package

`$DALAMUD_HOME` (machine-local environment variable) points at the Taiwan Dalamud API 13 injector directory. The commands pass it explicitly as `DalamudLibPath`.

Build command, run from the repository root:

```bash
dotnet restore NoClippy.csproj --locked-mode "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
dotnet build NoClippy.csproj -c Release --no-restore "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
```

Last verified build: 2026-11-27, source identical to the base `d32ae7af7`:

- `DalamudApiLevel`: 13.
- `AssemblyVersion`: 0.5.0.19.
- Package: `bin/Release/NoClippy/latest.zip`.
- `latest.zip` SHA-256: `97fade16e22105d57c9b49c541198724381857cc8dfe7430e19d27531d859d6f`.

The build emits 11 `CS0618` warnings for the obsolete `IClientState.LocalPlayer` and no errors.

Signature scan against the Taiwan `ffxiv_dx11.exe` (`python scripts/sigscan.py NoClippy` from the home repo, 2026-11-27): all 5 patterns in `Game.cs` lines 122 to 126 match exactly once. All five are mandatory: `Game.Initialize` resolves them through `SigScanner.ScanText` or `ScanModule`, which throw when a pattern is missing.

## Runtime verification

Confirmed in game: none.

Pending in the Taiwan client:

- With Dalamud's language `tw` at load, the `/noclippy` help in `/xlhelp` and the plugin installer is Traditional Chinese, and the Logging tab's Log Chat Type combo lists 說話, 默語 and the rest and still sends the log to the chosen channel; with English at load both show English.
- Load and reload NoClippy; the seven hooks in `Game.Initialize` construct without error (five from signatures, two from the Taiwan Dalamud's FFXIVClientStructs `ActionManager.MemberFunctionPointers`).
- `/noclippy` opens the configuration window, and `/noclippy on`, `off` and `dry` print their messages.
- Animation lock reduction applies while weaving, and the configuration window's total reduced time rises.
- Encounter stats log clips and wasted GCD time after combat, which exercises the hard-coded `ActionManager` offsets in `Structures/ActionManager.cs`.
- With Dalamud language set to `tw`, open `/noclippy` and verify the configuration window (labels, tooltips, status summary) and `/noclippy` chat output (`on`, `off`, `dry`, `help`) display in Traditional Chinese; then switch Dalamud to English and verify the config window and chat output revert to English.
- Log Chat Type combo after the review fixes: in English it lists the enum names exactly as upstream; under `tw` the translated names, and picking one still saves that channel.
- Kept-English decisions: with Dalamud language `tw`, verify the AnimationLock module error message reads `硬直模組發生錯誤` (and `Error in AnimationLock Module` under English).

## Rebase policy

Do not fast-forward `api13` across the API 14 transition `a0fead8`; the base is its first parent, so no newer upstream revision stays on API 13. Later upstream commits (`5436ea0` "Swap to SendPacket function", `9f88cc8` "Switch known hooks over to CS", `3f4b377` "Fix ActionManager offsets") target the newer game and API: review and cherry-pick one only after its signatures and offsets are scanned against the Taiwan executable and it builds against the Taiwan Dalamud.
