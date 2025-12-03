
using Godot;

public class Item
{
    public Texture2D IconTexture { get; protected set; }
    public void PickUp() { }
    public void Drop()
    {

    }
    virtual public void Use() { GD.Print("not overriding"); }
}
public enum toolType
{
    None,
    Pickaxe,
    Axe,
    Hammer
}

public enum InteractableType
{
    Object,
    NPC,
    Environment
}

public class Placeable : Item
{
    private string scenePath { get; set; }
    public int health = 1;
    public toolType breakWith = toolType.None;

    Node2D instance { get; set; }


    public Placeable(string scenePath)
    {
        this.scenePath = scenePath;
    }
    public void Place(Vector2 worldMousePos, Node parentNode, World2D world)
    {
        var scene = GD.Load<PackedScene>(scenePath);
        if (scene == null)
        {
            GD.PrintErr("Failed to load scene at: " + scenePath);
            return;
        }

        int gridSize = 32;
        Vector2 snappedPos = new Vector2(
            Mathf.Round(worldMousePos.X / gridSize) * gridSize,
            Mathf.Round(worldMousePos.Y / gridSize) * gridSize
        );

        float placeRange = 128f;
        if (Mage.Position.DistanceTo(snappedPos) <= placeRange)
        {
            var spaceState = world.DirectSpaceState;

            // 80% sized box
            var shape = new RectangleShape2D();
            shape.Size = new Vector2(gridSize * 0.8f, gridSize * 0.8f);

            var transform = new Transform2D(0, snappedPos);

            var query = new PhysicsShapeQueryParameters2D
            {
                Shape = shape,
                Transform = transform,
                CollisionMask = uint.MaxValue,
                CollideWithBodies = true,
                CollideWithAreas = true
            };

            var result = spaceState.IntersectShape(query, 1);
            if (result.Count > 0)
            {
                GD.Print("Blocked, cannot place here.");
                return;
            }

            instance = scene.Instantiate<Node2D>();
            instance.Position = snappedPos;
            parentNode.AddChild(instance);
            Inventory.RemoveItem(Inventory.selectedSlot - 1);
        }
    }

    public void Damage(int amount)
    {
        health -= amount;
        GD.Print("Damaged! Health now: " + health);
        if (health <= 0)
        {
            instance.QueueFree();
            GD.Print("Item destroyed!");
        }
    }
}

public class Tool : Item
{
    public toolType ToolType { get; private set; } = toolType.None;
    public int Power { get; private set; } = 1;
    public Vector2 AttackAreaSize { get; set; } = new Vector2(20, 20);

    public Tool(toolType type, int power)
    {
        ToolType = type;
        Power = power;
    }

    public override void Use()
    {
        var attackArea = Mage.Player.GetNode<Area2D>("AttackArea");
        attackArea.Monitoring = true;
    }
}

public interface IInteractable
{
    void Interact();
}

public interface IDamageableInteractable : IInteractable
{
    int Health { get; set; }
    void Damage(int amount, toolType tool);
    Node2D GetNode();
}