using System;
using EFT.InventoryLogic;
using WTTClientCommonLib.Attributes;

namespace PackNStrap.Core.Templates;

[CustomParent("680fce2ec7b9b222270f074c", null, typeof(CustomContainerTemplateClass))]
// Use the game's native layout field so it remains tracked across template cloning and garbage collection.
public class CustomContainerTemplateClass(IntPtr pointer)
    : BackpackTemplate(pointer);
