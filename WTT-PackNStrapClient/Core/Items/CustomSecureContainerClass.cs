using System;
using EFT.InventoryLogic;
using Il2CppInterop.Runtime.Injection;
using PackNStrap.Core.Templates;
using WTTClientCommonLib.Attributes;
using Native = Il2CppSystem.Collections.Generic;

namespace PackNStrap.Core.Items;

[CustomParent("68154651f849fb4e7d816738", typeof(CustomSecureContainerClass), typeof(CustomContainerTemplateClass))]
public class CustomSecureContainerClass(IntPtr pointer) : SearchableItem(pointer)
{
    public CustomSecureContainerClass(string id, CustomContainerTemplateClass template)
        : this(ClassInjector.DerivedConstructorPointer<CustomSecureContainerClass>())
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
