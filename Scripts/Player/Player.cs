using Godot;
using System;
using System.Collections.Generic;

#region Enums & Static Class
public enum PlayerState
{
    Idle,
    Walking,
    Interacting,
    UsingItem,
    Paused
}

public enum Direction
{
    Down,
    Up,
    Left,
    Right
}

public static class Mage
{
    public static PlayerState State { get; set; } = PlayerState.Idle;
    public static Direction Facing { get; set; } = Direction.Down;
    public static Item[] Inventory { get; set; } = new Item[12];
    public static Vector2 Position { get; set; } = Vector2.Zero;
    public static Player Player { get; set; }
}
#endregion

public partial class Player : CharacterBody2D
{
    #region Constants & Fields
    private const float Speed = 135.0f;
    private float swingTimer = 0f;

    private Area2D _interactArea;
    private Area2D _attackArea;
    private readonly List<IInteractable> _interactables = new();
    public readonly List<IDamageableInteractable> _damagables = new();
    private Node2D _itemParent;
    private Tween _shakeTween;

    #endregion

    #region Godot Lifecycle
    public override void _Ready()
    {
        // Cache references
        _interactArea = GetNode<Area2D>("InteractArea");
        _itemParent = GetNode<Node2D>("..");
        _attackArea = GetNode<Area2D>("AttackArea");


        if (_interactArea == null)
        {
            GD.PrintErr("InteractArea not found in Player scene.");
            return;
        }

        // Connect signals
        _interactArea.BodyEntered += OnInteractBodyEntered;
        _interactArea.BodyExited += OnInteractBodyExited;

        _attackArea.BodyEntered += OnAttackAreaBodyEntered;
        _attackArea.BodyExited += OnAttackAreaBodyExited;

        // Static reference
        Mage.Player = this;

        // Starter item
        Inventory.AddItem(new Pickaxe());
        Inventory.SelectSlot(Inventory.selectedSlot);
    }

    public override void _PhysicsProcess(double delta)
    {
        UpdateMovement();
        HandleInput();
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is not InputEventKey { Pressed: true, Echo: false } keyEvent)
            return;

        // 1–6 keys select slots
        if (keyEvent.Keycode is >= Key.Key1 and <= Key.Key6)
        {
            int slotIndex = (int)(keyEvent.Keycode - Key.Key1 + 1);
            Inventory.SelectSlot(slotIndex);
        }
    }
    #endregion

    #region Movement
    private void UpdateMovement()
    {
        Vector2 velocity = Velocity;
        Mage.Position = Position; // Sync Mage static position

        if (Mage.State > PlayerState.Walking)
        {
            velocity = Vector2.Zero;
        }
        else
        {
            Vector2 inputDir = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down").Normalized();

            if (inputDir != Vector2.Zero)
            {
                velocity = inputDir * Speed;
                Mage.State = PlayerState.Walking;
                UpdateDirection(inputDir);
            }
            else
            {
                velocity = Vector2.Zero;
                Mage.State = PlayerState.Idle;
            }
        }

        Velocity = velocity;
        MoveAndSlide();
    }

    private void UpdateDirection(Vector2 input)
    {
        if (input == Vector2.Zero) return;

        // Axis priority
        Mage.Facing = Mathf.Abs(input.X) > Mathf.Abs(input.Y)
            ? (input.X > 0 ? Direction.Right : Direction.Left)
            : (input.Y > 0 ? Direction.Down : Direction.Up);

        // Rotate interact area
        _interactArea.Rotation = Mage.Facing switch
        {
            Direction.Down => 0,
            Direction.Up => Mathf.Pi,
            Direction.Left => Mathf.Pi / 2,
            Direction.Right => -Mathf.Pi / 2,
            _ => _interactArea.Rotation
        };
        _attackArea.Rotation = _interactArea.Rotation;
    }
    #endregion

    #region Input Handling
    private void HandleInput()
    {
        if (Input.IsActionJustPressed("interact"))
        {
            if (Mage.State == PlayerState.Interacting)
                Dialogue.Next();
            else
                Interact();
        }
        if (Mage.State > PlayerState.Walking) return;

        if (Input.IsActionJustPressed("use"))
        {
            Item item = Inventory.GetSlot(Inventory.selectedSlot - 1)?.ItemData;
            if (item == null) return;

            if (item is Placeable placeable)
                placeable.Place(GetGlobalMousePosition(), _itemParent, GetWorld2D());
            else
                item.Use();
        }

        if (Input.IsActionJustPressed("drop"))
        {
            Inventory.DropItem(Inventory.selectedSlot - 1, _itemParent, Position);
        }
    }
    #endregion

    #region Interaction
    private void OnInteractBodyEntered(Node body)
    {
        if(body is DroppedItem droppedItem)
        {
            droppedItem.Interact();
            return;
        }
        if (body is IInteractable interactable)
            _interactables.Add(interactable);
    }

    private void OnInteractBodyExited(Node body)
    {
        if (body is IInteractable interactable)
            _interactables.Remove(interactable);
    }
    private void OnAttackAreaBodyEntered(Node2D body)
    {
        if (body is IDamageableInteractable interactable)
        {
            _damagables.Add(interactable);
        }
    }

    private void OnAttackAreaBodyExited(Node2D body)
    {
        if (body is IDamageableInteractable interactable)
        {
            _damagables.Remove(interactable);
        }
    }

    public void Interact()
    {
        if (_interactables.Count > 0)
        {
            _interactables[0].Interact();
        }
    }

    public void Damage(int amount, toolType tool)
    {
        if (_damagables.Count > 0)
        {
            IDamageableInteractable closest = null;
            float closestDist = float.MaxValue;
            Vector2 mousePos = GetGlobalMousePosition();

            foreach (var damagable in _damagables)
            {
                Node2D checkNode = damagable.GetNode();
                float dist = checkNode.GlobalPosition.DistanceTo(mousePos);
                if (dist < closestDist && dist < 50) // 50 pixels max range
                {
                    closestDist = dist;
                    closest = damagable;
                }
            }
            closest?.Damage(amount, tool);
            
            if (closest?.Health <= 0)
            {
                _shakeTween = null;
                GD.Print("Node is no longer in the scene tree.");
                return;
            }

            if (closest is Node2D node)
            {
                Sprite2D sprite = node.GetNode<Sprite2D>("Sprite");
                // If a shake tween is already running, kill it so we don’t stack them
                if (_shakeTween?.IsRunning() ?? false) return;

                _shakeTween = sprite.CreateTween();

                Vector2 originalPos = sprite.Position;

                for (int i = 0; i < 5; i++)
                {
                    _shakeTween.TweenProperty(
                        sprite,
                        "position",
                        originalPos + new Vector2(GD.RandRange(-4, 4), GD.RandRange(-4, 4)),
                        0.03f
                    );
                }

                _shakeTween.TweenProperty(sprite, "position", originalPos, 0.03f);
            }
            
        }
        else
        {
            GD.Print("No damageable interactables in range.");
        }
    }
    #endregion
}
