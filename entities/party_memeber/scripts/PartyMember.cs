using Godot;
using System;
[GlobalClass]
public partial class PartyMember : Resource
{
    [Export] public string Name;
    [Export] public float Speed;
    [Export] public Texture2D Portrait;
    [Export] public SpriteFrames MainSprites;
    [Export] public ShaderMaterial SelectShader;
    [Export] public Equipment Equipment;
    [Export] public BaseStatsResource BaseStats;
    [Export] public Inventory Inventory;
    [Export] public PackedScene CharacterScene;
}
