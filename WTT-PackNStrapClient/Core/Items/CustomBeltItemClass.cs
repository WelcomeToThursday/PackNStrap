using System;
using EFT.InventoryLogic;
using Il2CppInterop.Runtime.Injection;
using PackNStrap.Core.Templates;
using WTTClientCommonLib.Attributes;
using Native = Il2CppSystem.Collections.Generic;

namespace PackNStrap.Core.Items;

[CustomParent("6815465859b8c6ff13f94026", typeof(CustomBeltItemClass), typeof(CustomContainerTemplateClass))]
public class CustomBeltItemClass(IntPtr pointer) : SearchableItem(pointer)
{
    public CustomBeltItemClass(string id, CustomContainerTemplateClass template)
        : this(ClassInjector.DerivedConstructorPointer<CustomBeltItemClass>())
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
            buttons.Add(EItemInfoButton.Tag);
            if (!string.IsNullOrEmpty(GetItemComponent<TagComponent>()?.Name))
            {
                buttons.Add(EItemInfoButton.ResetTag);
            }

            return buttons;
        }
    }
}
