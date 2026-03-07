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
    private Dictionary<EquipmentSlot, ItemData> _slots = new();

    public Equipment()
    {
        foreach (EquipmentSlot slot in Enum.GetValues(typeof(EquipmentSlot)))
            _slots[slot] = null;
    }

    public ItemData Get(EquipmentSlot slot)
    {
        _slots.TryGetValue(slot, out var item);
        return item;
    }

    public void Set(EquipmentSlot slot, ItemData item)
    {
        _slots[slot] = item;
    }
}