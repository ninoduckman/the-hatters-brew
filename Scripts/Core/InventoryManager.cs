using Godot;
using System;
using System.Collections.Generic;

// Represents one inventory slot
public class SlotItem
{
	public Item ItemData;
	public int Amount;

	public SlotItem(Item item, int amount = 1)
	{
		ItemData = item;
		Amount = amount;
	}
}

// Core inventory logic (no UI dependencies)
public static class Inventory
{
	public static int MaxSlots = 30;
	public static int selectedSlot = 1;
	private static SlotItem[] slots = new SlotItem[MaxSlots];
	public static ColorRect itemSelect;

	public static event Action<int, SlotItem> OnSlotChanged;

	public static void AddItem(Item item)
	{
		// Try to stack first
		for (int i = 0; i < slots.Length; i++)
		{
			if (slots[i] != null && slots[i].ItemData.GetType() == item.GetType())
			{
				slots[i].Amount++;
				OnSlotChanged?.Invoke(i, slots[i]);
				return;
			}
		}

		// Find empty slot
		for (int i = 0; i < slots.Length; i++)
		{
			if (slots[i] == null)
			{
				slots[i] = new SlotItem(item, 1);
				OnSlotChanged?.Invoke(i, slots[i]);
				return;
			}
		}

		GD.Print("Inventory full!");
	}

	public static void SetSlot(int index, SlotItem slotItem)
	{
		if (index < 0 || index >= slots.Length)
		{
			GD.Print("Invalid slot index!");
			return;
		}

		slots[index] = slotItem;
		OnSlotChanged?.Invoke(index, slots[index]);
	}

	public static void RemoveItem(int index)
	{
		if (index < 0 || index >= slots.Length || slots[index] == null)
		{
			GD.Print("Invalid slot index or empty slot!");
			return;
		}

		slots[index].Amount--;
		if (slots[index].Amount <= 0)
			slots[index] = null;

		OnSlotChanged?.Invoke(index, slots[index]);
	}

	public static SlotItem GetSlot(int index) => slots[index];
	public static void SelectSlot(int index)
	{
		if (index < 0 || index >= slots.Length)
			return;

		Inventory.selectedSlot = index;
		Inventory.itemSelect.Position = new Vector2(-5, (index - 4) * 40);
	}

	public static void DropItem(int index, Node2D itemParent, Vector2 dropPosition)
	{
		if (index < 0 || index >= slots.Length || slots[index] == null)
		{
			GD.Print("Invalid slot index or empty slot!");
			return;
		}

		Item item = slots[index].ItemData;
		RemoveItem(index);

		SpawnItemInFloor(item, itemParent, dropPosition, false);
	}

	public static void SpawnItemInFloor(Item item, Node2D itemParent, Vector2 position, bool dropAnimation)
	{
		// Load the default dropped item scene
		PackedScene droppedScene = (PackedScene)GD.Load("res://assets/items/DroppedItem.tscn");
		Node2D droppedInstance = droppedScene.Instantiate<Node2D>();

		// Position it where we want to drop
		droppedInstance.Position = position;

		// Assign item data to dropped instance
		if (droppedInstance is DroppedItem droppedItem)
		{
			droppedItem.SetItem(item);
		}

		// Add to the parent node in the scene (e.g. your Items container)
		itemParent.AddChild(droppedInstance);
	}
}

// Handles UI for the inventory
public partial class InventoryManager : CanvasGroup
{
	private List<ColorRect> slotUI = new List<ColorRect>();

	public override void _Ready()
	{
		foreach (Node child in GetChildren())
		{
			if (child is ColorRect slot)
			{
				if (slot.Name.ToString() == "ItemSelect")
					Inventory.itemSelect = slot;
				else
					slotUI.Add(slot);
			}
		}

		// Subscribe to inventory changes
		Inventory.OnSlotChanged += UpdateSlot;
	}

	private void UpdateSlot(int index, SlotItem slotItem)
	{
		if (index < 0 || index >= slotUI.Count)
			return;

		var slot = slotUI[index];

		if (slotItem != null)
		{
			// Example: Update icon and amount label
			TextureRect icon = slot.GetNode<TextureRect>("icon");
			Label amountLabel = slot.GetNode<Label>("amount");

			icon.Texture = slotItem.ItemData.IconTexture;
			amountLabel.Text = slotItem.Amount.ToString();
		}
		else
		{
			TextureRect icon = slot.GetNode<TextureRect>("icon");
			Label amountLabel = slot.GetNode<Label>("amount");
			icon.Texture = null;
			amountLabel.Text = "";
		}
	}
	
}
