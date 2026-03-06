using Godot;
using System;

public partial class SelectionComponent : GameComponent
{	
	[Export] public CanvasItem HighlightTarget;
	public ShaderMaterial OutlineMat { get; set; }
	public override void _Ready()
	{
		var area = GetNodeOrNull<Area2D>("SelectionArea");
		var collision = GetNodeOrNull<CollisionShape2D>("SelectionArea/SelectionCollision");
		if (area == null || collision == null) { GD.PushError("Missing SelectionArea/SelectionCollision"); return; }

		// size for AnimatedSprite2D (your case)
		var rect = new RectangleShape2D();
		if (HighlightTarget is AnimatedSprite2D a && a.SpriteFrames != null)
		{
			var tex = a.SpriteFrames.GetFrameTexture(a.Animation, a.Frame);
			if (tex != null) rect.Size = tex.GetSize() * a.Scale.Abs();
		}
		collision.Shape = rect;
		collision.Position = Vector2.Zero;

		area.InputPickable = true;
		area.CollisionLayer = 1u << 3;
		area.CollisionMask = 0;

		// Make SelectionArea follow HighlightTarget transform automatically
		if (HighlightTarget is Node2D target2D)
		{
			var rt = new RemoteTransform2D();
			rt.UpdatePosition = true;
			rt.UpdateRotation = true;
			rt.UpdateScale = true;

			// Add RT under the moving visual so it inherits the visual's motion
			target2D.AddChild(rt);

			// Point it at your Area2D
			rt.RemotePath = rt.GetPathTo(area);
		}
	}
	public void SetSelected(bool selected)
	{
		OutlineMat?.SetShaderParameter("enabled", selected);
	}
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
