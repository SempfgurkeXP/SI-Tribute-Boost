# Tribute Boost for Solium Infernum

A small [MelonLoader](https://github.com/LavaGang/MelonLoader) mod that makes **Seek Tribute** stronger.
Everything is configurable, and the bonus applies to every Archfiend that uses the shared game logic, so the AI is not left behind.

> Unofficial fan mod. Not affiliated with or endorsed by League of Geeks.

## Features

- **Tribute Quality bonus**: raises the tribute quality level by a fixed amount.
  Higher levels use better value tables (about +0.25 resources per token for each level).
  This also softens the vanilla penalty of -2 quality levels for every later order slot.
- **Extra Draw**: more tribute tokens are offered per Seek Tribute order.
- **Extra Keep**: you may keep more of the offered tokens (never more than are offered).
- The "Draw X, Keep Y" tooltip of the order shows the modified numbers.
- Does not touch your save files (nothing is written into the game state).

## Requirements

- Solium Infernum (Steam version, Windows)
- [MelonLoader](https://github.com/LavaGang/MelonLoader/releases) (latest stable release)

## Installation

1. Install MelonLoader: run the installer from the MelonLoader releases page, select the game's `.exe`
   in the Solium Infernum install folder and install the latest version.
2. Start the game once. MelonLoader creates a `Mods` folder next to the game executable, then close the game.
3. Download this mod ([latest version](github.com/SempfgurkeXP/SI-Tribute-Boost/releases/latest))
4. Copy `TributeBoost.dll` into that `Mods` folder.
5. Start the game. The MelonLoader console should show `Tribute Boost v0.1.0` and `geladen: QualityBonus=...`.

## Configuration

The settings file is created when the game is closed for the first time with the mod installed:

`<Solium Infernum folder>\UserData\MelonPreferences.cfg` (section `[TributeBoost]`)

| Setting | Default | Meaning |
|---|---|---|
| `QualityBonus` | `1` | Added to the tribute quality level (vanilla maximum is 7; the game seems to cap quality at 10, so +3 is the useful maximum). |
| `ExtraDraw` | `0` | Extra tokens offered per Seek Tribute order. |
| `ExtraPick` | `0` | Extra tokens you may keep (limited to the number of tokens offered). |
| `DebugLog` | `false` | Writes which quality data set is used and the base Draw/Keep values to the console. |

Changes apply after restarting the game. Set everything to `0` to get the vanilla behaviour.

## Notes and known limitations

- Tested against the Steam version as of December 2026. Game updates can break the mod.
- **Multiplayer is untested.** If the game simulates turns on every client, all players need the same mod and settings.
  Playing against the AI should be fine.
- The AI's internal planning still estimates tribute with the vanilla numbers. It receives the bonus when the order is executed, but may value Seek Tribute slightly lower than it should.
- The mod only patches the tribute logic. It does not add, remove or change any game files.

## Uninstall

Delete `TributeBoost.dll` from the `Mods` folder.

## Build from source

Requirements: .NET SDK (8 or newer), MelonLoader installed in the game folder (it provides `MelonLoader.dll` and `0Harmony.dll`).

```
dotnet build -c Release -p:GameDir="C:\Path\To\Solium Infernum"
```

Instead of the `-p:GameDir` option you can create a `Directory.Build.props` next to the project that sets `GameDir`.
If the game folder contains a `Mods` directory, the built DLL is copied there automatically.

## How it works (short)

- `PlayerState.CalculateTributeBaseQualityLevel` is patched with a Harmony postfix to add `QualityBonus`.
- `DemandTributeUtils.GetDemandTributeParameters` is patched to add `ExtraDraw` / `ExtraPick`.
- `UIContext.BindTributeDrawUIContext` (UI) is patched so the order tooltip shows the same numbers.

## Credits and AI disclosure

- Game by League of Geeks.
- [MelonLoader](https://github.com/LavaGang/MelonLoader) by LavaGang and [Harmony](https://github.com/pardeike/Harmony) by Andreas Pardeike.
- Idea, decompiling the game code, testing and design by SempfgurkeXP.
  The C# code was written with the help of an AI assistant (Claude by Anthropic).

## Changelog

- **0.1.0**: first release (quality bonus, extra draw / keep, tooltip).

## License

MIT, see `LICENSE`.
