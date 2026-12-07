using HarmonyLib;
using SPTushonka.Reflection.Patching;
using System.Reflection;
using PackNStrap.Core.Items;
using EFT.InventoryLogic;
using Il2CppInterop.Runtime;

namespace PackNStrap.Patches
{
    internal class RegisterCustomItemTypesPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(ItemSorter), nameof(ItemSorter.Init));
        }

        [PatchPostfix]
        public static void PatchPostfix()
        {
            RegisterCustomTypes();
        }

        private static void RegisterCustomTypes()
        {
            foreach (var type in new[]
                     {
                         Il2CppType.Of<CustomContainerItemClass>(),
                         Il2CppType.Of<CustomSecureContainerClass>(),
                         Il2CppType.Of<CustomBeltItemClass>()
                     })
            {
                if (!ItemSorter._itemSuccessors.Contains(type))
                {
                    ItemSorter._itemSuccessors.Add(type);
                }
            }
        }
    }
}
