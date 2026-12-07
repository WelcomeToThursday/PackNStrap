#if !UNITY_EDITOR
using BepInEx;
using BepInEx.Unity.IL2CPP;
using EFT.InventoryLogic;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using PackNStrap.Core.Items;
using PackNStrap.Core.Templates;
using PackNStrap.Patches;
using SPTushonka.Reflection.Patching;

namespace PackNStrap;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
[BepInDependency("com.sptushonka.core")]
[BepInDependency("com.wtt.commonlib", "4.0.0")]
[BepInDependency("com.cj.useFromAnywhere", BepInDependency.DependencyFlags.SoftDependency)]
internal sealed class PackNStrap : BasePlugin
{
    internal static readonly EquipmentSlot[] BindableSlots =
    [
        EquipmentSlot.FirstPrimaryWeapon,
        EquipmentSlot.SecondPrimaryWeapon,
        EquipmentSlot.Holster,
        EquipmentSlot.Scabbard,
        EquipmentSlot.Pockets,
        EquipmentSlot.TacticalVest,
        EquipmentSlot.ArmBand
    ];

    public override void Load()
    {
        ClassInjector.RegisterTypeInIl2Cpp<CustomContainerTemplateClass>();
        ClassInjector.RegisterTypeInIl2Cpp<CustomContainerItemClass>();
        ClassInjector.RegisterTypeInIl2Cpp<CustomSecureContainerClass>();
        ClassInjector.RegisterTypeInIl2Cpp<CustomBeltItemClass>();

        var useFromAnywhereInstalled = IL2CPPChainloader.Instance.Plugins.ContainsKey("com.cj.useFromAnywhere");
        Enable(new RegisterCustomItemTypesPatch());
        Enable(new GetPrioritizedGridsForUnloadedObjectPatch());
        Enable(new ConfigureArmbandSlotPatch(addToInventoryLists: !useFromAnywhereInstalled));
        Enable(new UnloadWeaponPatch());
        Enable(new UnloadWeaponPatch.PrioritizeMagDumpPouchesPatch());
        Enable(new FindSlotForPickupPatch());

        if (useFromAnywhereInstalled)
        {
            return;
        }

        Inventory.FastAccessSlots = new Il2CppStructArray<EquipmentSlot>([EquipmentSlot.Pockets, EquipmentSlot.TacticalVest, EquipmentSlot.ArmBand]);
        Inventory.BindAvailableSlotsExtended = BindableSlots;
        InventoryEquipment.TraderServicesEligibleSlots = new Il2CppStructArray<EquipmentSlot>(
        [
            EquipmentSlot.Backpack,
            EquipmentSlot.TacticalVest,
            EquipmentSlot.Pockets,
            EquipmentSlot.SecuredContainer,
            EquipmentSlot.ArmBand
        ]);

        Enable(new IsAtBindablePlacePatch());
        Enable(new IsAtReachablePlacePatch());
        Enable(new GetThrowablePriorityGrenadesListPatch());
    }

    private void Enable(ModulePatch patch)
    {
        try
        {
            patch.Enable();
        }
        catch (System.Exception exception)
        {
            Log.LogError($"Failed to enable {patch.GetType().Name}: {exception}");
        }
    }
}
#endif
