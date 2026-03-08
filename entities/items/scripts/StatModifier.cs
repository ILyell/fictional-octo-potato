using Godot;

[GlobalClass]
public partial class StatModifier : Resource
{
    [Export] public StatType Stat;
    [Export] public StatModType ModType;
    [Export] public float Value;
}