using Godot;
using System;
using System.Collections.Generic;

public partial class HealthBar : HBoxContainer
{
	[Export] PackedScene SegmentScene;
	[Export] public int MaxSegements = 10;

	private List<HealthSegment> _segments = new();
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		BuildSegments();
	}

	private void BuildSegments()
	{
		for (int i = 0; i < MaxSegements; i++)
		{
			var seg = SegmentScene.Instantiate<HealthSegment>();
			AddChild(seg);
			_segments.Add(seg);
		}
	}

	public void SetHealth(float current, float max)
	{
			// float percent = (float) current / max;
			// int filledSegments = Mathf.RoundToInt(percent * MaxSegements);

		for (int i = 0; i < _segments.Count; i++)
		{
			_segments[i].SetFilled(i < current);
		}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
