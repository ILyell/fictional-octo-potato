using Godot;
using System;

public partial class InteractableDoor : StaticBody2D
{	
	[Export] public Sprite2D Sprite;
	[Export] public CollisionShape2D Collision;

	[Export] public bool Open = false;
	[Export] public bool StartOpen = false;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Open = StartOpen;
		ApplyState();
	}

	public void Interact()
	{
		Open = !Open;
		ApplyState();
	}

	private void ApplyState()
	{
		if (Sprite == null || Collision == null) return;

		// Define behavior: OPEN => hidden + no collision
		if (Open)
			Sprite.Hide();
		else
			Sprite.Show();

		// Disable collision when open
		Collision.SetDeferred(CollisionShape2D.PropertyName.Disabled, Open);
	}
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
