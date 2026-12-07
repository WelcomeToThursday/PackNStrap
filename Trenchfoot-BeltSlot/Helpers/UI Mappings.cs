using Comfort.Common;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.DragAndDrop;
using TMPro;
using UnityEngine;

namespace BeltSlot.Helpers;

internal sealed class UI_Mappings
{
    private const string ArmbandSlot = "ArmBand Slot";
    private const string ContainerSlots = "Containers Panel/Containers Scrollview/Content";
    private const string EquipmentSlots = "EquipmentScrollview/Gear Panel Build";

    public GameObject? LootArmBand { get; private set; }
    public GameObject? LootBeltSlot { get; private set; }
    public GameObject? ArmBandSlot { get; private set; }
    public GameObject? BeltSlot { get; private set; }
    public GameObject? InsuranceArmBand { get; private set; }
    public GameObject? InsuranceBelt { get; private set; }
    public GameObject? BuildArmbandSlot { get; private set; }
    public GameObject? BuildBeltSlot { get; private set; }
    public GameObject? DeployArmbandSlot { get; private set; }
    public GameObject? DeployBeltSlot { get; private set; }
    public GameObject? ScavArmBandSlot { get; private set; }
    public GameObject? ScavBeltSlot { get; private set; }

    public Slot? GetBuildPanelSlot()
    {
        if (!Singleton<MenuUI>.Instantiated)
        {
            return null;
        }

        var panel = Find(Singleton<MenuUI>.Instance.EquipmentBuildsScreen.transform, "Panels/Gear Panel/ViewPanel");
        BuildArmbandSlot = Find(panel, $"{EquipmentSlots}/{ArmbandSlot}")?.gameObject;
        BuildBeltSlot = Find(panel, $"{ContainerSlots}/{ArmbandSlot}")?.gameObject;
        return InitializeBeltSlot(BuildBeltSlot);
    }

    public Slot? GetDeployPanelSlot(PlayerEquipmentWindow window)
    {
        var panel = Find(window.transform, "Inner/Contents");
        DeployArmbandSlot = Find(panel, $"{EquipmentSlots}/{ArmbandSlot}")?.gameObject;
        DeployBeltSlot = Find(panel, $"{ContainerSlots}/{ArmbandSlot}")?.gameObject;
        return InitializeBeltSlot(DeployBeltSlot);
    }

    public Slot? GetInsuranceScreenSlot()
    {
        if (!Singleton<MenuUI>.Instantiated)
        {
            return null;
        }

        var screen = Singleton<MenuUI>.Instance.MatchmakerInsuranceScreen;
        var panel = Find(screen.transform, "ItemsPanel/Complex Loot Panel/Containers Scrollview/Content");
        InsuranceArmBand = Find(panel, $"Gear Panel Template(Clone)/{ArmbandSlot}")?.gameObject;
        InsuranceBelt = Find(panel, ArmbandSlot)?.gameObject;
        return InitializeBeltSlot(InsuranceBelt);
    }

    public Slot? GetInventorySlot()
    {
        var screen = GetInventoryScreen();
        var left = Find(screen, "Items Panel/LeftSide");
        ArmBandSlot = Find(left, $"Left Panel/Gear Panel/{ArmbandSlot}")?.gameObject;
        BeltSlot = Find(left, $"Containers Panel/Scrollview Parent/Containers Scrollview/Content/{ArmbandSlot}")?.gameObject;
        return InitializeBeltSlot(BeltSlot);
    }

    public Slot? GetComplexLootSlot()
    {
        var screen = GetInventoryScreen();
        var panel = Find(screen, "Items Panel/Stash Panel/Complex Loot Panel/Containers Scrollview/Content");
        LootArmBand = Find(panel, $"Gear Panel Template(Clone)/{ArmbandSlot}")?.gameObject;
        LootBeltSlot = Find(panel, ArmbandSlot)?.gameObject;
        return InitializeBeltSlot(LootBeltSlot);
    }

    public Slot? GetScavLootTransferSlot()
    {
        if (!Singleton<CommonUI>.Instantiated)
        {
            return null;
        }

        var screen = Singleton<CommonUI>.Instance.ScavengerInventoryScreen.transform;
        ScavArmBandSlot = Find(screen, $"Items Panel/Left Panel/Gear Panel/{ArmbandSlot}")?.gameObject;
        ScavBeltSlot = Find(screen, $"Items Panel/Containers Panel/Scrollview Parent/Containers Scrollview/Content/{ArmbandSlot}")?.gameObject;
        return InitializeBeltSlot(ScavBeltSlot);
    }

    private static Transform? GetInventoryScreen() =>
        Singleton<CommonUI>.Instantiated ? Singleton<CommonUI>.Instance.InventoryScreen.transform : null;

    private static Transform? Find(Transform? root, string path)
    {
        if (root == null)
        {
            return null;
        }

        var child = root.Find(path);
        return child == null ? null : child;
    }

    private static Slot? InitializeBeltSlot(GameObject? belt)
    {
        if (belt == null)
        {
            return null;
        }

        var header = Child(Child(belt.transform, 0), 1);
        var label = Child(header, 2)?.GetComponent<TextMeshProUGUI>();
        if (label != null)
        {
            label.text = "BELT";
        }

        var slotView = belt.GetComponent<SlotView>();
        return slotView == null ? null : slotView.Slot;
    }

    private static Transform? Child(Transform? parent, int index) =>
        parent == null || parent.childCount <= index ? null : parent.GetChild(index);

    public static void ToggleBeltVisuals(bool empty, GameObject? target)
    {
        var panel = target == null ? null : Child(target.transform, 1);
        if (panel != null && panel.childCount > 5)
        {
            ToggleSlotVisuals(panel, 0, empty);
        }
    }

    public static void ToggleArmbandVisuals(bool empty, GameObject? target)
    {
        if (target != null && target.transform.childCount > 8)
        {
            ToggleSlotVisuals(target.transform, 4, empty);
        }
    }

    private static void ToggleSlotVisuals(Transform panel, int firstChild, bool empty)
    {
        panel.GetChild(firstChild).gameObject.SetActive(empty);
        panel.GetChild(firstChild + 1).gameObject.SetActive(empty);
        panel.GetChild(firstChild + 2).gameObject.SetActive(empty);
        panel.GetChild(firstChild + 3).gameObject.SetActive(!empty);
        panel.GetChild(firstChild + 4).gameObject.SetActive(!empty);
    }
}
