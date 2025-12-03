using Godot;
using System;

public class Pickaxe : Tool
{
    public Pickaxe()
        : base(toolType.Pickaxe, 5)
    {
        IconTexture = GD.Load<AtlasTexture>("res://assets/items/Pickaxe/pickaxe.tres");
    }

    public override void Use()
    {
        base.Use();
        Mage.Player.Damage(Power, ToolType);
    }

}