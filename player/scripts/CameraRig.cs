using Godot;
using System;

public partial class CameraRig : Node2D
{	
	[Export] public Player Player;
	[Export] public float FollowSpeed = 10f;      // higher = snappier
    [Export] public float ZoomStep = 0.1f;
    [Export] public float ZoomLerpSpeed = 12f;
    [Export] public float MinZoom = 0.5f;         // smaller = zoom in
    [Export] public float MaxZoom = 2.5f;         // larger = zoom out
	[Export] public Camera2D Cam;
	private float _zoomTarget = 1f;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Cam.MakeCurrent();
		_zoomTarget = Cam.Zoom.X;
	}
    public override void _UnhandledInput(InputEvent @event)
    {
		if (@event.IsActionPressed("zoom_in"))
            _zoomTarget = Mathf.Clamp(_zoomTarget - ZoomStep, MinZoom, MaxZoom);

        if (@event.IsActionPressed("zoom_out"))
            _zoomTarget = Mathf.Clamp(_zoomTarget + ZoomStep, MinZoom, MaxZoom);
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		float dt = (float)delta;
		// if (Player != null)
		// {
		// 	Vector2 desired = Player.GlobalPosition;
		// 	GlobalPosition = GlobalPosition.Lerp(desired, 1f - Mathf.Exp(-FollowSpeed * dt));
		// }

		float z = Cam.Zoom.X;
		z = Mathf.Lerp(z, _zoomTarget, 1f - Mathf.Exp(-ZoomLerpSpeed * dt));
		Cam.Zoom = new Vector2(z,z);
	}
}
