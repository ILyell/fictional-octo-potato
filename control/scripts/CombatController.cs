using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class CombatController : Node
{
	[Export] public PartyController PartyController;
	[Export] public GridLevel Level;
	[Export] public SelectionController SelectionController;
	[Export] public CameraRig _camera;
	public List<ICombatant> Encounter = new();
	private int _encounterIndex = 0;
	public ICombatant CurrentCombatant;
	private Vector2I _lastHoveredCell = new Vector2I(int.MinValue, int.MinValue);
	public bool CombatState = false;
	public void StartEncounter()
	{
		_encounterIndex = 0;
		foreach( var combatant in Encounter)
		{
			combatant.InitiateCombat();
		}
		CombatState = true;
		StartNextTurn();
	}

	public void EndEncounter()
	{
		
	}
	private void StartNextTurn()
	{
		if (Encounter.Count == 0)
			return;
		CurrentCombatant = Encounter[_encounterIndex];
		if (CurrentCombatant is Character character)
		{	
			Vector2I cell = Level.WorldToCell(character.GlobalPosition);
			var movement = (int)character.GetStat(StatType.MoveSpeed);
			Level.UpdateMovementHighlight(character.GlobalPosition, movement / 5);
			SelectionController.Select(character, false);
			character.EventOnMovementRemainingChanged += OnMovementRemainingChanged;
		}

		CurrentCombatant.TurnEnded += OnTurnEnded;
		CurrentCombatant.StartTurn();
	}

	private void OnMovementRemainingChanged(int moves)
	{
		if (CurrentCombatant is Character character)
		{	
			Level.UpdateMovementHighlight(character.GlobalPosition,	moves);
		}
	}
	
	public void EndCurrentTurn()
	{
		if (Encounter.Count == 0)
			return;
		if (CurrentCombatant is Character character)
		{	
			character.EventOnMovementRemainingChanged -= OnMovementRemainingChanged;
		}
		CurrentCombatant.TurnEnded -= OnTurnEnded;
		CurrentCombatant.EndTurn();
		_encounterIndex = (_encounterIndex + 1) % Encounter.Count;
		Level.ClearMovementHighlight();
		StartNextTurn();
	}

	private void OnTurnEnded()
	{
		CurrentCombatant.TurnEnded -= OnTurnEnded;

		_encounterIndex = (_encounterIndex + 1) % Encounter.Count;
		Level.ClearMovementHighlight();
		StartNextTurn();
	}
	private void AddToEncounter(ICombatant combantant)
	{
		Encounter.Add(combantant);
	}

	public bool CombatMode { get; set; } = false; 
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (!CombatMode)
		{
			Level.ClearPathHighlight();
			return;
		}

		if (CurrentCombatant is not Character character)
		{
			Level.ClearPathHighlight();
			return;
		}

		Vector2 mouseWorld = _camera.Cam.GetGlobalMousePosition();
		Vector2I hoveredCell = Level.WorldToCell(mouseWorld);

		if (hoveredCell == _lastHoveredCell)
			return;

		_lastHoveredCell = hoveredCell;

		Vector2I startCell = Level.WorldToCell(character.GlobalPosition);

		if (!Level.AstarGrid.IsInBoundsv(startCell) || !Level.AstarGrid.IsInBoundsv(hoveredCell))
		{
			Level.ClearPathHighlight();
			return;
		}

		List<Vector2I> path = Level.GetPath(startCell, hoveredCell);

		if (path.Count == 0)
		{
			Level.ClearPathHighlight();
			return;
		}

		if (path[0] == startCell)
			path.RemoveAt(0);

		path = path.Take(character.RemainingMoves).ToList();

		Level.UpdatePathHighlight(path);
	}
	public void ToggleCombat(bool toggle)
	{
		if (toggle)
		{
			StartCombat();
		}
		else
		{
			EndCombat();
		}
	}
	public void StartCombat()
	{
		CombatMode = true;
		Level.CombatState = true;
		PartyController.StartCombat();
		var characters = PartyController.GetActiveCharacters();
		Encounter.AddRange(characters.Values.ToList<ICombatant>());
		StartEncounter();
		LogService.Log(LogLevel.Info, "Started Combat", "CombatController");
	}
	public void EndCombat()
	{
		CombatMode = false;
		Level.CombatState = false;
		Level.ClearGridOverlay();
		Level.ClearMovementHighlight();
		PartyController.EndCombat();
		Encounter.Clear();
		LogService.Log(LogLevel.Info, "Ended Combat", "CombatController");
	}
}
