using System;
using EFT.InventoryLogic;
using Il2CppInterop.Runtime.Injection;
using PackNStrap.Core.Templates;
using WTTClientCommonLib.Attributes;
using Native = Il2CppSystem.Collections.Generic;

namespace PackNStrap.Core.Items;

[CustomParent("680fd1dae5044e670a092e16", typeof(CustomContainerItemClass), typeof(CustomContainerTemplateClass))]
public class CustomContainerItemClass(IntPtr pointer) : SearchableItem(pointer)
{
    public CustomContainerItemClass(string id, CustomContainerTemplateClass template)
        : this(ClassInjector.DerivedConstructorPointer<CustomContainerItemClass>())
    {
        ClassInjector.DerivedConstructorBody(this);
        ClassInjector.InvokeBaseConstructor(this, id, template);

        if (!string.IsNullOrEmpty(template.GridLayoutName))
        {
            Components.Add(new GridLayoutComponent(this, template));
        }

        Components.Add(new TagComponent(this));
    }

    public override Native.IEnumerable<EItemInfoButton> ItemInteractionButtons
    {
        get
        {
            var buttons = new Native.List<EItemInfoButton>(base.ItemInteractionButtons);
            buttons.Add(EItemInfoButton.Open);
            buttons.Add(EItemInfoButton.Tag);
            if (!string.IsNullOrEmpty(GetItemComponent<TagComponent>()?.Name))
            {
                buttons.Add(EItemInfoButton.ResetTag);
            }

            return buttons;
        }
    }
}
