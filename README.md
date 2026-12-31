# Tribute Boost for Solium Infernum

A small mod that makes **Seek Tribute** stronger. Everything is configurable, and the bonus applies in the shared game logic, so AI archfiends benefit as well.

It comes in two flavours that share the same code:

- **BepInEx** build, for the Solium Infernum **Community Edition** (BepInEx 5)
- **MelonLoader** build, for the plain Steam version with [MelonLoader](https://github.com/LavaGang/MelonLoader)

> Unofficial fan mod. Not affiliated with or endorsed by League of Geeks.
> Use only one mod loader at a time: MelonLoader and BepInEx should not be installed together.

## Features

- **Tribute Quality bonus**: raises the tribute quality level by a fixed amount.
  Higher levels use better value tables (about +0.25 resources per token for each level).
  This also softens the vanilla penalty of -2 quality levels for every later order slot.
- **Extra Draw**: more tribute tokens are offered per Seek Tribute order.
- **Extra Keep**: you may keep more of the offered tokens (never more than are offered).
- The "Draw X, Keep Y" tooltip of the order shows the modified numbers.
- Does not write anything into the game state or your saves.

## Installation

Download the latest version from the [Releases page](https://github.com/SempfgurkeXP/SI-Tribute-Boost/releases/latest).

### BepInEx / Community Edition

1. Install the Community Edition (it ships BepInEx; you should have a `BepInEx\plugins` folder).
2. Copy `TributeBoost.BepInEx.dll` into `BepInEx\plugins\TributeBoost\` (create the folder).
3. Start the game. `BepInEx\LogOutput.log` should contain `Tribute Boost 0.2.0` and `Loaded: QualityBonus=...`.
4. Settings: `BepInEx\config\com.sempfgurkexp.soliuminfernum.tributeboost.cfg` (created on first start).

### MelonLoader / Steam version

1. Install [MelonLoader](https://github.com/LavaGang/MelonLoader/releases) (latest stable) for the game's `.exe`.
2. Start the game once so the `Mods` folder exists, then close it.
3. Copy `TributeBoost.dll` into `Mods`.
4. Settings: `UserData\MelonPreferences.cfg`, section `[TributeBoost]` (written when the game is closed).

## Settings

| Setting | Meaning |
|---|---|
| `QualityBonus` | Added to the tribute quality level (vanilla maximum is 7; the game seems to cap quality at 10, so +3 is the useful maximum). |
| `ExtraDraw` | Extra tokens offered per Seek Tribute order. |
| `ExtraPick` | Extra tokens you may keep (limited to the number of tokens offered). |
| `DebugLog` | Logs which quality data set is used and the base Draw/Keep values. |

Changes apply after restarting the game. Set the three numeric values to `0` for vanilla behaviour.

## Notes and known limitations

- **Single player / Skirmish / games against the AI.** Multiplayer is untested: if the game simulates turns on every client,
  all players need the same mod and settings. The Community Edition has its own version checks, so do not use this mod in
  public or tournament lobbies unless everyone agrees.
- Game or Community Edition updates can break the mod.
- The AI's internal planning still estimates tribute with the vanilla numbers. It receives the bonus when the order is executed.
- The Community Edition already offers a rule for starting with 3 order slots; this mod does not touch order slots.

## Uninstall

Delete the DLL (`BepInEx\plugins\TributeBoost\` or `Mods\TributeBoost.dll`).

## Build from source

Requirements: .NET SDK (8 or newer) and the game folder with the loader installed (it provides the loader DLLs).

```
dotnet build src\BepInEx -c Release -p:GameDir="C:\Path\To\Solium Infernum"
dotnet build src\MelonLoader -c Release -p:GameDir="C:\Path\To\Solium Infernum"
```

Instead of `-p:GameDir` you can create a `Directory.Build.props` in the repository root that sets `GameDir`.
If the loader's plugin/mod folder exists, the built DLL is copied there automatically.

## How it works (short)

- `PlayerState.CalculateTributeBaseQualityLevel` gets a Harmony postfix that adds `QualityBonus`.
- `DemandTributeUtils.GetDemandTributeParameters` gets a postfix that adds `ExtraDraw` / `ExtraPick`.
- `UIContext.BindTributeDrawUIContext` (UI) gets a prefix so the order tooltip shows the same numbers.

## Credits and AI disclosure

- Game by League of Geeks.
- [MelonLoader](https://github.com/LavaGang/MelonLoader) (LavaGang), [BepInEx](https://github.com/BepInEx/BepInEx) and [Harmony](https://github.com/pardeike/Harmony) (Andreas Pardeike).
- Idea, decompiling the game code, testing and design by SempfgurkeXP.
  The C# code was written with the help of an AI assistant (Claude by Anthropic).

## Changelog

- **0.2.0**: BepInEx build for the Community Edition; code split into shared patches and one entry point per loader.
- **0.1.0**: first release (MelonLoader): quality bonus, extra draw / keep, tooltip.

## License

MIT, see `LICENSE`.
