using Godot;
using System;
using System.Collections.Generic;

public partial class MenuHandler : Control
{
    private ColorRect _panel;            // The ColorRect under Menu
    private Control _slotsContainer;     // The "Slots" node inside the ColorRect
    private readonly List<Control> _slotUI = new(); // Each ItemSlotX (must contain "icon" and "amount")


    public override void _Ready()
    {
        // Accept either new structure "ColorRect" or the old name "Inventory" as a fallback
        _panel = GetNodeOrNull<ColorRect>("ColorRect") ?? GetNodeOrNull<ColorRect>("Inventory");
        if (_panel == null)
        {
            GD.PushError("MenuHandler: Could not find 'ColorRect' (or 'Inventory') as a direct child of Menu.");
            return;
        }

        Visible = false;

        _slotsContainer = _panel.GetNodeOrNull<Control>("Slots");
        if (_slotsContainer == null)
        {
            GD.PushError("MenuHandler: Could not find 'Slots' inside the ColorRect.");
        }
        else
        {
            // Collect all ItemSlot* (order matters)
            foreach (Node child in _slotsContainer.GetChildren())
            {
                if (child is Control c)
                    _slotUI.Add(c);
            }
        }

        // Subscribe to inventory changes (same pattern as InventoryManager)
        Inventory.OnSlotChanged += UpdateSlot;  // :contentReference[oaicite:2]{index=2}

        // Initial draw with current state
        for (int i = 0; i < _slotUI.Count && i < Inventory.MaxSlots; i++)
            UpdateSlot(i, Inventory.GetSlot(i)); // :contentReference[oaicite:3]{index=3}
    }

    public override void _ExitTree()
    {
        Inventory.OnSlotChanged -= UpdateSlot; // avoid dangling handlers
    }

    public override void _Process(double delta)
    {
        if (Mage.State == PlayerState.Interacting) return;

        if (Input.IsActionJustPressed("ui_pause"))
        {
            ToggleMenu();
        }
    }
    public void ToggleMenu()
    {
        bool show = !Visible;
            Visible = show;

        if (show)
        {
            Mage.State = PlayerState.Paused;
            Mage.Facing = Direction.Down;


            // Refresh visible data on open
            for (int i = 0; i < _slotUI.Count && i < Inventory.MaxSlots; i++)
                UpdateSlot(i, Inventory.GetSlot(i)); // :contentReference[oaicite:4]{index=4}
        }
        else
        {
            Mage.State = PlayerState.Idle;
        }
    }

    private void UpdateSlot(int index, SlotItem slotItem)
    {
        if (index < 0 || index >= _slotUI.Count) return;

        var slot = _slotUI[index];
        var icon = slot.GetNodeOrNull<TextureRect>("icon");
        var amountLabel = slot.GetNodeOrNull<Label>("amount");

        if (icon == null || amountLabel == null)
        {
            GD.PushWarning($"MenuHandler: Slot #{index} missing 'icon' or 'amount' node.");
            return;
        }

        if (slotItem != null)
        {
            icon.Texture = slotItem.ItemData.IconTexture; // same idea as InventoryManager update logic :contentReference[oaicite:5]{index=5}
            amountLabel.Text = slotItem.Amount.ToString();
            icon.Visible = true;
        }
        else
        {
            icon.Texture = null;
            amountLabel.Text = "";
            icon.Visible = false;
        }
    }
}
