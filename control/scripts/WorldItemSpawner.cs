using Godot;
using System;

public partial class WorldItemSpawner : Node
{
	[Export] public PackedScene ItemScene;
	[Export] public Node WorldItemContainer; 
	[Export] public Vector2 DropOffset = new Vector2(24, 0);

	public void Drop(ItemData data, Vector2 positon)
	{
		LogService.Log(LogLevel.Info, $"Spawning World Item {data.Name} at {positon}", "WorldItemSpawner");

		var item = ItemScene.Instantiate<WorldItem>();
		item.SetData(data);
		item.GlobalPosition = positon;
		WorldItemContainer.AddChild(item);
	}
}
