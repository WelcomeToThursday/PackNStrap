using System.Reflection;
using EFT.InventoryLogic;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using Native = Il2CppSystem.Collections.Generic;

namespace PackNStrap.Patches;

internal sealed class ConfigureArmbandSlotPatch(bool addToInventoryLists) : ModulePatch
{
    private static bool _addToInventoryLists;

    protected override MethodBase GetTargetMethod()
    {
        _addToInventoryLists = addToInventoryLists;
        return AccessTools.Constructor(typeof(InventoryEquipment), [typeof(string), typeof(InventoryEquipmentTemplate)]);
    }

    [PatchPostfix]
    public static void Postfix(InventoryEquipment __instance)
    {
        var armband = __instance.GetSlot(EquipmentSlot.ArmBand);
        if (armband == null)
        {
            return;
        }

        // EFT inlines some getters and shares others with unrelated methods.
        // Set the storage for this equipment instance so native callers see the same slot.
        armband._MergeContainerWithChildren_k__BackingField = EParentMergeType.InheritFromItem;

        if (_addToInventoryLists)
        {
            __instance._containerSlots = AddArmbandSlot(__instance._containerSlots, armband);
            __instance._paymentSlots = AddArmbandSlot(__instance._paymentSlots, armband);
            __instance._grenadeThrowingSlots = AddArmbandSlot(__instance._grenadeThrowingSlots, armband);
        }
    }

    private static Native.IReadOnlyList<Slot> AddArmbandSlot(Native.IReadOnlyList<Slot> slots, Slot armband)
    {
        var result = new Native.List<Slot>();
        if (slots != null)
        {
            foreach (var slot in slots)
            {
                if (slot != null && slot.Pointer == armband.Pointer)
                {
                    return slots;
                }

                result.Add(slot!);
            }
        }

        result.Add(armband);
        return result;
    }
}
