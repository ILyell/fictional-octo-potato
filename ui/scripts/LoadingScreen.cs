using Godot;
using System;

public partial class LoadingScreen : Control
{
	[Export] public ProgressBar ProgressBar;
	[Export] public Label PercentLabel;
	[Export] public Label TitleLable;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		TitleLable?.SetText("Loading...");
		SetProgress(0f);
	}

	public void SetProgress(float progress)
	{
		progress = Mathf.Clamp(progress, 0f, 1f);

		if (ProgressBar != null)
		{
			ProgressBar.Value = progress * 100.0;
		}

		if (PercentLabel != null)
		{
			PercentLabel.Text = $"{Mathf.RoundToInt(progress * 100f)}%";
		}
	}

	public void SetMessage(string message)
	{
		if (TitleLable != null)
		{
			TitleLable.Text = message;
		}
	}

	public void ShowError(string message)
	{
		SetMessage(message);
	}
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
