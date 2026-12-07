using System;
using System.Reflection;
using EFT;
using EFT.InventoryLogic;
using EFT.UI;
using HarmonyLib;
using PackNStrap.Helpers;
using SPTushonka.Reflection.Patching;
using Native = Il2CppSystem.Collections.Generic;

namespace PackNStrap.Patches;

internal sealed class UnloadWeaponPatch : ModulePatch
{
    // The native unload task chooses its destination before the first await.
    [ThreadStatic]
    private static InventoryEquipment? _equipment;

    protected override MethodBase GetTargetMethod() =>
        AccessTools.Method(typeof(ItemUiContext), nameof(ItemUiContext.UnloadWeapon));

    [PatchPrefix]
    private static void Prefix(ItemUiContext __instance, out InventoryEquipment? __state)
    {
        __state = _equipment;
        _equipment = InGameStatus.InRaid ? __instance._equipment : null;
    }

    [PatchFinalizer]
    private static void Finalizer(InventoryEquipment? __state)
    {
        _equipment = __state;
    }

    internal sealed class PrioritizeMagDumpPouchesPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            AccessTools.Method(typeof(ItemManipulator), nameof(ItemManipulator.QuickFindAppropriatePlace));

        [PatchPrefix]
        private static void Prefix(Item item, ref Native.IEnumerable<CompoundItem> targets)
        {
            if (_equipment is not { } equipment || item?.TryCast<Magazine>() == null)
            {
                return;
            }

            var pouches = Common.GetMagDumpPouches(equipment, backpackIncluded: false);
            if (pouches.Count == 0)
            {
                return;
            }

            var preferredTargets = new Native.List<CompoundItem>();
            foreach (var pouch in pouches)
            {
                preferredTargets.Add(pouch);
            }

            foreach (var target in targets)
            {
                preferredTargets.Add(target);
            }

            targets = preferredTargets;
        }
    }
}
