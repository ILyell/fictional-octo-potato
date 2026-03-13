using Godot;
using System;

public partial class Hud : Control
{
	public event Action<bool> EventCombatToggled;
	public event Action<bool> EventEndCharacterTurn;
	[Export] public TextureButton CombatToggle;
	[Export] public TextureButton EndTurn;

	public Character ActiveCharacter;
	public Character CharacterTurn;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		if (CombatToggle == null)
			LogService.Log(LogLevel.Error, "Player HUD missing CombatToggle Button", "HUD");
		if (EndTurn == null)
			LogService.Log(LogLevel.Error, "Player HUD missing EndTurn Button", "HUD");

		CombatToggle.Toggled += ToggleCombat;
		EndTurn.Pressed += EndCharacterTurn;
	}

	public void ToggleCombat(bool toggled)
	{
		EventCombatToggled.Invoke(toggled);
	}

	public void EndCharacterTurn()
	{
		EventEndCharacterTurn.Invoke(true);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
    public override void _ExitTree()
    {
        CombatToggle.Toggled -= ToggleCombat;
		EndTurn.Pressed -= EndCharacterTurn;
    }

}
