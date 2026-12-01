# Saucy Taiwan API 13 maintenance

## Lineage

- Upstream: <https://github.com/PunishXIV/Saucy> (remote `upstream`, default branch `master`). The fork is EnderWolf50/Saucy (remote `origin`).
- Base: `8e8d59494a2f9030e326eb6d86e438d620fa1dbf` ("Update command and version bump", 2025-08-15). No tag. At this commit `Saucy/Saucy.csproj` targets `net9.0-windows` with `DalamudPackager` 13.0.0 and `ECommons` 3.0.1.7 from NuGet, `Version` 1.4.2.7, and `Saucy/Saucy.json` declares `DalamudApiLevel` 13.
- Evidence: the next upstream commit, `96371d168a19e749708ca3514c3c7a6513b2bc63` ("7.4", 2025-12-19), has the base as its first parent. It moves the target framework to `net10.0-windows7.0`, `DalamudPackager` to 14.0.1, `ECommons` to 3.1.0.5, `DalamudApiLevel` to 14, and the `PunishLib` submodule to `4d1cd3d`. No newer upstream revision stays on API 13.
- Submodules: `PunishLib` at `3a46b5f87d8381fecfbbb03f2a03f5362232bc7a` (PunishXIV/PunishLib). `.gitmodules` still lists `ECommons`, but the base tree has no `ECommons` gitlink; ECommons comes from NuGet.
- Other remotes compared: `reference` (cycleapple/Saucy, branch `api13-tw`, tip `5c751d1996e4af2def66df9b6c3bad1fcee194f6`), whose merge base with upstream is this same base. Its three commits were sorted as follows:
  - `83e748f` ("fix: build Saucy API13 with valid null checks") rewrites two null-conditional assignments in `Saucy/TripleTriad/TriadBuddy/data/GameDataLoader.cs` and `Saucy/TripleTriad/TriadBuddy/plugin/SolverPreGameDecks.cs`. Not ported: the base builds as is with .NET SDK 10.0.401, and the rewrite does not change behaviour.
  - `a79b1c5` (version 1.4.2.8): version bump, not ported.
  - `5c751d1` ("Localize Saucy interface for zh-TW"): interface translation in `Saucy/PluginUI.cs`, `Saucy/OutOnALimb/LimbManager.cs`, `Saucy/OtherGames/AnyWayTheWindBlows.cs`, `Saucy/TripleTriad/TriadBuddy/assets/loc/zh.json`, the `Saucy/Saucy.json` texts, an embedded-resource entry for the TriadBuddy loc files in `Saucy/Saucy.csproj`, and version 1.4.2.9. Not ported. Its Out on a Limb difficulty combo replaces `ImGuiEx.EnumCombo` with a translated `ImGui.Combo`, which is part of the translation.
  - The reference does not handle the Out on a Limb payout prompt below.

## Changes

