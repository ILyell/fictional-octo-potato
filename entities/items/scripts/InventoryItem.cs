using Godot;
using System;

[GlobalClass]
public partial class InventoryItem : Resource
{
    [Export] public string Id = Guid.NewGuid().ToString();
    [Export] public ItemData Item;
    [Export] public Vector2I Position = Vector2I.Zero;
    [Export] public bool Rotated = false;
    public Texture2D GetItemDisplay => Item.InvDisplay;
    public EquipmentSlot GetEquipmentSlot => Item.EquipSlot;
    public bool IsEquipable => Item.IsEquipable;

    public int Width => Rotated ? Item.GridHeight : Item.GridWidth;
    public int Height => Rotated ? Item.GridWidth : Item.GridHeight;

    public static InventoryItem Create(ItemData item)
    {
        return new InventoryItem
        {
            Item = item,
            Position = Vector2I.Zero,
            Rotated = false
        };
    }
}
