using System.Reflection;
using EFT;
using EFT.UI;
using EFT.UI.Insurance;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace BeltSlot.Patches;

internal sealed class PlayerEquipmentWindowPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() =>
        AccessTools.DeclaredMethod(typeof(PlayerEquipmentWindow), nameof(PlayerEquipmentWindow.Show),
            [typeof(GroupPlayer), typeof(Profile), typeof(InsuranceCompany)]);

    [PatchPostfix]
    private static void Postfix(PlayerEquipmentWindow __instance)
    {
        Plugin.Instance.IsScav = false;
        Plugin.Instance.SetDeployArmbandSlot(__instance);
    }
}
