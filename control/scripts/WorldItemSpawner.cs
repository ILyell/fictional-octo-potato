using Godot;
using System;

public partial class WorldItemSpawner : Node
{
	[Export] public PackedScene ItemScene;
	[Export] public Node WorldItemContainer; 
	[Export] public Vector2 DropOffset = new Vector2(24, 0);
	// Called when the node enters the scene tree for the first time.

	public void Drop(ItemData data, Vector2 positon)
	{
		var item = ItemScene.Instantiate<WorldItem>();
	
		item.SetData(data);
		item.GlobalPosition = positon;
		WorldItemContainer.AddChild(item);
	}

	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
