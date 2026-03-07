using Godot;
using System;

public partial class Player : Node
{
	[Export] PartyController PartyController;
	public override void _UnhandledInput(InputEvent @event)
	{
		if (@event is InputEventMouseButton mb &&
			mb.Pressed && mb.ButtonIndex == MouseButton.Left)
		{
			var mouse = GetViewport().GetMousePosition();
			var clicked = FindSelectableUnderMouse(mouse);
			var additive = Input.IsKeyPressed(Key.Shift);

			var sel = GetNodeOrNull<SelectionController>("/root/world/SelectionManager");
			if (sel == null) return;

			if (clicked != null) sel.Select(clicked.Owner, additive);
			if (clicked == null) sel.Clear();
			else sel.Clear();
		}
	}
	
	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventMouseButton mouseEvent &&
			mouseEvent.ButtonIndex == MouseButton.Right &&
			mouseEvent.Pressed)
		{
			var mouse = GetViewport().GetMousePosition();
			var clicked = FindSelectableUnderMouse(mouse);
			if (clicked is IInteractable interactable)
			{
				PartyController.InteractSelected(interactable);
			}
			else
			{
				Vector2 mouseGlobal = GetViewport().GetCanvasTransform().AffineInverse()
					* mouseEvent.Position;
				IssueMoveCommand(mouseGlobal);
			}
		}
	}

	private void IssueMoveCommand(Vector2 worldPos)
	{
		var party = GetNode<PartyController>("/root/world/PartyController");
		party.MoveSelected(worldPos);
	}
	private Node FindSelectableUnderMouse(Vector2 screenPosition)
	{

		Vector2 worldPos = GetViewport().GetCanvasTransform().AffineInverse() * screenPosition;
		var space = GetViewport().World2D.DirectSpaceState;

		uint selectableMask = 1u << 3;   
		uint interactableMask = 1u << 2; 

		var query = new PhysicsPointQueryParameters2D
		{
			Position = worldPos,
			CollideWithAreas = true,
			CollideWithBodies = true,
			CollisionMask = selectableMask | interactableMask,
		};

		var results = space.IntersectPoint(query, maxResults: 16);
		IInteractable bestInteractable = null;

		foreach (var hit in results)
		{
			var collider = hit["collider"].As<Node>();

			// If collider IS the CharacterBody2D:
			if (collider is Character character)
				return character;

			if (collider is SelectionArea area)
				return area.Owner;

			// If collider is an Area2D under the Character:
			var parentCharacter = collider.GetParentOrNull<Character>();
			if (parentCharacter != null)
				return parentCharacter;

			// Otherwise climb to find Character somewhere above
			for (var n = collider; n != null; n = n.GetParent())
			{
				if (n is IInteractable interactable)
					bestInteractable ??= interactable;
			}
		}

		return bestInteractable as Node;
	}

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
