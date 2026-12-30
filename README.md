# Study to Play

A tModLoader 1.4.4 mod that turns studying into Terraria progression.

## Features in the current foundation

- **In-game Study Menu:** press **P** or type /study.
- **Global question bank:** one bank shared across worlds that use the same tModLoader save directory.
- **In-game question manager:** browse questions, create new ones, edit existing ones, and delete unwanted ones.
- **Four-choice questions:** choose the correct answer while creating or editing.
- **Energy and streaks:** correct answers earn Energy; consecutive correct answers improve rewards.
- **Insight:** every five correct answers earns Insight.
- **Upgrades:** Double Energy (150 Energy) and Extra Insight (200 Energy).
- **Boss Permit ledger:** purchase a permit for 100 Energy and mark it as used with /studyboss. This is bookkeeping only; it does not control boss summons.

## Compatibility approach

The mod has no required dependencies on other mods, does not replace vanilla content, and does not patch global item, NPC, world-generation, or combat methods. Its player data is stored through tModLoader's ModPlayer save system, its keybind is registered under this mod's namespace, and its custom interface uses a uniquely named UI layer. The menu is currently single-player only; multiplayer UI and progression synchronization have not been implemented.

The /study and /studyboss command names are intentionally short. tModLoader supports multiple mods defining the same command; when a name is ambiguous, use the mod-qualified form, such as /StudyToPlay:study or /StudyToPlay:studyboss.

## Global question bank storage

The mod manages its own file at ModConfigs/StudyToPlay_Questions.json inside the active tModLoader save directory. You do not need to edit this file: all question creation and management is done in-game. The bank is shared between worlds using that same save directory.

## Install / build

1. Install tModLoader 1.4.4.
2. Put this folder in Documents/My Games/Terraria/tModLoader/ModSources/StudyToPlay.
3. Open tModLoader, choose Workshop → Develop Mods → Build + Reload.
4. Enter a single-player world and press **P** or type /study.

## Known limitations

This is an early development build and has not yet been compiled or runtime-tested against a local tModLoader installation. The current progression menu is deliberately restricted to single-player; multiplayer synchronization and server-authoritative rewards are not implemented. Questions can currently be answered repeatedly for Energy, so a quiz rotation or reward limit is still needed. Insight is earned but does not have a spending system yet. Boss Permits are only stored and marked as used; they do not intercept, block, or authorize vanilla or modded boss-summoning routes.

## Planned next

- Question rotation, duplicate-answer protection, and quiz modes.
- True/false, typed-answer, multi-select, and timed question formats.
- Boss-specific costs and progression-aware summon integration.
- Meaningful Insight uses, more upgrade branches, achievements, and daily goals.
- Multiplayer support, accessibility options, and UI polish.
