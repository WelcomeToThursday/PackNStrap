using System.Collections.Generic;
using System.Linq;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using PackNStrap.Core.Items;

namespace PackNStrap.Helpers;

internal static class Common
{
    private const string MagDumpPouchItemId = "440de5d056825485a0cf3a19";

    internal static bool IsItemInReachableLocation(Item item, InventoryController controller)
    {
        if (item == null || controller?.Inventory?.Equipment is not { } equipment)
        {
            return false;
        }

        foreach (var slotId in PackNStrap.BindableSlots)
        {
            var root = equipment.GetSlot(slotId)?.ContainedItem;
            if (root == null)
            {
                continue;
            }

            if (root.Id == item.Id)
            {
                return true;
            }

            if (root.TryCast<CompoundItem>() is not { } container)
            {
                continue;
            }

            foreach (var child in GetTopLevelItems(container))
            {
                if (child.Id == item.Id)
                {
                    return true;
                }

                var nested = child.TryCast<CompoundItem>();
                if (nested == null || child.TryCast<Vest>() != null || child.TryCast<Backpack>() != null
                    || child.TryCast<CustomBeltItemClass>() != null)
                {
                    continue;
                }

                if (GetTopLevelItems(nested).Any(nestedItem => nestedItem.Id == item.Id))
                {
                    return true;
                }
            }
        }

        return false;
    }

    internal static IEnumerable<Item> GetTopLevelItems(CompoundItem container)
    {
        var containers = new Il2CppSystem.Collections.Generic.List<CompoundItem> { container };
        foreach (var item in InventoryExtension.GetTopLevelItems(containers))
        {
            if (item != null)
            {
                yield return item;
            }
        }
    }

    internal static List<CustomContainerItemClass> GetMagDumpPouches(InventoryEquipment equipment, bool backpackIncluded)
    {
        var magDumpPouches = new List<CustomContainerItemClass>();
        if (equipment == null)
        {
            return magDumpPouches;
        }

        AddMagDumpPouches(equipment.GetSlot(EquipmentSlot.TacticalVest)?.ContainedItem?.TryCast<Vest>(), magDumpPouches);
        AddMagDumpPouches(equipment.GetSlot(EquipmentSlot.Pockets)?.ContainedItem?.TryCast<Pockets>(), magDumpPouches);
        if (backpackIncluded)
        {
            AddMagDumpPouches(equipment.GetSlot(EquipmentSlot.Backpack)?.ContainedItem?.TryCast<Backpack>(), magDumpPouches);
        }

        AddMagDumpPouches(equipment.GetSlot(EquipmentSlot.ArmBand)?.ContainedItem?.TryCast<CustomBeltItemClass>(), magDumpPouches);
        return magDumpPouches;
    }

    private static void AddMagDumpPouches(Item? root, List<CustomContainerItemClass> pouches)
    {
        if (root == null)
        {
            return;
        }

        foreach (var item in root.GetAllItems())
        {
            if (item.TemplateId == MagDumpPouchItemId && item.TryCast<CustomContainerItemClass>() is { } pouch && pouch.IsChildOf(root))
            {
                pouches.Add(pouch);
            }
        }
    }

    internal static bool CanAcceptCurrentMagazine(Grid grid)
    {
        var player = Singleton<GameWorld>.Instantiated ? Singleton<GameWorld>.Instance.MainPlayer : null;
        var magazine = player?.HandsController?.Item?.GetCurrentMagazine();
        return magazine != null && grid.CanAccept(magazine);
    }
}
