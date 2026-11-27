# Saucy Taiwan API 13 branch

`api13` keeps PunishXIV/Saucy at its last Dalamud API 13 revision for the Taiwan client (game 7.3), plus the changes in `docs/TW_API13_CHANGES.md`. Read that record before changing this branch.

## Invariants

- Text that Saucy matches before it clicks a dialog button comes from the Taiwan client's own sheets, never from a translation. The Out on a Limb payout pattern in `Saucy/OutOnALimb/LimbManager.cs` is the Taiwan text of `Addon` rows 9329 and 9333; if those rows change, re-read them before touching the pattern.
