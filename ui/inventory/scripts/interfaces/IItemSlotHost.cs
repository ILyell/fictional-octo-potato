public interface IItemSlotHost
{
    bool IsButtonActive(InvSlotButton button);
    bool SlotHasItem(int index);
    ItemData GetItemDataAtIndex(int index);
    void DropFromPlayer(int index);
    void MoveOrSwap(int from, int to);

	
    SlotHostType GetDragSourceType();
    bool CanAcceptDrop(int toIndex, Godot.Collections.Dictionary data);
    void HandleDrop(int toIndex, Godot.Collections.Dictionary data);
}

public enum SlotHostType
{
    Inventory,
    Equipment
}