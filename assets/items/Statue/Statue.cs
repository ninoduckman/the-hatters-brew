using Godot;
using System;

public partial class Statue : StaticBody2D, IDamageableInteractable
{
	int counter = 0;
	public int Health { get; set; } = 20;
	Node2D IDamageableInteractable.GetNode() => this;
	public void Interact()
	{
		Mage.State = PlayerState.Interacting;
		GD.Print(Mage.State);
		if (counter <= 5)
		{
			Dialogue.Show("Statue", getStatue, "Your pockets got heavier...", "...", "Where are you keeping all this stuff anyways?");
			counter++;
		}
		else
		{
			Dialogue.Show("Statue", null, "Aight bro thats enough :withering_rose:");
		}
	}
	public void Damage(int amount, toolType tool)
	{
		if (tool == toolType.Pickaxe)
		{
			Health -= amount;
			if (Health <= 0)
			{
				QueueFree();
				Inventory.SpawnItemInFloor(new StatueItem(), GetParent<Node2D>(), GlobalPosition, true);
			}
		}
	}

	void getStatue()
	{
		GetNode<GpuParticles2D>("Particles").Emitting = true;
		Inventory.AddItem(new StatueItem());
	}
}
public class StatueItem : Placeable
{
	public StatueItem() : base("res://assets/items/Statue/Statue.tscn")
	{
		IconTexture = GD.Load<AtlasTexture>("res://assets/items/Statue/statue.tres");
		breakWith = toolType.Pickaxe;
	}
	public override void Use()
	{
		GD.Print("Statue placed!");
	}
}
