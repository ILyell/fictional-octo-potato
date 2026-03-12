using Godot;
using System;

public partial class CameraRig : Node2D
{	
	[Export] public Player Player;
	[Export] public float FollowSpeed = 10f;
	[Export] public float ZoomStep = 0.1f;
	[Export] public float ZoomLerpSpeed = 12f;
	[Export] public float MinZoom = 0.5f;
	[Export] public float MaxZoom = 2.5f;
	[Export] public float PanSpeed = 500f;
	[Export] public Camera2D Cam;

	private float _zoomTarget = 1f;
	private bool _manualPan = false;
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
		Vector2 input = Input.GetVector(
			"camera_left",
			"camera_right",
			"camera_up",
			"camera_down"
		); 
		if (input != Vector2.Zero)
		{
			_manualPan = true;
			GlobalPosition += input * PanSpeed * dt;
		}
		else if (!_manualPan)
		{
			Vector2 desired = this.GlobalPosition;
			GlobalPosition = GlobalPosition.Lerp(
				desired,
				1f - Mathf.Exp(-FollowSpeed * dt)
			);
		}

		float z = Cam.Zoom.X;
		z = Mathf.Lerp(z, _zoomTarget, 1f - Mathf.Exp(-ZoomLerpSpeed * dt));
		Cam.Zoom = new Vector2(z, z);
	}
}
