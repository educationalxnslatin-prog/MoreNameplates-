using System;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using ProjectM.UI;

namespace HideEnemyNames;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BasePlugin
{
    internal static ManualLogSource Logger;

    internal static ConfigEntry<bool> ShowOwnName;
    internal static ConfigEntry<bool> ShowClanmateNames;
    internal static ConfigEntry<bool> ShowEnemyPlayerNames;
    internal static ConfigEntry<bool> ShowHostileMobNames;
    internal static ConfigEntry<bool> ShowNeutralNames;

    private Harmony _harmony;

    public override void Load()
    {
        Logger = Log;

        ShowOwnName = Config.Bind(
            "Names",
            "ShowOwnName",
            true,
            "Show your own nameplate above your character.");

        ShowClanmateNames = Config.Bind(
            "Names",
            "ShowClanmateNames",
            true,
            "Show nameplates of clan members (LocalTeam).");

        ShowEnemyPlayerNames = Config.Bind(
            "Names",
            "ShowEnemyPlayerNames",
            false,
            "Show nameplates of enemy players. HP bars stay visible regardless.");

        ShowHostileMobNames = Config.Bind(
            "Names",
            "ShowHostileMobNames",
            true,
            "Show names of hostile mobs / bosses (entities on the Enemy team that use a localized name, e.g. V Bloods).");

        ShowNeutralNames = Config.Bind(
            "Names",
            "ShowNeutralNames",
            true,
            "Show names of neutral entities (merchants, NPCs).");

        Logger.LogInfo($"{MyPluginInfo.PLUGIN_NAME} {MyPluginInfo.PLUGIN_VERSION} loaded.");

        _harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);
        _harmony.PatchAll(Assembly.GetExecutingAssembly());
    }

    public override bool Unload()
    {
        _harmony?.UnpatchSelf();
        _harmony = null;
        return true;
    }

    internal static bool ShouldHideName(in CharacterHUD_NameComponent.Data data)
    {
        // Heuristic: if LocalizedName is set, the entity uses a localization-key based name
        // (typically mobs / bosses / interactables). If only Name is set, it's almost
        // always a real player nickname.
        var hasLocalizedName = !data.LocalizedName.IsEmpty;

        switch (data.TeamType)
        {
            case CharacterHUDSettings.TeamType.LocalPlayer:
                return !ShowOwnName.Value;

            case CharacterHUDSettings.TeamType.LocalTeam:
                return !ShowClanmateNames.Value;

            case CharacterHUDSettings.TeamType.Enemy:
                return hasLocalizedName
                    ? !ShowHostileMobNames.Value
                    : !ShowEnemyPlayerNames.Value;

            case CharacterHUDSettings.TeamType.Neutral:
                return !ShowNeutralNames.Value;

            default:
                return false;
        }
    }
}
