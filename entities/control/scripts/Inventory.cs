using System;
using Godot;
using Godot.Collections;

[GlobalClass]
public partial class Inventory : Resource
{
    [Export] public int Capacity = 12;
    [Export] public Array<ItemData> Items = new();

    public void Swap(int a, int b)
    {
        var tmp = Items[a];
        Items[a] = Items[b];
        Items[b] = tmp;
        EmitChanged();
    }

    public int Add(ItemData item)
    {
        if (item == null)
            return -1;

        // EnsureSize(); // make sure array matches Capacity

        for (int i = 0; i < Items.Count; i++)
        {
            if (Items[i] == null)
            {
                Items[i] = item;
                EmitChanged(); // since this is a Resource
                return i;
            }
        }

        return -1;
    }
    public void RemoveAtIndex(int index)
    {
        Items[index] = null;
        EmitChanged();
    }
    public ItemData GetAtIndex(int index)
    {
        return Items[index];
    }

    public void AddAtIndex(ItemData item,int index)
    {
        Items[index] = item;
    }
}
