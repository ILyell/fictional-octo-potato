using Godot;
using System;
using System.Threading.Tasks;

public partial class Interactable : Area2D
{

	[Export] public string InteractName { get; set; } = "";
	[Export] public bool IsInteractable { get; set; } = true;

	public Func<Node, Task>  OnInteractAsync { get; set; }

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	public virtual async Task Interact(Node character)
	{
		if (!IsInteractable) return;
		GD.Print($"Interacting with {InteractName}");
		if (OnInteractAsync != null) await OnInteractAsync(character);
	}
}
