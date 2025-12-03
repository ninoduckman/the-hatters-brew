using Godot;
using System;

public partial class InventoryOut : ColorRect
{
    public override bool _CanDropData(Vector2 atPosition, Variant data)
    {
        return data.VariantType == Variant.Type.Int;
    }

    public override void _DropData(Vector2 atPosition, Variant data)
    {
        if (data.VariantType != Variant.Type.Int || (int)data == -1) return;
        int fromIndex = (int)data;

        // Remove item from inventory
        var fromItem = Inventory.GetSlot(fromIndex);
        if (fromItem != null)
        {
            var itemsNode = GetTree().Root.GetNode<Node2D>("Node2D/Items");
            Inventory.DropItem(fromIndex, itemsNode, Mage.Player.Position);
        }
    }
    public override void _GuiInput(InputEvent @event)
    {
        if (@event is InputEventMouseButton mb)
        {
            if (mb.ButtonIndex == MouseButton.Left && mb.Pressed)
            {
                GetParent<MenuHandler>()?.ToggleMenu();
            }
        }
    }
}
