using System.Linq;
using Godot;
using System.Collections.Generic;
public partial class InteractingComponent : Node2D
{
	[Export] public Area2D area;
	[Export] public Label interactLabel;
	[Export] public Character Character;
	private List<Area2D> currentInteractions = new();
	private bool canInteract = true;
	void OnAreaEntered(Area2D area)
	{
		currentInteractions.Add(area);
	}
	void OnAreaExited(Area2D area)
	{
		currentInteractions.Remove(area);
	}
    // public override async void _Input(InputEvent @event)
    // {
    //     if (@event.IsActionPressed("interact") && canInteract)
	// 	{

	// 		if (currentInteractions.Any())
	// 		{
	// 			canInteract = false;
	// 			interactLabel.Hide();

	// 			if (currentInteractions[0] is Interactable interactable)
	// 			{
	// 				canInteract = false;

	// 				interactLabel.Hide();

	// 				await interactable.Interact(Character);

	// 				canInteract = true;
	// 			}

	// 			canInteract = true;
	// 		}
	// 	}
    // }
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
        // Get player FIRST (or export it instead—see note below)
        // if (player == null) { GD.PushError("'player' not assigned."); return; }
 
        if (area == null)
        {
            GD.PushError("'area' is not assigned. Drag the Area2D into the exported field in the inspector.");
            return;
        }

        if (interactLabel == null)
        {
            GD.PushError("'interactLabel' is not assigned. Drag the Label into the exported field in the inspector.");
            return;
        }

        area.AreaEntered += OnAreaEntered;
        area.AreaExited += OnAreaExited;

        interactLabel.Hide();
	}
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double _delta)
	{
		if (currentInteractions.Count > 0 && canInteract)
		{
			currentInteractions.Sort((a, b) =>
				GlobalPosition.DistanceTo(a.GlobalPosition)
					.CompareTo(GlobalPosition.DistanceTo(b.GlobalPosition))
			);

			if (currentInteractions[0] is Interactable interactable && interactable.IsInteractable)
			{	
				interactLabel.Text = interactable.InteractName;
				interactLabel.Show();
			}

		}
		else 
		{
			interactLabel.Hide();
		}
	}

}
