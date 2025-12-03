using Godot;

public partial class ItemSlot : Control
{
    //show in inspector
    [Export] public int SlotIndex = 0; // which slot in the inventory this represents (0-based)

    public override void _Ready()
{
    if (Name.ToString().StartsWith("ItemSlot") &&
        int.TryParse(Name.ToString().Substring(8), out int index)) // 8 is length of "ItemSlot"
    {
            SlotIndex = index - 1;
    }
    else
    {
        GD.PrintErr("Invalid ItemSlot name: " + Name);
        SlotIndex = -1; // or some default
    }
}

    public override Variant _GetDragData(Vector2 atPosition)
    {
        var slotItem = Inventory.GetSlot(SlotIndex);
        if (slotItem == null) return -1; // nothing to drag

        // Drag preview (icon)
        var preview = new TextureRect
        {
            Texture = slotItem.ItemData.IconTexture,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            Size = new Vector2(32, 32),
            Modulate = new Color(1, 1, 1, 0.7f) // semi-transparent
        };
        preview.ZIndex = 1000; // ensure on top
        GD.Print("Dragging item from slot " + SlotIndex);
        SetDragPreview(preview);

        // Pass along which slot we came from
        return SlotIndex;
    }

    public override bool _CanDropData(Vector2 atPosition, Variant data)
    {
        // Only allow dropping if data is a valid slot index
        return data.VariantType == Variant.Type.Int && (int)data != SlotIndex;
    }

    public override void _DropData(Vector2 atPosition, Variant data)
    {
        if (data.VariantType != Variant.Type.Int || (int)data == -1) return;
        int fromIndex = (int)data;
        int toIndex = SlotIndex;

        // Swap items in inventory
        var fromItem = Inventory.GetSlot(fromIndex);
        var toItem = Inventory.GetSlot(toIndex);

        Inventory.SetSlot(fromIndex, toItem);
        Inventory.SetSlot(toIndex, fromItem);
    }
}
