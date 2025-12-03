using Godot;

public partial class DroppedItem : Node2D, IInteractable
{
    public Item ItemData { get; private set; }

    private Vector2 basePosition;
    private float time = 0f;
    private float pickupTimer = 0.5f;

    [Export] public float FloatAmplitude = 4f; // how high it bobs
    [Export] public float FloatSpeed = 2f;     // speed of bobbing
    [Export] public float PickupDuration = 0.4f; // how fast it floats to player

    private bool _isBeingPickedUp = false;

    public override void _Ready()
    {
        basePosition = Position;
    }

    public override void _Process(double delta)
    {
        if (_isBeingPickedUp)
            return;

        if (pickupTimer > 0)
        {
            pickupTimer -= (float)delta;
        }

        time += (float)delta * FloatSpeed;
        time %= Mathf.Tau;

        Position = basePosition + new Vector2(0, Mathf.Sin(time) * FloatAmplitude);
    }


    public void SetItem(Item item)
    {
        ItemData = item;
        var sprite = GetNode<Sprite2D>("Sprite2D");
        if (sprite != null && item.IconTexture != null)
            sprite.Texture = item.IconTexture;
    }

    public void Interact()
    {
        if (_isBeingPickedUp || pickupTimer > 0) return; // prevent double pickup
        _isBeingPickedUp = true;

        // Create a tween for smooth movement
        var tween = CreateTween();
        tween.SetEase(Tween.EaseType.Out);
        tween.SetTrans(Tween.TransitionType.Quad);

        // Move to player position
        tween.TweenProperty(this, "position", Mage.Player.Position, PickupDuration);

        // Optionally scale down while moving
        tween.Parallel().TweenProperty(this, "scale", Vector2.Zero, PickupDuration);

        // When finished: add to inventory and free
        tween.Finished += () =>
        {
            Inventory.AddItem(ItemData);
            GD.Print($"Picked up {ItemData.GetType().Name}");
            QueueFree();
        };
    }
}
