using Godot;
using System;

public partial class InventoryComponent : GameComponent
{
	public event Action<ulong, Inventory> InventoryChanged;
	public WorldItemSpawner WorldSpawner;
	private Character _character;
	public Inventory Inventory { get; private set; }
	private ulong _characterId;
	// public event Action<int> SlotChanged;
	public void SetInventory(Inventory inventory) => Inventory = inventory;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{	
		WorldSpawner = GetTree().GetFirstNodeInGroup("world_item_spawner") as WorldItemSpawner;
		_character = GetParent<Character>();
		_characterId = _character.GetInstanceId();
	}

	public void NotifyInventoryChanged()
	{
		InventoryChanged?.Invoke(_characterId, Inventory);
	}
	public void Swap(int from, int to)
	{
		Inventory.Swap(from, to);
		NotifyInventoryChanged();
	}

	public int Add(ItemData item)
	{
		int index = Inventory.Add(item);
		NotifyInventoryChanged();
		return index;
	}

	public ItemData GetItemAtIndex(int index)
	{
		var item = Inventory.GetAtIndex(index);
		return item;
	}
	public void RemoveFromSlot(int index)
	{
		Inventory.RemoveAtIndex(index);
		NotifyInventoryChanged();
	}

	public void DropFromPlayer(int index)
    {   
        var item = GetItemAtIndex(index);
        var playerGlobalPosition = _character.GlobalPosition;
        Vector2 dir = Vector2.Right;
        var dropDistance = 24f;
        var position = playerGlobalPosition + dir * dropDistance;
        WorldSpawner.Drop(item, position);
        RemoveFromSlot(index);
		NotifyInventoryChanged();
    }
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}

public readonly struct ItemStack
{
	public ItemData Data { get; }
	public int Amount { get; }

	public ItemStack(ItemData data, int amount)
	{
		Data = data;
		Amount = amount;
	}

	public bool IsEmpty => Data == null || Amount <= 0;
}

public struct InventorySlot
{
	public ItemData Data;
	public int Amount;

	public bool IsEmpty => Data == null || Amount <= 0;

	public void Clear()
	{
		Data = null;
		Amount = 0;
	}

}