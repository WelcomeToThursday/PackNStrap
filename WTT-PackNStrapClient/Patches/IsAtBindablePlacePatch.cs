using EFT;
using EFT.InventoryLogic;
using HarmonyLib;
using PackNStrap.Helpers;
using SPTushonka.Reflection.Patching;
using System.Collections.Generic;
using System.Linq;
using System.Reflection; 

namespace PackNStrap.Patches
{
    public class IsAtBindablePlacePatch : ModulePatch
    {
        private static readonly HashSet<MongoID> Items =
        [
            new("62178c4d4ecf221597654e3d"), // Red Flare
            new("624c0b3340357b5f566e8766"), // Yellow Flare
            new("6217726288ed9f0845317459"), // Green Flare
            new("62178be9d0050232da3485d9"), // White Flare
        ];

        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(
                typeof(InventoryController),
                nameof(InventoryController.IsAtBindablePlace)
            );
        }

        [PatchPostfix]
        private static void Postfix(InventoryController __instance, ref bool __result, Item item)
        {
            if (item == null || __instance == null)
            {
                __result = false;
                return;
            }

            if (item.TryCast<CompoundItem>() is { } compoundItem && compoundItem.MissingVitalParts.Any())
            {
                __result = false;
                return;
            }

            if (!__instance.Examined(item) || !IsValidItemForBinding(item))
            {
                __result = false;
                return;
            }

            __result = Common.IsItemInReachableLocation(item, __instance);
        }

        private static bool IsValidItemForBinding(Item item)
        {
            return item.TryCast<Weapon>() != null
                || item.TryCast<ThrowWeap>() != null
                || item.TryCast<Meds>() != null
                || item.TryCast<Food>() != null
                || item.TryCast<Compass>() != null
                || item.TryCast<PortableRangeFinder>() != null
                || item.TryCast<RadioTransmitter>() != null
                || item.GetItemComponent<KnifeComponent>() != null
                || Items.Contains(item.TemplateId);
        }
    }
}