- `Saucy/OutOnALimb/LimbManager.cs`: `HandleYesno` picks its payout regex by `ClientState.ClientLanguage` and threw `ArgumentOutOfRangeException` for any other language. The Taiwan runtime reports `ClientLanguage.TraditionalChinese` (7), so the Out on a Limb double-down dialog failed on every frame it was open. Added `ClientLanguage.TraditionalChinese => @"挑戰成功後能夠獲得的金碟幣：([0-9]+)"`. The phrase is the Taiwan text of `Addon` rows 9329 and 9333 (the double-down prompt, with and without the time line), and no other Taiwan sheet row contains it. The raw macro is `[挑戰成功後能夠獲得的金碟幣：<num(lnum3)> ⇒ <num(lnum4)>]` in row 9329, so the first number is the current payout, as in the Japanese `ダブルアップ成功後の獲得MGP：… ⇒ …` that upstream's `MGP.([0-9]+)` reads. Other languages behave as upstream.
- Traditional Chinese interface (catalog route): `Saucy/Loc.cs` (from the home repo's `scripts/zh_tw/template/Loc.cs`) is initialised in the `Saucy` constructor and disposed in `Dispose`, and `Saucy/Localization/zh-TW.json` (92 entries, from `docs/zh-TW-inventory.tsv`) is embedded through `Saucy/Saucy.csproj`. Visible literals in `Saucy/PluginUI.cs`, `Saucy/Saucy.cs` (command help and chat messages), `Saucy/OutOnALimb/LimbManager.cs` and `Saucy/OtherGames/AnyWayTheWindBlows.cs` go through `Loc.T`/`Loc.F`, which return Chinese only while Dalamud's language is `tw`. Hard-coded: the `Saucy/Saucy.json` `Punchline` and `Description`. The TriadBuddy windows under `Saucy/TripleTriad/TriadBuddy/plugin/` and their own `Localization` loader stay untranslated: `TriadBuddyPlugin.Plugin`, which creates them, is never constructed in Saucy. Game names (minigames, Gold Saucer, MGP, deck, Log Out) are the Taiwan sheet texts cited in the inventory.
- `Saucy/Saucy.json`: `IconUrl` is `https://s3.puni.sh/media/plugin/7/icon-bl3wub19h2u.png`, upstream's since `b5251b0` (2026-06-07, after the base). The base's `https://love.puni.sh/resources/saucy.png` now redirects to the JSON plugin list at `https://puni.sh/api/plugins`, so the plugin installer logged `Could not load icon for Saucy` and showed no icon.
- Out on a Limb difficulty names (2026-12-01): `OutOnALimb/LimbManager.cs` passes `DifficultyNames()` to `ImGuiEx.EnumCombo` (ECommons' `names` overload), mapping `Titan` 泰坦 (BNpcName 1801), `Morbol` 毛爾波爾 and `Cactuar` 仙人掌怪 (Addon 12354, 12351) through `Loc.T`; outside `tw` each name equals the enum name the combo drew before. The saved `LimbDifficulty` is unchanged. 3 catalog entries added.

## Build and package

`$DALAMUD_HOME` (machine-local environment variable) points at the Taiwan Dalamud API 13 injector directory. `Saucy/Saucy.csproj` hard-codes `DalamudLibPath` to the XIVLauncher dev folder, so the commands pass it explicitly. Run from the repository root:

```bash
dotnet restore Saucy/Saucy.csproj --locked-mode "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
dotnet build Saucy/Saucy.csproj -c Release --no-restore "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
```

Last verified build: 2026-11-27, commit `e63d960`. The docs commit on top of it leaves the source identical.

- `DalamudApiLevel`: 13.
- `AssemblyVersion`: 1.4.2.7.
- Package: `Saucy/bin/Release/Saucy/latest.zip`.
- `latest.zip` SHA-256: `84cc79789228b6544de4a8df84d35356b996ebd26666987e4e8e5a58c76e7eea`.

Signature scan (`scripts/sigscan.py` in the DalamudPlugins home repo) against the Taiwan `ffxiv_dx11.exe`: 5 patterns, 0 missing.

## Runtime verification

Confirmed in game: none.

Ad-hoc focused verification, 2026-11-27: a temporary Lumina probe against the Taiwan game data printed the macro text of `Addon` 9329 and 9333, and the new pattern matched prompts built from those rows with sample numbers (400 and 200 read back). These samples are derived from the sheet, not recorded in game.

Pending in the Taiwan client:

- Interface language: with Dalamud's language set to `tw`, the Saucy window tabs, settings, stats, the `/saucy` help text and the `[Saucy]` chat messages show Chinese, and the manifest texts show Chinese in the plugin installer; after switching Dalamud to English they show the original English.
- Load and reload Saucy.
- Out on a Limb: the double-down prompt is recognised and Yes or No is clicked per the configured thresholds; the hit-power chat messages (`Addon` 9710 to 9713, chat type 2105) are recognised; the `SelectString` start prompt (`Addon` 9994) is confirmed.
- Cuff-a-Cur: the fixed `UldManager.NodeList` indices in `Saucy/CuffACur/CufModule.cs` and the start menu selection.
- Mini Cactpot: the confirm button id 67 in `Saucy/MiniCactpot/MiniCactpot.cs`.
- Triple Triad: the `[FieldOffset]` addon structs under `Saucy/TripleTriad/TriadBuddy/plugin/`, NPC and card name matching from the client sheets, the fixed node indices in `Saucy/TripleTriad/TriadAutomater.cs`, and the logout confirmation (`Addon` 115).
- Out on a Limb difficulty (localization): with `tw`, open the Out on a Limb settings and check the 難度 combo lists 泰坦, 毛爾波爾, 仙人掌怪 and that picking one still changes the required framerate; in English it lists `Titan`, `Morbol`, `Cactuar`.

## Rebase policy

Do not fast-forward `api13` across the API 14 transition `96371d1`; the base is its first parent, so no newer upstream revision stays on API 13. Review and cherry-pick later upstream fixes individually, only once their API 13 compatibility is shown. Keep the change above when rebasing.
