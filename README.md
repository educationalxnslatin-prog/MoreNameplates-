# HideEnemyNames

A small client-side mod for **V Rising 1.1** that hides other players' floating
nameplates while leaving their HP bars (and everything else above them) intact.

By default only **enemy player names** are hidden — your own name, clanmate
names, hostile mob / boss names and neutral NPC names stay visible. Every
category can be toggled independently in the BepInEx config file.

## Requirements

- V Rising 1.1 (current Steam build)
- [BepInEx Unity IL2CPP](https://github.com/BepInEx/BepInEx) **v6.0.0-be.691**
  or newer (the same build the rest of the V Rising mod scene uses)

This is a **client-side** mod. You only install it on your own machine; the
server does not need it. PvP servers that don't allow client mods may still
reject your client — check the rules of the server you play on before
installing anything.

## Installation

1. Install BepInEx for V Rising (the standard
   [VRising Modding Wiki](https://github.com/decaprime/VRising-Modding) walks
   through this).
2. Drop `HideEnemyNames.dll` (from this repo's
   [Releases](../../releases) or from your local `bin/Release/` build) into:

   ```
   <V Rising install dir>/BepInEx/plugins/
   ```

3. Start the game once so BepInEx generates the config file at:

   ```
   <V Rising install dir>/BepInEx/config/HideEnemyNames.cfg
   ```

4. Edit the config to taste, then restart the game.

## Configuration

All toggles live under the `[Names]` section of
`BepInEx/config/HideEnemyNames.cfg`. Defaults:

| Setting                 | Default | What it controls                                                                          |
| ----------------------- | ------- | ----------------------------------------------------------------------------------------- |
| `ShowOwnName`           | `true`  | Your own floating name above your character.                                              |
| `ShowClanmateNames`     | `true`  | Names of players in your clan (LocalTeam).                                                |
| `ShowEnemyPlayerNames`  | `false` | **Names of enemy players. The whole point of the mod.**                                   |
| `ShowHostileMobNames`   | `true`  | Names of mobs / bosses on the Enemy team (e.g. V Blood bosses).                           |
| `ShowNeutralNames`      | `true`  | Names of neutral entities (merchants, friendly NPCs).                                     |

> HP bars are rendered by a separate UI component
> (`CharacterHUD_HealthComponent`). The mod only intercepts the name
> component, so HP bars stay visible regardless of which toggles you flip.

## How it works

The mod adds a Harmony prefix on
[`ProjectM.UI.CharacterHUD_NameComponent.RefreshData`](https://github.com/decaprime/vrising-nuget).
Each frame, before the engine updates the name text, the patch inspects the
`TeamType` of the entity (`LocalPlayer` / `LocalTeam` / `Enemy` / `Neutral`)
and, when the configured toggle says so, blanks the name fields:

```csharp
data.Name = new FixedString64Bytes("");
data.LocalizedName = AssetGuid.Empty;
```

To distinguish enemy *players* from enemy *mobs* the patch uses a simple
heuristic: mobs and bosses are referenced by a localized name asset
(`AssetGuid`), while real players carry their nickname directly in the
`FixedString64Bytes` field. This is what lets `ShowHostileMobNames` work
independently of `ShowEnemyPlayerNames`.

## Building from source

```bash
git clone https://github.com/educationalxnslatin-prog/vrising-hide-enemy-names.git
cd vrising-hide-enemy-names
dotnet restore
dotnet build -c Release
```

The compiled DLL ends up in `bin/Release/HideEnemyNames.dll`.

The project pulls the V Rising interop assemblies from the
`VRising.Unhollowed.Client` NuGet feed
(<https://nuget.samboy.dev/v3/index.json>) and the BepInEx packages from
<https://nuget.bepinex.dev/v3/index.json>. Both feeds are wired up in
[`nuget.config`](nuget.config) so a plain `dotnet restore` is enough — no
local copy of the game is needed to build the mod.

## License

[MIT](LICENSE)
