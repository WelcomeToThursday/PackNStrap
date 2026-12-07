using System.Reflection;
using EFT.InventoryLogic;
using HarmonyLib;
using PackNStrap.Core.Items;
using SPTushonka.Reflection.Patching;

namespace PackNStrap.Patches
{
    internal class FindSlotForPickupPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(
                typeof(InventoryExtension), 
                nameof(InventoryExtension.FindSlotToPickUp),
                new[] { typeof(InventoryEquipment), typeof(Item) }
            );
        }

        [PatchPostfix]
        public static void Postfix(
            ref ItemAddress __result,
            InventoryEquipment equipment,
            Item item)
        {
            if (__result != null || item?.TryCast<CustomBeltItemClass>() == null)
            {
                return;
            }

            foreach (var slot in InventoryExtension._armBandSlots)
            {
                var equipmentSlot = equipment.GetSlot(slot);
                if (equipmentSlot == null || equipmentSlot.Deleted || !equipmentSlot.CheckCompatibility(item))
                {
                    continue;
                }

                var address = equipmentSlot.FindLocationForItem(item, out _);
                if (address != null)
                {
                    __result = address;
                    return;
                }
            }
        }
    }
}
