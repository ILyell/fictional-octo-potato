using Godot;
public enum DragSourceType
{
    Inventory,
    Equipment,
    World,
    Character
}

public partial class DragContext : GodotObject
{
    public InventoryItem Item { get; set; }
    public DragSourceType SourceType { get; set; }
    public Vector2I InventoryPosition { get; set; }
    public EquipmentSlot EquipmentSlot { get; set; }
    public WorldItem WorldItem { get; set; }
    public Character SourceCharacter { get; set; }
}