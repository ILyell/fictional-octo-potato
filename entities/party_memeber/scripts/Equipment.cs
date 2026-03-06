using Godot;
using System;

[GlobalClass]
public partial class Equipment : Resource
{
    [Export] public ItemData HeadGear;
    [Export] public ItemData TorsoSlot;
    [Export] public ItemData BeltSlot;
    [Export] public ItemData NeckSlot;
    [Export] public ItemData OffHandSlot;
    [Export] public ItemData MainHandSlot;
    [Export] public ItemData BootSlot;
    [Export] public ItemData RingSlot1;
    [Export] public ItemData RingSlot2;
    [Export] public ItemData RingSlot3;
}
