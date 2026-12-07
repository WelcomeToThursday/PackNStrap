using System.Reflection;
using EFT.InventoryLogic;
using HarmonyLib;
using PackNStrap.Core.Items;
using SPTushonka.Reflection.Patching;
using Native = Il2CppSystem.Collections.Generic;

namespace BeltSlot.Patches;

public class GetPrioritizedContainersPackNStrapPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() =>
        AccessTools.Method(typeof(InventoryEquipmentExtension), nameof(InventoryEquipmentExtension.GetPrioritizedContainersForLoot));

    [PatchPrefix]
    public static bool Prefix(InventoryEquipment equipment, Item item, ref Native.IEnumerable<IContainer> __result)
    {
        var vest = equipment.GetSlot(EquipmentSlot.TacticalVest)?.ContainedItem?.TryCast<Vest>();
        var backpack = equipment.GetSlot(EquipmentSlot.Backpack)?.ContainedItem?.TryCast<Backpack>();
        var pockets = equipment.GetSlot(EquipmentSlot.Pockets)?.ContainedItem?.TryCast<Pockets>();
        var secureContainer = equipment.GetSlot(EquipmentSlot.SecuredContainer)?.ContainedItem?.TryCast<CompoundItem>();
        var armband = equipment.GetSlot(EquipmentSlot.ArmBand)?.ContainedItem;
        CompoundItem? belt = armband?.TryCast<CustomBeltItemClass>();
        belt ??= armband?.TryCast<Vest>();

        var containers = new Native.List<IContainer>();
        if (item.TryCast<Ammo>() != null || item.TryCast<Magazine>() != null)
        {
            AddContainers(containers, vest, belt, pockets, backpack, secureContainer);
        }
        else if (item.TryCast<Money>() != null)
        {
            AddContainers(containers, secureContainer, backpack, vest, belt, pockets);
        }
        else if (item.TryCast<ThrowWeap>() != null)
        {
            AddContainers(containers, pockets, vest, belt, backpack, secureContainer);
        }
        else
        {
            AddContainers(containers, backpack, vest, belt, pockets, secureContainer);
        }

        __result = containers;
        return false;
    }

    private static void AddContainers(Native.List<IContainer> containers, params CompoundItem?[] equipment)
    {
        foreach (var item in equipment)
        {
            if (item?.Containers == null)
            {
                continue;
            }

            foreach (var container in item.Containers)
            {
                containers.Add(container);
            }
        }
    }
}
