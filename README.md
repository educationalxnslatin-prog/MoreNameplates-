# HideEnemyNames

A small client-side mod for **V Rising 1.1** that hides other players' floating
nameplates while leaving their HP bars (and everything else above them) intact.

By default only **enemy player names** are hidden — your own name, clanmate
names, hostile mob / boss names and neutral NPC names stay visible. Every
category can be toggled independently in the BepInEx config file.

## Requirements

- V Rising 1.1 (current Steam build)
- [BepInExPack for V Rising](https://thunderstore.io/c/v-rising/p/BepInEx/BepInExPack_V_Rising/)
  (`BepInEx-BepInExPack_V_Rising-1.733.2` or newer)

This is a **client-side** mod. You only install it on your own machine; the
server does not need it. PvP servers that don't allow client mods may still
reject your client — check the rules of the server you play on before
installing anything.

## Installation

### Option A — Thunderstore / r2modman / Gale (recommended)

1. Install [r2modman](https://thunderstore.io/package/ebkr/r2modman/) (or
   [Gale](https://thunderstore.io/c/v-rising/p/Kesomannen/Gale/)) and pick
   the **V Rising** community profile.
2. Download the latest `HideEnemyNames-x.y.z.zip` from the repo's
   [Releases](../../releases) (or grab the `HideEnemyNames-thunderstore`
   artifact from a CI build).
3. In r2modman: **Settings → Import local mod** and select the zip. r2modman
   will install BepInEx (the dependency listed in `manifest.json`) and the mod
   itself.
4. Launch V Rising through r2modman.

The mod is also self-contained for future Thunderstore upload: the same zip is
exactly what `thunderstore.io` expects on the Upload page.

### Option B — Manual

1. Install [BepInEx for V Rising](https://thunderstore.io/c/v-rising/p/BepInEx/BepInExPack_V_Rising/)
   following its README.
2. Drop `HideEnemyNames.dll` (from the Releases page or your local
   `bin/Release/` build) into:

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
`ProjectM.UI.CharacterHUD_NameComponent.RefreshData`. Each frame, before the
engine updates the name text, the patch inspects the `TeamType` of the entity
(`LocalPlayer` / `LocalTeam` / `Enemy` / `Neutral`) and, when the configured
toggle says so, blanks the name fields:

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
git clone https://github.com/educationalxnslatin-prog/MoreNameplates-.git
cd MoreNameplates-
dotnet restore
dotnet build -c Release
```

The compiled DLL ends up in `bin/Release/HideEnemyNames.dll`.

To assemble the Thunderstore zip locally:

```bash
mkdir -p artifacts/package
cp manifest.json icon.png README.md CHANGELOG.md artifacts/package/
cp bin/Release/HideEnemyNames.dll artifacts/package/
(cd artifacts/package && zip -r ../HideEnemyNames-$(python3 -c "import json;print(json.load(open('../../manifest.json'))['version_number'])").zip .)
```

CI does this on every push and uploads it as a workflow artifact named
`HideEnemyNames-thunderstore`. Pushing a tag matching `v*` also attaches the
zip to a matching GitHub Release.

The project pulls the V Rising interop assemblies from the
`VRising.Unhollowed.Client` NuGet feed
(<https://nuget.samboy.dev/v3/index.json>) and the BepInEx packages from
<https://nuget.bepinex.dev/v3/index.json>. Both feeds are wired up in
[`nuget.config`](nuget.config) so a plain `dotnet restore` is enough — no
local copy of the game is needed to build the mod.

## License

[MIT](LICENSE)
