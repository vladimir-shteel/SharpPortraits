# SharpPortraits

A mod for **Pathfinder: Kingmaker** (Unity Mod Manager + Harmony).

Are your custom portraits **blurry**, smudged, or look like soap no matter what graphics quality you pick? Does the texture get crunched to pieces regardless of resolution? This mod fixes blurry custom portraits — the game displays them at their original resolution, with no bilinear filtering and no compression. Sharp portraits, the way they were meant to look.

The repository contains the source in case anyone wants to improve filtering, quality, or even add shaders. The ready-to-use mod is available in the Releases section of this repo.

## Installation

1. Install [Unity Mod Manager](https://www.nexusmods.com/site/mods/21) and apply it to Pathfinder: Kingmaker.
2. Download the release archive (or build from source — see below).
3. In UMM, drag the `.zip` onto the **Mods** tab, or extract the contents into `Pathfinder Kingmaker/Mods/SharpPortraits/`.
4. Launch the game.

## Building from source

Requires the .NET Framework 4.8 SDK and an installed copy of the game with UMM (the DLLs from `Kingmaker_Data/Managed` are needed).

The game path is resolved in this order:

1. MSBuild property `KingmakerPath`:
   ```
   dotnet build -p:KingmakerPath="D:\Games\Pathfinder Kingmaker"
   ```
2. Environment variable `KINGMAKER_PATH`:
   ```powershell
   $env:KINGMAKER_PATH = "D:\Games\Pathfinder Kingmaker"
   dotnet build
   ```
3. A local fallback in `SharpPortraits.csproj` (`D:\SteamLibrary\steamapps\common\Pathfinder Kingmaker`) — left in for the author's convenience; override it via option 1 or 2.

The built DLL and `Info.json` end up in `bin/Debug/` or `bin/Release/`.

## License

[CC0 1.0 Universal](LICENSE). No restrictions, no attribution required.
