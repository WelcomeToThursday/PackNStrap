using System.Reflection;
using EFT.InventoryLogic;
using HarmonyLib;
using PackNStrap.Core.Items;
using PackNStrap.Helpers;
using SPTushonka.Reflection.Patching;
using Native = Il2CppSystem.Collections.Generic;

namespace PackNStrap.Patches;

internal class GetPrioritizedGridsForUnloadedObjectPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() =>
        AccessTools.Method(typeof(InventoryEquipmentExtension), nameof(InventoryEquipmentExtension.GetPrioritizedGridsForUnloadedObject));

    [PatchPrefix]
    public static bool Prefix(InventoryEquipment equipment, bool backpackIncluded, ref Native.IEnumerable<Grid> __result)
    {
        var grids = new Native.List<Grid>();
        foreach (var pouch in Common.GetMagDumpPouches(equipment, backpackIncluded))
        {
            foreach (var grid in pouch.Grids)
            {
                if (Common.CanAcceptCurrentMagazine(grid))
                {
                    grids.Add(grid);
                }
            }
        }

        if (grids.Count == 0)
        {
            AddGrids(grids, equipment.GetSlot(EquipmentSlot.TacticalVest)?.ContainedItem?.TryCast<Vest>());
            AddGrids(grids, equipment.GetSlot(EquipmentSlot.Pockets)?.ContainedItem?.TryCast<Pockets>());
            if (backpackIncluded)
            {
                AddGrids(grids, equipment.GetSlot(EquipmentSlot.Backpack)?.ContainedItem?.TryCast<Backpack>());
            }

            AddGrids(grids, equipment.GetSlot(EquipmentSlot.ArmBand)?.ContainedItem?.TryCast<CustomBeltItemClass>());
        }

        __result = grids;
        return false;
    }

    private static void AddGrids(Native.List<Grid> grids, CompoundItem? item)
    {
        if (item?.Grids == null)
        {
            return;
        }

        foreach (var grid in item.Grids)
        {
            grids.Add(grid);
        }
    }
}
