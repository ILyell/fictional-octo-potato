using Godot;
using System;

public partial class PauseMenu : CanvasLayer
{	
	[Export] public Button Button;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		ProcessMode = ProcessModeEnum.Always;
		Visible = false;
		GetTree().Paused = false;
		Button.Pressed += OnButtonPressed;
	}

    public override void _Input(InputEvent @event)
    {
        if (@event.IsActionPressed("escape"))
		{
			TogglePause();
		}
    }

	private void TogglePause()
	{
		bool isPaused = !GetTree().Paused;
		GetTree().Paused = isPaused;
		Visible = isPaused;
	}
	private void OnButtonPressed()
	{
		GetTree().Paused = false;
		Hide();
	}
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
