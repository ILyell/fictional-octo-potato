using Godot;
using System;
using System.Threading.Tasks;

public partial class Item : Node2D, IInteractable
{
	[Export] public Interactable Interactable;
	[Export] public AnimatedSprite2D WorldAnimation;
	[Export] public Color HoverOutlineColor = Colors.White;
	[Export] public Area2D HoverArea;
	[Export] CollisionShape2D InteractArea;
	[Export] public float HoverOutlineThickness = 2.0f;
	[Export] public ItemData Data;

	private ShaderMaterial _mat;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Interactable.OnInteractAsync = OnInteract;
		ApplyData();
		UpdateCollisionFromSprite();

		if (HoverArea == null)
        {
            GD.PushError("HoverArea not assigned on WorldItem.");
            return;
        }
        if (WorldAnimation == null)
        {
            GD.PushError("HighlightTarget not assigned on WorldItem.");
            return;
        }

        // Required for mouse enter/exit to fire from Area2D
        HoverArea.InputPickable = true;

        // IMPORTANT: make the material unique per instance
        if (WorldAnimation.Material != null)
            WorldAnimation.Material = (Material)WorldAnimation.Material.Duplicate();

        _mat = WorldAnimation.Material as ShaderMaterial;
        if (_mat == null)
        {
            GD.PushError("HighlightTarget.Material is not a ShaderMaterial.");
            return;
        }

        // Start off
        _mat.SetShaderParameter("enabled", false);
        _mat.SetShaderParameter("outline_color", HoverOutlineColor);
        _mat.SetShaderParameter("thickness", HoverOutlineThickness);

        // Hook hover signals
        HoverArea.MouseEntered += OnMouseEntered;
        HoverArea.MouseExited += OnMouseExited;
	}

	private void OnMouseEntered()
    {
        _mat?.SetShaderParameter("enabled", true);
    }

    private void OnMouseExited()
    {
        _mat?.SetShaderParameter("enabled", false);
    }

	public string GetContextLabel() => Data.Name;

    public bool CanInteract(Character actor)
        => actor.GlobalPosition.DistanceTo(GlobalPosition) < 32f;

    public void Interact(Character actor)
    {
        actor.AddToInventory(Data);
        QueueFree();
    }

    public Vector2 GetWorldPosition() => GlobalPosition;
	private Task OnInteract(Node interactor)
	{
		if (interactor is Character character)
		{
			// var parent = player.GetParent();
			character.AddToInventory(Data);
			QueueFree(); // remove item from world
		}

		return Task.CompletedTask;
	}

	public void SetData(ItemData data)
	{
		Data = data;
		if (IsNodeReady()) ApplyData();
	}
	
	private void UpdateCollisionFromSprite()
	{
		if (WorldAnimation.SpriteFrames == null)
			return;

		var texture = WorldAnimation.SpriteFrames
			.GetFrameTexture(WorldAnimation.Animation, WorldAnimation.Frame);

		if (texture == null)
			return;

		Vector2 size = texture.GetSize();

		var rect = new RectangleShape2D();
		rect.Size = size;

		InteractArea.Shape = rect;

		// Center it
		InteractArea.Position = Vector2.Zero;
	}
	private void ApplyData()
	{
		if (Data == null) return;
		WorldAnimation.SpriteFrames = Data.WorldAnimation;
		WorldAnimation.Play("default");
	}
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
