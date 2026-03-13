using Godot;
using System;
using System.Collections.Generic;

public partial class StatsComponent : GameComponent
{
    public event Action<Character> StatsChanged;

    private StatBlock _stats;
    private float _currentHealth;
    private Character _character;

    public override void _Ready()
    {
        LogService.Log(LogLevel.Info, $"StatsComponent _Ready start: {Name}", "StatsComponent");

        _character = GetParent<Character>();
        if (_character == null)
        {
            LogService.Log(LogLevel.Error, "StatsComponent parent Character not found", "StatsComponent");
            return;
        }

        LogService.Log(LogLevel.Debug, $"Resolved parent Character: {_character.Name}", "StatsComponent");

        if (_stats == null)
        {
            if (_character.Data == null)
            {
                LogService.Log(LogLevel.Error, "Character Data is null, cannot initialize StatBlock", "StatsComponent");
                return;
            }

            _stats = new StatBlock(_character.Data.BaseStats);
            _currentHealth = _stats.GetStat(StatType.MaxHealth);

            LogService.Log(
                LogLevel.Info,
                $"Initialized StatBlock. MaxHealth={_currentHealth}",
                "StatsComponent");
        }

        LogService.Log(LogLevel.Info, $"StatsComponent _Ready complete: {Name}", "StatsComponent");
    }

    public float GetStat(StatType stat)
    {
        var value = _stats.GetStat(stat);

        LogService.Log(
            LogLevel.Debug,
            $"GetStat stat={stat}, value={value}",
            "StatsComponent");

        return value;
    }

    public float GetCurrentHealth()
    {
        LogService.Log(
            LogLevel.Debug,
            $"GetCurrentHealth value={_currentHealth}",
            "StatsComponent");

        return _currentHealth;
    }

    public Dictionary<StatType, float> GetAllStats()
    {
        LogService.Log(LogLevel.Debug, "GetAllStats called", "StatsComponent");
        return _stats.GetAllStats();
    }

    public void TakeDamage(float rawDamage)
    {
        float defense = GetStat(StatType.Defense);
        float finalDamage = Mathf.Max(1f, rawDamage - defense);

        float before = _currentHealth;

        _currentHealth -= finalDamage;
        _currentHealth = Mathf.Clamp(_currentHealth, 0f, GetStat(StatType.MaxHealth));

        LogService.Log(
            LogLevel.Info,
            $"TakeDamage raw={rawDamage}, defense={defense}, final={finalDamage}, health={before}->{_currentHealth}",
            "StatsComponent");

        NotifyStatsChanged();
    }

    public void Heal(float amount)
    {
        float before = _currentHealth;

        _currentHealth = Mathf.Clamp(_currentHealth + amount, 0f, GetStat(StatType.MaxHealth));

        LogService.Log(
            LogLevel.Info,
            $"Heal amount={amount}, health={before}->{_currentHealth}",
            "StatsComponent");

        NotifyStatsChanged();
    }

    public void EquipItem(ItemData item, EquipmentSlot source)
    {
        if (item == null)
        {
            LogService.Log(LogLevel.Warning, "EquipItem called with null item", "StatsComponent");
            return;
        }

        _stats.AddModifiers(item.Modifiers, source);

        LogService.Log(
            LogLevel.Info,
            $"EquipItem applied modifiers from item={item.Name}, slot={source}",
            "StatsComponent");

        NotifyStatsChanged();
    }

    public void Unequip(EquipmentSlot source)
    {
        _stats.RemoveAllFromSource(source);

        LogService.Log(
            LogLevel.Info,
            $"Unequip removed modifiers from slot={source}",
            "StatsComponent");

        NotifyStatsChanged();
    }

    public void NotifyStatsChanged()
    {
        LogService.Log(
            LogLevel.Debug,
            _character != null
                ? $"NotifyStatsChanged for character={_character.Name}"
                : "NotifyStatsChanged with null character",
            "StatsComponent");

        StatsChanged?.Invoke(_character);
    }

    public override void _Process(double delta)
    {
    }
}