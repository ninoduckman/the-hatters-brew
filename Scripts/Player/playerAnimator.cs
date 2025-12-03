using Godot;
using System;
using System.Collections.Generic;

public partial class playerAnimator : AnimatedSprite2D
{
	private string _currentAnimation = "";
	private static readonly Dictionary<Direction, string> dirCode = new()
    {
        { Direction.Down, "d" },
        { Direction.Up, "u" },
        { Direction.Left, "r" },
        { Direction.Right, "r" }
    };
	// Called when the node enters the scene tree for the first time.
	public override void _Process(double delta)
    {
        String practicalState = Mage.State.ToString();
        if (Mage.State == PlayerState.Interacting || Mage.State == PlayerState.UsingItem) practicalState = "Idle";
        string newAnim = $"{practicalState}_{dirCode[Mage.Facing]}";
		FlipH = Mage.Facing == Direction.Left;

        if (newAnim != _currentAnimation) // only play if it changed
		{
			Play(newAnim);
			_currentAnimation = newAnim;
		}
    }
}
