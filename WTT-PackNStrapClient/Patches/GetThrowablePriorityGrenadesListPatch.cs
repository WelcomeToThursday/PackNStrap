using System.Reflection;
using EFT.InventoryLogic;
using HarmonyLib;
using PackNStrap.Helpers;
using SPTushonka.Reflection.Patching;
using Native = Il2CppSystem.Collections.Generic;

namespace PackNStrap.Patches;

internal class GetThrowablePriorityGrenadesListPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() =>
        AccessTools.Method(typeof(InventoryExtension), nameof(InventoryExtension.GetThrowablePriorityGrenadesList));

    [PatchPostfix]
    public static void Postfix(InventoryController inventoryController, Native.List<ThrowWeap> __result)
    {
        var belt = inventoryController?.Inventory?.Equipment?.GetSlot(EquipmentSlot.ArmBand)?.ContainedItem?.TryCast<CompoundItem>();
        if (belt == null || __result == null)
        {
            return;
        }

        var addedGrenade = false;
        foreach (var item in Common.GetTopLevelItems(belt))
        {
            if (item.TryCast<ThrowWeap>() is { } grenade && inventoryController!.Examined(grenade) && !__result.Contains(grenade))
            {
                __result.Add(grenade);
                addedGrenade = true;
            }
        }

        if (addedGrenade)
        {
            __result.Sort(InventoryExtension.__c.__9._GetThrowablePriorityGrenadesList_b__29_0);
        }
    }
}
