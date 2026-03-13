using Godot;
using System;
using System.Collections.Generic;

public partial class CombatController : Node
{
	[Export] public PartyController PartyController;
	[Export] public TestLevel Level;
	private List<Node> _encounter;

	private void AddToEncounter(Node combantant)
	{
		_encounter.Add(combantant);
	}

	public bool CombatMode { get; set; } = false; 
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
    public override void _Input(InputEvent @event)
    {
        if (@event.IsActionPressed("start_combat_debug"))
		{
			if (!CombatMode)
			{
				LogService.Log(LogLevel.Info, "Combat Mode Starting", "CombatController");
				StartCombat();
			} 
			else
			{
				LogService.Log(LogLevel.Info, "Combat Mode Ending", "CombatController");
				EndCombat();
			}
		}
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
		Level._gridLevel.ShowGrid();
		PartyController.StartCombat();
		var characters = PartyController.GetActiveCharacters();
		_encounter.AddRange(characters);
		LogService.Log(LogLevel.Info, "Started Combat", "CombatController");
	}
	public void EndCombat()
	{
		CombatMode = false;
		Level._gridLevel.HideGrid();
		PartyController.EndCombat();
		_encounter.Clear();
		LogService.Log(LogLevel.Info, "Ended Combat", "CombatController");
	}
}
