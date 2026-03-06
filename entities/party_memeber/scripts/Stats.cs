using Godot;
using System;

[GlobalClass]
public partial class Stats : Resource
{
    [Export] public int HealthMax = 0;
    [Export] public int CurrentHealth;
    [Export] public int Attack = 0;
    [Export] public int Defense = 0;
    [Export] public int Weight = 0;
    [Export] public float MoveSpeed = 100.0f;
}
