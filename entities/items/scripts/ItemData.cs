using Godot;
using System;

[GlobalClass]
public partial class ItemData : Resource
{
    [Export] public bool IsEquipable;
    [Export] public EquipmentSlot EquipSlot;
    [Export] public string Name;
    [Export] public int Health;
    [Export] public int Damage;
    [Export] public int AttackSpeed;
    [Export] public int Reach;
    [Export] public string Description;
    [Export] public int Weight;
    [Export] public Texture2D InvDisplay;
    [Export] public SpriteFrames WorldAnimation;
}
