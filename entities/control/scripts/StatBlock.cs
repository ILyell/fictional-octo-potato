using System.Collections.Generic;
using Godot;
using System;
public enum StatType
{
    MaxHealth,
    Attack,
    Defense,
    MoveSpeed,
    AttackSpeed,
    Reach,
    Weight,
    Initiative
}
public enum StatModType
{
    Flat,
    PercentAdd,
    PercentMul
}
public class StatModifierRuntime
{
    public StatType Stat;
    public StatModType ModType;
    public float Value;
    public object Source;

    public StatModifierRuntime(StatModifier mod, object source)
    {
        Stat = mod.Stat;
        ModType = mod.ModType;
        Value = mod.Value;
        Source = source;
    }
}

public class StatBlock
{
    private readonly BaseStatsResource _baseStats;
    private readonly List<StatModifierRuntime> _modifiers = new();

    private readonly Dictionary<StatType, float> _cachedStats = new();
    private bool _isDirty = true;

    public StatBlock(BaseStatsResource baseStats)
    {
        _baseStats = baseStats;

        foreach (StatType stat in Enum.GetValues(typeof(StatType)))
            _cachedStats[stat] = 0f;
    }
    
    public void AddModifier(StatModifier mod, object source)
    {
        if (mod == null)
            return;

        _modifiers.Add(new StatModifierRuntime(mod, source));
        _isDirty = true;
    }

    public void AddModifiers(IEnumerable<StatModifier> mods, object source)
    {
        if (mods == null)
            return;

        foreach (var mod in mods)
        {
            if (mod == null)
                continue;

            _modifiers.Add(new StatModifierRuntime(mod, source));
        }

        _isDirty = true;
    }

    public void RemoveAllFromSource(object source)
    {
        _modifiers.RemoveAll(m => Equals(m.Source, source));
        _isDirty = true;
    }

    public void ClearModifiers()
    {
        _modifiers.Clear();
        _isDirty = true;
    }

    public float GetStat(StatType stat)
    {
        RecalculateIfDirty();
        return _cachedStats.TryGetValue(stat, out var value) ? value : 0f;
    }

    public Dictionary<StatType, float> GetAllStats()
    {
        RecalculateIfDirty();
        return _cachedStats;
    }

    private void RecalculateIfDirty()
    {
        if (!_isDirty)
            return;

        var flatTotals = new Dictionary<StatType, float>();
        var percentAddTotals = new Dictionary<StatType, float>();
        var percentMulTotals = new Dictionary<StatType, float>();

        foreach (StatType stat in Enum.GetValues(typeof(StatType)))
        {
            flatTotals[stat] = 0f;
            percentAddTotals[stat] = 0f;
            percentMulTotals[stat] = 1f;
        }

        foreach (var mod in _modifiers)
        {
            switch (mod.ModType)
            {
                case StatModType.Flat:
                    flatTotals[mod.Stat] += mod.Value;
                    break;

                case StatModType.PercentAdd:
                    percentAddTotals[mod.Stat] += mod.Value;
                    break;

                case StatModType.PercentMul:
                    percentMulTotals[mod.Stat] *= mod.Value;
                    break;
            }
        }

        foreach (StatType stat in Enum.GetValues(typeof(StatType)))
        {
            float baseValue = _baseStats?.GetBaseStat(stat) ?? 0f;

            float value = baseValue + flatTotals[stat];
            value *= 1f + percentAddTotals[stat];
            value *= percentMulTotals[stat];

            _cachedStats[stat] = value;
        }

        _isDirty = false;
    }

    public void Refresh()
    {
        _isDirty = true;
        RecalculateIfDirty();
    }
}