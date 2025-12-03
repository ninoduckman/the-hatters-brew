using Godot;
using System;

public partial class Chest : StaticBody2D, IDamageableInteractable
{
    public int Health { get; set; } = 5;
    public void Damage(int amount, toolType tool)
	{
		if (tool == toolType.Pickaxe)
		{
			Health -= amount;
			if (Health <= 0)
			{
				QueueFree();
				Inventory.SpawnItemInFloor(new ChestItem(), GetParent<Node2D>(), GlobalPosition, true);
			}
		}
	}
    Node2D IDamageableInteractable.GetNode() => this;
    public void Interact()
    {
        Mage.State = PlayerState.UsingItem;
        var animPlayer = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
        animPlayer.Play("open");
    }
}

public class ChestItem : Placeable
{
    public ChestItem() : base("res://assets/items/Chest/Chest.tscn")
	{
		IconTexture = GD.Load<AtlasTexture>("res://assets/items/Chest/Chest.tres");
		breakWith = toolType.Pickaxe;
	}
	public override void Use()
	{
		GD.Print("Statue placed!");
	}
}