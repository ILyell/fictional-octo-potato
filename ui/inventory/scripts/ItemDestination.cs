using Godot;
public abstract record ItemDestination;

public record InventoryDestination(Vector2I Cell) : ItemDestination;
public record EquipmentDestination(EquipmentSlot Slot) : ItemDestination;
public record AutoInventoryDestination() : ItemDestination;
public record WorldDestination() : ItemDestination;
public record CharacterDestination(Character character) : ItemDestination;