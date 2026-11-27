# visland Taiwan API 13 maintenance

## Lineage

- Upstream: <https://github.com/awgil/ffxiv_visland> (remote `origin`, default branch `master`).
- Base: `f7f40e179925ae9ef49154f285b6c500477df297` ("Update publish.yml", tag `v0.0.0.137`, committed 2025-08-09). At this commit `ffxiv_visland/visland.csproj` uses `Dalamud.NET.Sdk/13.0.0` and `Version` 0.0.0.0; `ffxiv_visland/visland.json` declares `DalamudApiLevel` 11; `ffxiv_visland/packages.lock.json` resolves `DalamudPackager` 12.0.0.
- Evidence: the next upstream commit moving `Dalamud.NET.Sdk` is `b125ffd8f31575c26e355fe7e8e6008a2daffa4f` ("api14", 2025-12-18), whose first parent is the base. It moves the SDK from `13.0.0` to `14.0.0`.
- Submodule: `AutoRetainerAPI` pinned at `7df858a217262b63def020220b4a1fe1471570b8`, unmodified.
- Other remotes compared: none.
- Local commits on `api13`: none.

## Changes

All uncommitted.

- `ffxiv_visland/Workshop/WorkshopItemNames.cs` (new, untracked): a table of Overseas Casuals bot item names keyed by `MJICraftworksObject` row ID (1 to 81), with `BotName` and `BuildBotNameIndex`. Why, per the comment in `WorkshopOCImport.cs`: OC recommendations use English names, the Taiwan client ships no English `Item` sheet, and row IDs are language-independent.
- `ffxiv_visland/Workshop/WorkshopOCImport.cs`: builds `_botNames` from `WorkshopItemNames` instead of the `Item` sheet in `ClientLanguage.English`; the `/favors` command takes names from `WorkshopItemNames.BotName` instead of the English `MJICraftworksObject` sheet; the recommendation table shows the client-language item name, falling back to the bot name when it is empty. Drops the unused `_craftIds` field and the `Dalamud.Game` and `Lumina.Data` usings. Why: as above.
- `ffxiv_visland/Workshop/WorkshopDebug.cs`, `ffxiv_visland/Workshop/WorkshopSolver.cs`, `ffxiv_visland/Workshop/WorkshopUtils.cs`: replace `Service.LuminaRow<T>` (English sheet) and `GetExcelSheet<MJICraftworksObject>(Language.English)` with client-language reads (`GetExcelSheet<T>()?.GetRowOrDefault(...)`) for `MJICraftworksObject`, `MJIItemPouch`, `MJICraftworksPopularity` and `CycleTime`. In `WorkshopDebug.DrawPopularity` and `WorkshopUtils.CurrentWeek` a missing row now throws `InvalidOperationException` naming the row. Why for these sheets beyond the missing English `Item` sheet: Not recorded.
- `ffxiv_visland/visland.json`: `DalamudApiLevel` 11 to 13, matching `Dalamud.NET.Sdk/13.0.0`. Why it was needed for the packaged manifest: Not recorded.
- `ffxiv_visland/packages.lock.json`: `DalamudPackager` 12.0.0 to 13.0.0 (requested and resolved, with its content hash). Why: Not recorded.

## Build and package

Build command: Not recorded.

Last verified build: Not recorded.

Deployed copy (manifest file dated 2026-08-02):

- `DalamudApiLevel`: 13.
- `AssemblyVersion`: 0.0.0.137, matching the base tag.
- Whether it was built with the changes above: Not recorded.

## Runtime verification

Confirmed in game: Not recorded.

Pending in the Taiwan client:

- Plugin load.
- Workshop OC recommendation import and the `/favors` command.
- Granary and `ffxiv_visland/Helpers/Coords.cs`, which still read English sheets.

## Rebase policy

The base is the first parent of the API 14 transition `b125ffd`, so no newer upstream `master` revision stays on API 13. Take a later upstream fix only as an individual cherry-pick that keeps `Dalamud.NET.Sdk/13.0.0`, and keep `AutoRetainerAPI` at the pinned commit unless the cherry-pick needs otherwise. Carry the changes above across any rebuild of the branch. Before replacing or rebasing, list local commits with `git log --oneline HEAD --not --remotes`.
