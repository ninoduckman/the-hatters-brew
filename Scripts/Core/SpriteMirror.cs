using Godot;
using System;

[Tool]
public partial class SpriteMirror : AnimatedSprite2D
{
    private AnimatedSprite2D parentSprite;

    public override void _Ready()
    {
        parentSprite = GetParent() as AnimatedSprite2D;
        if (parentSprite == null)
        {
            GD.PrintErr("Parent is not an AnimatedSprite2D!");
            QueueFree();
        }
    }

    public override void _Process(double delta)
    {
        if (parentSprite == null) return;

        // Copy animation and frame
        Animation = parentSprite.Animation;
        Frame = parentSprite.Frame;

        // Copy flip and scale if needed
        FlipH = parentSprite.FlipH;
        FlipV = parentSprite.FlipV;
        Scale = parentSprite.Scale;
    }
}
