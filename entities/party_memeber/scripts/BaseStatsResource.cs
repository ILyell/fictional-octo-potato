using Godot;

[GlobalClass]
public partial class BaseStatsResource : Resource
{
    [Export] public float MaxHealth { get; set; } = 100f;
    [Export] public float Attack { get; set; } = 10f;
    [Export] public float Defense { get; set; } = 5f;
    [Export] public float MoveSpeed { get; set; } = 30f;
    [Export] public float AttackSpeed { get; set; } = 1f;
    [Export] public float Reach { get; set; } = 1f;
    [Export] public float Weight { get; set; } = 1f;
    [Export] public float Initiative { get; set; } = 10f;

    public float GetBaseStat(StatType stat)
    {
        return stat switch
        {
            StatType.MaxHealth => MaxHealth,
            StatType.Attack => Attack,
            StatType.Defense => Defense,
            StatType.MoveSpeed => MoveSpeed,
            StatType.AttackSpeed => AttackSpeed,
            StatType.Reach => Reach,
            StatType.Weight => Weight,
            StatType.Initiative => Initiative,
            _ => 0f
        };
    }
}