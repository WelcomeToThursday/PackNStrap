using System.Reflection;
using EFT;
using EFT.Achievements;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using EFT.Prestige;
using EFT.Quests;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace BeltSlot.Patches;

internal sealed class InventoryScreenPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() =>
        AccessTools.Method(typeof(InventoryScreen), nameof(InventoryScreen.Show),
        [
            typeof(IHealthController), typeof(InventoryController), typeof(QuestController),
            typeof(AchievementsController), typeof(PrestigeController), typeof(CompoundItem),
            typeof(EInventoryTab), typeof(IEftSession), typeof(ItemContext), typeof(bool)
        ]);

    [PatchPostfix]
    private static void Postfix(InventoryScreen __instance)
    {
        var plugin = Plugin.Instance;
        plugin.InventoryScreen = __instance;
        plugin.InventoryScreenLoaded = true;
        plugin.IsScav = false;
        plugin.SetPlayerArmbandSlotOnOpen();
    }
}
