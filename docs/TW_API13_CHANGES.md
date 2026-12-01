# visland Taiwan API 13 maintenance

## Lineage

- Upstream: <https://github.com/awgil/ffxiv_visland> (remote `upstream`, default branch `master`). The fork is remote `origin`.
- Base: `f7f40e179925ae9ef49154f285b6c500477df297` ("Update publish.yml", tag `v0.0.0.137`, committed 2025-08-09). At this commit `ffxiv_visland/visland.csproj` uses `Dalamud.NET.Sdk/13.0.0` and `Version` 0.0.0.0; `ffxiv_visland/visland.json` declares `DalamudApiLevel` 11; `ffxiv_visland/packages.lock.json` resolves `DalamudPackager` 12.0.0.
- Evidence: the next upstream commit moving `Dalamud.NET.Sdk` is `b125ffd8f31575c26e355fe7e8e6008a2daffa4f` ("api14", 2025-12-18), whose first parent is the base. It moves the SDK from `13.0.0` to `14.0.0`.
- Submodule: `AutoRetainerAPI` pinned at `7df858a217262b63def020220b4a1fe1471570b8`, unmodified.
- Other remotes compared: none.
- Local commits on `api13`: `5fec1cc` (the changes below) and the record commits.

## Changes

- Gathering displays the stored `Unnamed Route` name in the sidebar and the active route status so it can be used with `/visland exec`. Route execution states are translated where the status is drawn.

Committed in `5fec1cc`.

- `ffxiv_visland/Workshop/WorkshopItemNames.cs` (new): a table of Overseas Casuals bot item names keyed by `MJICraftworksObject` row ID (1 to 81), with `BotName` and `BuildBotNameIndex`. Why, per the comment in `WorkshopOCImport.cs`: OC recommendations use English names, the Taiwan client ships no English `Item` sheet, and row IDs are language-independent.
- `ffxiv_visland/Workshop/WorkshopOCImport.cs`: builds `_botNames` from `WorkshopItemNames` instead of the `Item` sheet in `ClientLanguage.English`; the `/favors` command takes names from `WorkshopItemNames.BotName` instead of the English `MJICraftworksObject` sheet; the recommendation table shows the client-language item name, falling back to the bot name when it is empty. Drops the unused `_craftIds` field and the `Dalamud.Game` and `Lumina.Data` usings. Why: as above.
- `ffxiv_visland/Workshop/WorkshopDebug.cs`, `ffxiv_visland/Workshop/WorkshopSolver.cs`, `ffxiv_visland/Workshop/WorkshopUtils.cs`: replace `Service.LuminaRow<T>` (English sheet) and `GetExcelSheet<MJICraftworksObject>(Language.English)` with client-language reads (`GetExcelSheet<T>()?.GetRowOrDefault(...)`) for `MJICraftworksObject`, `MJIItemPouch`, `MJICraftworksPopularity` and `CycleTime`. In `WorkshopDebug.DrawPopularity` and `WorkshopUtils.CurrentWeek` a missing row now throws `InvalidOperationException` naming the row. Why for these sheets beyond the missing English `Item` sheet: Not recorded.
- `ffxiv_visland/visland.json`: `DalamudApiLevel` 11 to 13, matching `Dalamud.NET.Sdk/13.0.0`. Why it was needed for the packaged manifest: Not recorded.
- `ffxiv_visland/packages.lock.json`: `DalamudPackager` 12.0.0 to 13.0.0 (requested and resolved, with its content hash). Why: Not recorded.
- Traditional Chinese (Taiwan) interface localization: added `ffxiv_visland/Loc.cs` and embedded `ffxiv_visland/Localization/zh-TW.json` (209 catalog entries) in `ffxiv_visland/visland.csproj`; `Loc.Init` and `Loc.Dispose` in `ffxiv_visland/Plugin.cs`. Window titles, tabs, labels, tooltips, help markers, chat messages and the `/visland` help text in `Plugin.cs`, `Export/`, `Farm/`, `Gathering/`, `Granary/`, `Pasture/`, `Workshop/` and `Helpers/Utils.cs` go through `Loc.T`/`Loc.F`, which translate only while Dalamud's `UiLanguage` is `tw`; `Helpers/UICombo.EnumString` passes `[Description]` texts through `Loc.T`. Hard-coded: `Punchline` and `Description` in `ffxiv_visland/visland.json`. The string audit is `docs/zh-TW-inventory.tsv`.
- `ffxiv_visland/Plugin.cs`: the constructor registers `CheckIPC` with ECommons' `DalamudReflector` after `Service.Init`, not before. ECommons calls it from its first `Framework.Update` after registration, and when that ran before `Service.Init` had injected `Service.Interface`, `NavmeshIPC.Init` threw `NullReferenceException` at its first `GetIpcSubscriber`. Upstream has since rewritten this constructor and no longer has the code.
- Traditional Chinese, gap round: the Gathering window's route sidebar draws the stored group name `Ungrouped` through `Loc.T` (「未分組」) in `ffxiv_visland/Gathering/GatherWindow.cs`; the stored value stays English.
- Traditional Chinese kept-English decisions (2026-12-01): replaced `multi mode` (`多角色模式`), `Preferred Character` (`偏好角色`), `Teleport to FC` (`傳送至公會`) and `Isleworks` (`海島`) in `ffxiv_visland/Localization/zh-TW.json`; drew the stored default route name `Unnamed Route` as `未命名路線` via `DisplayRouteName` in `GatherWindow.cs` while keeping the stored config value English.

