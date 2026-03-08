using Godot;
using System;

public partial class StatUi : NinePatchRect
{
	[Export] public Label AttackValue;
	[Export] public Label DefenseValue;
	[Export] public Label MoveSpeedValue;
	[Export] public Label AttackSpeedValue;
	[Export] public Label AttackReachValue;
	[Export] public Label WeightValue;
	[Export] public HealthBar Health;
	[Export] public CharacterPortrait Portrait;
	private Character _activeCharacter;

	public void SetActiveCharacter(Character character)
	{
		_activeCharacter = character;
		Refresh();
	}
	public void Refresh()
	{
		AttackValue.Text = _activeCharacter.GetStat(StatType.Attack).ToString();
        DefenseValue.Text = _activeCharacter.GetStat(StatType.Defense).ToString();
        MoveSpeedValue.Text = _activeCharacter.GetStat(StatType.MoveSpeed).ToString();
        AttackSpeedValue.Text = _activeCharacter.GetStat(StatType.AttackSpeed).ToString();
        AttackReachValue.Text = _activeCharacter.GetStat(StatType.Reach).ToString();
        // WeightValue.Text = _activeCharacter.GetStat(StatType.MoveSpeed).ToString();
		Portrait.SetCharacter(_activeCharacter);
		Health.SetHealth(_activeCharacter.GetCurrentHealth(), _activeCharacter.GetStat(StatType.MaxHealth));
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
