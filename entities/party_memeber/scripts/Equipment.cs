using Godot;
using System.Collections.Generic;
using System;

public enum EquipmentSlot
{
    Head,
    Torso,
    Belt,
    Neck,
    OffHand,
    MainHand,
    Boots,
    Ring1,
    Ring2,
    Ring3
}

[GlobalClass]
public partial class Equipment : Resource
{
    [Export] public Godot.Collections.Dictionary<EquipmentSlot, ItemData> EquipedSlots = new();

    public Equipment()
    {
        foreach (EquipmentSlot slot in Enum.GetValues(typeof(EquipmentSlot)))
            EquipedSlots[slot] = null;
    }

    public ItemData GetAtSlot(EquipmentSlot slot)
    {
        EquipedSlots.TryGetValue(slot, out var item);
        return item;
    }

    public void SetAtSlot(EquipmentSlot slot, ItemData item)
    {
        EquipedSlots[slot] = item;
    }
}