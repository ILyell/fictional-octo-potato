using Godot;
using System;
using System.Collections.Generic;

public partial class StatsComponent : GameComponent
{

	public event Action<Character> StatsChanged;
	private StatBlock _stats;
	private float _currentHealth;
	private Character _character;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_character = GetParent<Character>();
		if (_stats == null)
		{
			_stats = new StatBlock(_character.Data.BaseStats);
			_currentHealth = _stats.GetStat(StatType.MaxHealth);
		}
	}

	public float GetStat(StatType stat) => _stats.GetStat(stat);
	public float GetCurrentHealth() => _currentHealth;
	public Dictionary<StatType, float> GetAllStats() => _stats.GetAllStats();
	public void TakeDamage(float rawDamage)
	{
		float defense = GetStat(StatType.Defense);
		float finalDamage = Mathf.Max(1f, rawDamage - defense);

		_currentHealth -= finalDamage;
		_currentHealth = Mathf.Clamp(_currentHealth, 0f, GetStat(StatType.MaxHealth));
		NotifyStatsChanged();
	}

	public void Heal(float amount)
	{
		_currentHealth = Mathf.Clamp(_currentHealth + amount, 0f, GetStat(StatType.MaxHealth));
		NotifyStatsChanged();
	}

	public void EquipItem(ItemData item, EquipmentSlot source)
	{
		_stats.AddModifiers(item.Modifiers, source);
		NotifyStatsChanged();
	}

	public void Unequip(EquipmentSlot source)
	{
		_stats.RemoveAllFromSource(source);
		NotifyStatsChanged();
	}

	public void NotifyStatsChanged()
	{
		StatsChanged?.Invoke(_character);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
