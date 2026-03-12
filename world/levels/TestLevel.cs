using Godot;
using System;

public partial class TestLevel : Node2D
{
	[Export] public TileMapLayer _groundLayer;
	[Export] public GridLevel _gridLevel;

	public TileMapLayer GetGroundLayer() => _groundLayer;
	public GridLevel GetGridLevel() => _gridLevel;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		if (_groundLayer == null) GD.PushError("Level missing ground layer");
		if (_gridLevel == null) GD.PushError("Level missing grid");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
