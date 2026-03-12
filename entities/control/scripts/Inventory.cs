using System;
using System.Linq;
using Godot;
using Godot.Collections;

[GlobalClass]
public partial class Inventory : Resource
{
    [Export] public int Width = 10;
    [Export] public int Height = 6;
    [Export] public Array<InventoryItem> Items = new();

    public void Swap(int a, int b)
    {
        var tmp = Items[a];
        Items[a] = Items[b];
        Items[b] = tmp;
        EmitChanged();
    }

    public bool AddInventoryItem(InventoryItem item)
    {
        if (item == null)
            return false;
        Items.Add(item);
        EmitChanged();
        return true;
    }

    public bool AddItem(ItemData item, Vector2I position, bool rotated = false)
    {
        if (item == null)
            return false;

        var entry = new InventoryItem
        {
            Item = item,
            Position = position,
            Rotated = rotated
        };

        Items.Add(entry);
        EmitChanged();
        return true;
    }

    public InventoryItem RemoveItem(InventoryItem item)
    {
        if (item == null)
            return null;

        Items.Remove(item);
        EmitChanged();
        return item;
    }
    public InventoryItem GetItem(InventoryItem item)
    {   
        var outItem = Items.First(i => i.Id == item.Id);
        return outItem;
    }

    // public void AddAtIndex(ItemData item,int index)
    // {
    //     Items[index] = item;
    // }
}
