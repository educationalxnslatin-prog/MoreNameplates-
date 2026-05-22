using System;
using HarmonyLib;
using ProjectM.UI;
using Stunlock.Core;
using Unity.Collections;

namespace HideEnemyNames.Patches;

/// <summary>
/// Patches <see cref="CharacterHUD_NameComponent.RefreshData"/> so that the
/// name string passed into the renderer is blanked for filtered teams.
///
/// Health bar rendering lives in a separate component
/// (<c>CharacterHUD_HealthComponent</c>), so it is unaffected by this patch.
/// </summary>
[HarmonyPatch(typeof(CharacterHUD_NameComponent), nameof(CharacterHUD_NameComponent.RefreshData))]
internal static class CharacterHUD_NameComponent_RefreshData_Patch
{
    private static readonly FixedString64Bytes EmptyName = new FixedString64Bytes(string.Empty);

    [HarmonyPrefix]
    public static void Prefix(
        ref CharacterHUD_NameComponent.Data data,
        ref CharacterHUDSettings.TeamHUDSetting teamSettings)
    {
        try
        {
            if (!Plugin.ShouldHideName(in data))
                return;

            data.Name = EmptyName;
            data.LocalizedName = AssetGuid.Empty;
        }
        catch (Exception ex)
        {
            Plugin.Logger?.LogError($"HideEnemyNames prefix error: {ex}");
        }
    }
}
