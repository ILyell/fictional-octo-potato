using Godot;
using System.Collections.Generic;

[GlobalClass]
public partial class ItemData : Resource
{
    [Export] public string Name = "";
    [Export] public string Description = "";
    [Export] public bool IsEquipable;
    [Export] public EquipmentSlot EquipSlot;
    [Export] public Texture2D InvDisplay;
    [Export] public SpriteFrames WorldAnimation;
    [Export] public Godot.Collections.Array<StatModifier> Modifiers = new();

}
