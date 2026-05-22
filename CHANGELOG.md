# Changelog

## 1.0.0

- Initial release.
- Hides enemy player nameplates by patching
  `ProjectM.UI.CharacterHUD_NameComponent.RefreshData`.
- HP bars stay visible (rendered by a separate component).
- Independent config toggles for own / clanmate / enemy player / hostile mob /
  neutral NPC names.
- Distinguishes enemy players from enemy mobs by inspecting whether the
  nameplate uses a localized name asset (`AssetGuid`) or a raw nickname
  (`FixedString64Bytes`).
