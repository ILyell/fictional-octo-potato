using Godot;
using System;

[GlobalClass]
public partial class ItemData : Resource
{
    [Export] public string Name;
    [Export] public int Health;
    [Export] public string Description;
    [Export] public int Weight;
    [Export] public Texture2D InvDisplay;
    [Export] public SpriteFrames WorldAnimation;
}
