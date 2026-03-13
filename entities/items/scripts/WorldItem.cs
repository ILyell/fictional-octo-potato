using Godot;
using System;
using System.Threading.Tasks;

public partial class WorldItem : Node2D, IInteractable
{
    [Export] public Interactable Interactable;
    [Export] public AnimatedSprite2D WorldAnimation;
    [Export] public Color HoverOutlineColor = Colors.White;
    [Export] public Area2D HoverArea;
    [Export] CollisionShape2D InteractArea;
    [Export] public float HoverOutlineThickness = 2.0f;
    [Export] public ItemData Data;

    private ShaderMaterial _mat;

    public override void _Ready()
    {
        LogService.Log(LogLevel.Info, $"WorldItem _Ready start: {Name}", "WorldItem");

        ApplyData();
        UpdateCollisionFromSprite();

        if (HoverArea == null)
        {
            LogService.Log(LogLevel.Error, "HoverArea not assigned on WorldItem", "WorldItem");
            return;
        }

        if (WorldAnimation == null)
        {
            LogService.Log(LogLevel.Error, "WorldAnimation not assigned on WorldItem", "WorldItem");
            return;
        }

        HoverArea.InputPickable = true;

        if (WorldAnimation.Material != null)
        {
            WorldAnimation.Material = (Material)WorldAnimation.Material.Duplicate();
            LogService.Log(LogLevel.Debug, "Duplicated WorldAnimation material for instance safety", "WorldItem");
        }

        _mat = WorldAnimation.Material as ShaderMaterial;
        if (_mat == null)
        {
            LogService.Log(LogLevel.Error, "WorldAnimation.Material is not a ShaderMaterial", "WorldItem");
            return;
        }

        _mat.SetShaderParameter("enabled", false);
        _mat.SetShaderParameter("outline_color", HoverOutlineColor);
        _mat.SetShaderParameter("thickness", HoverOutlineThickness);

        LogService.Log(
            LogLevel.Debug,
            $"Initialized hover outline. color={HoverOutlineColor}, thickness={HoverOutlineThickness}",
            "WorldItem");

        HoverArea.MouseEntered += OnMouseEntered;
        HoverArea.MouseExited += OnMouseExited;

        LogService.Log(LogLevel.Debug, "Connected hover signals", "WorldItem");

        LogService.Log(LogLevel.Info, $"WorldItem _Ready complete: {Name}", "WorldItem");
    }

    private void OnMouseEntered()
    {
        _mat?.SetShaderParameter("enabled", true);

        LogService.Log(LogLevel.Debug, $"Hover enter on item: {Data?.Name}", "WorldItem");
    }

    private void OnMouseExited()
    {
        _mat?.SetShaderParameter("enabled", false);

        LogService.Log(LogLevel.Debug, $"Hover exit on item: {Data?.Name}", "WorldItem");
    }

    public string GetContextLabel()
    {
        LogService.Log(LogLevel.Debug, $"GetContextLabel called for {Data?.Name}", "WorldItem");
        return Data.Name;
    }

    public bool CanInteract(Character actor)
    {
        if (actor == null)
        {
            LogService.Log(LogLevel.Warning, "CanInteract called with null actor", "WorldItem");
            return false;
        }

        float dist = actor.GlobalPosition.DistanceTo(GlobalPosition);
        bool result = dist < 32f;

        LogService.Log(
            LogLevel.Debug,
            $"CanInteract actor={actor.Name}, distance={dist}, result={result}",
            "WorldItem");

        return result;
    }

    public void Interact(Character character)
    {
        if (character == null || Data == null)
        {
            LogService.Log(
                LogLevel.Warning,
                $"Interact failed. characterNull={character == null}, dataNull={Data == null}",
                "WorldItem");
            return;
        }

        LogService.Log(
            LogLevel.Info,
            $"Interact attempt. character={character.Name}, item={Data.Name}",
            "WorldItem");

        var drag = new DragContext
        {
            SourceType = DragSourceType.World,
            WorldItem = this,
            Item = new InventoryItem
            {
                Item = Data
            }
        };

        bool moved = character.TryMoveItem(drag, new AutoInventoryDestination());

        if (moved)
        {
            LogService.Log(
                LogLevel.Info,
                $"Item picked up successfully. character={character.Name}, item={Data.Name}",
                "WorldItem");

            QueueFree();
        }
        else
        {
            LogService.Log(
                LogLevel.Warning,
                $"Pickup failed. character={character.Name}, item={Data.Name}",
                "WorldItem");
        }
    }

    public Vector2 GetWorldPosition()
    {
        LogService.Log(LogLevel.Debug, $"GetWorldPosition called for item={Data?.Name}", "WorldItem");
        return GlobalPosition;
    }

    public void SetData(ItemData data)
    {
        Data = data;

        LogService.Log(
            LogLevel.Debug,
            $"SetData called. item={Data?.Name}",
            "WorldItem");

        if (IsNodeReady())
            ApplyData();
    }

    private void UpdateCollisionFromSprite()
    {
        if (WorldAnimation == null)
        {
            LogService.Log(LogLevel.Warning, "UpdateCollisionFromSprite skipped because WorldAnimation is null", "WorldItem");
            return;
        }

        if (WorldAnimation.SpriteFrames == null)
        {
            LogService.Log(LogLevel.Warning, "UpdateCollisionFromSprite skipped because SpriteFrames is null", "WorldItem");
            return;
        }

        var texture = WorldAnimation.SpriteFrames
            .GetFrameTexture(WorldAnimation.Animation, WorldAnimation.Frame);

        if (texture == null)
        {
            LogService.Log(LogLevel.Warning, $"UpdateCollisionFromSprite could not resolve frame texture", "WorldItem");
            return;
        }

        Vector2 size = texture.GetSize();

        var rect = new RectangleShape2D();
        rect.Size = size;

        if (InteractArea != null)
        {
            InteractArea.Shape = rect;
            InteractArea.Position = Vector2.Zero;

            LogService.Log(
                LogLevel.Debug,
                $"Updated collision shape from sprite. size={size}",
                "WorldItem");
        }
        else
        {
            LogService.Log(LogLevel.Warning, "InteractArea is null while updating collision", "WorldItem");
        }
    }

    private void ApplyData()
    {
        if (Data == null)
        {
            LogService.Log(LogLevel.Warning, "ApplyData skipped because Data is null", "WorldItem");
            return;
        }

        if (WorldAnimation == null)
        {
            LogService.Log(LogLevel.Warning, "ApplyData skipped because WorldAnimation is null", "WorldItem");
            return;
        }

        WorldAnimation.SpriteFrames = Data.WorldAnimation;
        WorldAnimation.Play("default");

        LogService.Log(
            LogLevel.Debug,
            $"Applied item data. animationFramesAssigned={Data.WorldAnimation != null}",
            "WorldItem");
    }

    public override void _Process(double delta)
    {
    }
}