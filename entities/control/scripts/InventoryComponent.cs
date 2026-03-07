using Godot;
using System;

public partial class InventoryComponent : GameComponent
{
	public event Action<Character> InventoryChanged;
	public WorldItemSpawner WorldSpawner;
	private Character _character;
	public Inventory Inventory { get; private set; }
	// public event Action<int> SlotChanged;
	public void SetInventory(Inventory inventory) => Inventory = inventory;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{	
		_character = GetParent<Character>();
	}

	public void NotifyInventoryChanged()
	{
		InventoryChanged?.Invoke(_character);
	}

	public void AddAtIndex(ItemData item, int index)
	{
		if (Inventory.GetAtIndex(index) != null)
		{
			Inventory.Add(item);
			NotifyInventoryChanged();
		} 
		else
		{
			Inventory.AddAtIndex(item, index);
		}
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