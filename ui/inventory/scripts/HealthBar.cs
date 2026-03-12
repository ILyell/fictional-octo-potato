using Godot;
using System.Collections.Generic;

public partial class HealthBar : Control
{
    [Export] public PackedScene SegmentScene;
    [Export] public HBoxContainer SegmentRow;
    [Export] public int MaxSegements = 10;

    private List<HealthSegment> _segments = new();

    public override void _Ready()
    {
        BuildSegments();
    }

    private void BuildSegments()
    {
        for (int i = 0; i < MaxSegements; i++)
        {
            var seg = SegmentScene.Instantiate<HealthSegment>();
            SegmentRow.AddChild(seg);
            _segments.Add(seg);
        }
    }

    public void SetHealth(float current, float max)
    {
        for (int i = 0; i < _segments.Count; i++)
        {
            _segments[i].SetFilled(i < current);
        }
    }
}