## Build and package

Build command, run from the repository root:

```bash
dotnet restore ffxiv_visland/visland.csproj --locked-mode "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
dotnet build ffxiv_visland/visland.csproj -c Release --no-restore "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo -p:Version=0.0.0.137 -p:AssemblyVersion=0.0.0.137 -p:FileVersion=0.0.0.137
```

Last verified build: 2026-11-29, commit `0b59365f5`, through `scripts/build_plugins.py` in the home repo:

- `DalamudApiLevel`: 13.
- `AssemblyVersion`: 0.0.0.137 in the DLL, upstream's release tag `v0.0.0.137`, which points at the base; upstream's CI passes the tag as `AssemblyVersion`. The published manifest says 0.0.0.13701 (Taiwan patch 1; see the home repo's `AGENTS.md`, Registry).
- Package: `.local/packages/ffxiv_visland/latest.zip` in the home repo, the build's `ffxiv_visland/bin/Release/visland/latest.zip` with that manifest version.
- `latest.zip` SHA-256: `3a3e26c57182b800587f6af6c28d48292712d687b21e052fa341532854b3c6b1`.

Earlier deployed copy (manifest file dated 2026-08-02; not redeployed on 2026-11-27):

- `DalamudApiLevel`: 13.
- `AssemblyVersion`: 0.0.0.137, matching the base tag.
- Whether it was built with the changes above: Not recorded.

## Runtime verification

- Pending in-game check: Under `tw` and English, add a default route, give it a waypoint and run `/visland exec Unnamed Route`. Check the sidebar and active route status for `Unnamed Route`. While running a route, check that states such as `Pathfinding` and `Moving` display in Chinese under `tw` and use the upstream names in English.

Confirmed in game: Not recorded.

Pending in the Taiwan client:

- Plugin load.
- Workshop OC recommendation import and the `/favors` command.
- Granary and `ffxiv_visland/Helpers/Coords.cs`, which still read English sheets.
- With Dalamud language `tw`, the Gathering window's route sidebar shows the group 「未分組」 for routes without a group, and routes still list under it; in English it shows `Ungrouped`.
- Kept-English decisions: with Dalamud language `tw`, verify a newly created route shows `未命名路線` in the sidebar/status (while saved as `Unnamed Route`), AutoRetainer help marker shows `多角色模式`/`偏好角色`/`傳送至公會`, and OC importer help shows `海島`; switch to English and verify all revert to English.
- With Dalamud language `tw`: the Gathering, Workshop, Granary, Pasture, Farm and Exports windows, their combos (Auto Collect, Auto Reassign), the route editor context menu, the `/visland` help text and the chat errors (route import, OC import) show Traditional Chinese; after switching Dalamud to English they show English again.

## Rebase policy

The base is the first parent of the API 14 transition `b125ffd`, so no newer upstream `master` revision stays on API 13. Take a later upstream fix only as an individual cherry-pick that keeps `Dalamud.NET.Sdk/13.0.0`, and keep `AutoRetainerAPI` at the pinned commit unless the cherry-pick needs otherwise. Carry the changes above across any rebuild of the branch. Before replacing or rebasing, list local commits with `git log --oneline HEAD --not --remotes`.
