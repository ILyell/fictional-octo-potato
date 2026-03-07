using Godot;
using System.Collections.Generic;

public partial class PortraitBar : Control
{
	private PartyManagmentUi _party_ui;
	[Export] public VBoxContainer PortraitContainer;
	private PartySelector[] _portraits;
	private ButtonGroup _portraitGroup = new ButtonGroup();       
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		var children = PortraitContainer.GetChildren();

		var list = new List<PartySelector>();
		foreach (var child in PortraitContainer.GetChildren())
		{
			if (child is PartySelector button)
				list.Add(button);
		}

		_portraits = list.ToArray();
		_party_ui = GetParent<PartyManagmentUi>();
		if (_party_ui == null)
		{
			GD.PrintErr("Party UI not found in PortaitBar");
		}
		for (int i = 0; i < _portraits.Length; i++)
		{
			int index = i;

			_portraits[i].ToggleMode = true;
			_portraits[i].ButtonGroup = _portraitGroup;

			_portraits[i].Pressed += () => SetActivePartyMember(index);
		}

		_portraits[0].ButtonPressed = true;
		SetActivePartyMember(0);
	}

	public void SetButtonPortrait(Texture2D texture, int index)
	{
		_portraits[index].SetButtonPortrait(texture);
	}

	public void SetActivePartyMember(int index)
	{
		_party_ui.SetActivePartyMember(index);
	}
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
