# visland Taiwan API 13 branch

`api13` keeps awgil/ffxiv_visland at its last Dalamud API 13 revision for the Taiwan client (game 7.3), plus the changes in `docs/TW_API13_CHANGES.md`. Read that record before changing this branch.

## Invariants

- `Service.LuminaSheet` and `Service.LuminaRow` (`ffxiv_visland/Service.cs`) read sheets in `Language.English`, and the Taiwan client ships no English `Item` sheet. New code reads sheets in the client language (`Service.LuminaGameData.GetExcelSheet<T>()`). `ffxiv_visland/Granary/` and `ffxiv_visland/Helpers/Coords.cs` still call the English helpers.
