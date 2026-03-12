using Godot;
using System;

public partial class InventoryComponent : GameComponent
{
	public event Action<Character> InventoryChanged;
	public WorldItemSpawner WorldSpawner;
	private Character _character;
	private Inventory _inventory;
	public void SetInventory(Inventory inventory) => _inventory = inventory;
	public InventoryItem GetItem(InventoryItem item) => _inventory.GetItem(item);
	public override void _Ready()
	{	
		_character = GetParent<Character>();
	}

	public bool InventoryContains(InventoryItem item)
	{
		return _inventory.Items.Contains(item);
	}
	public bool CanPlaceItem(InventoryItem item, Vector2I pos)
	{
		if (item == null)
        return false;

		if (pos.X < 0 || pos.Y < 0)
			return false;

		if (pos.X + item.Width > _inventory.Width || pos.Y + item.Width > _inventory.Height)
			return false;
		foreach (var other in _inventory.Items)
		{
			if (other == null || other == item || other.Item == null)
				continue;

			if (RectsOverlap(
				pos, new Vector2I(item.Width, item.Height),
				other.Position, new Vector2I(other.Width, other.Height)))
			{
				return false;
			};
		};

		return true;
	}

	public bool TryAddItem(InventoryItem item)
	{
		if (item == null)
			return false;


		if (TryFindSpace(item, out var pos))
		{
			item.Position = pos;
			item.Rotated = false;
			return AddInventoryItem(item);
		};

		if (item.Item.CanRotate)
		{	
			item.Rotated = true;
			if (TryFindSpace(item, out pos))
			{
				item.Position = pos;
				return AddInventoryItem(item);
			}
		};
		return false;
	}

	
	private bool RectsOverlap(Vector2I posA, Vector2I sizeA, Vector2I posB, Vector2I sizeB)
	{
		return posA.X < posB.X + sizeB.X &&
			posA.X + sizeA.X > posB.X &&
			posA.Y < posB.Y + sizeB.Y &&
			posA.Y + sizeA.Y > posB.Y;
	}
	public bool AddItemFromData(ItemData item, Vector2I position, bool rotated = false)
	{
		if (_inventory.AddItem(item, position, rotated))
		{
			NotifyInventoryChanged();
			return true;
		}
		return false;
	}

	public bool AddInventoryItem(InventoryItem item)
	{
		if (_inventory.AddInventoryItem(item))
		{
			NotifyInventoryChanged();
			return true;
		};
		return false;
	}

	public InventoryItem RemoveFromInventory(InventoryItem item)
	{
		var previous = _inventory.RemoveItem(item);
		if (previous == null){
			 return null;
		}
		NotifyInventoryChanged();
		return previous;
	}

	public bool TryFindSpace(InventoryItem item, out Vector2I foundPos)
	{
		if (item == null || item.Item == null)
		{
			foundPos = Vector2I.Zero;
			return false;
		}

		int maxX = _inventory.Width - item.Width;
		int maxY = _inventory.Height - item.Height;

		for (int y = 0; y <= maxY; y++)
		{
			for (int x = 0; x <= maxX; x++)
			{
				var pos = new Vector2I(x, y);

				if (CanPlaceItem(item, pos))
				{
					foundPos = pos;
					return true;
				}
			}
		}

		foundPos = Vector2I.Zero;
		return false;
	}
	
    public InventoryItem GetItemAt(Vector2I cell)
    {
        foreach (var item in _inventory.Items)
        {
            if (item == null || item.Item == null)
                continue;

            int itemWidth = item.Rotated ? item.Item.GridHeight : item.Item.GridWidth;
            int itemHeight = item.Rotated ? item.Item.GridWidth : item.Item.GridHeight;

            if (cell.X >= item.Position.X &&
                cell.X < item.Position.X + itemWidth &&
                cell.Y >= item.Position.Y &&
                cell.Y < item.Position.Y + itemHeight)
            {
                return item;
            }
        }

        return null;
    }

    public bool RotateItem(InventoryItem item)
    {
        if (item == null || item.Item == null || !item.Item.CanRotate)
            return false;

        item.Rotated = !item.Rotated;

        if (!CanPlaceItem(item, item.Position))
        {
            item.Rotated = !item.Rotated;
            return false;
        }

        _inventory.EmitChanged();
        return true;
    }
	public void MoveOrSwap(InventoryItem item)
	{
		var oldItem = _inventory.GetItem(item);
		oldItem.Position = item.Position;
		NotifyInventoryChanged();
	}

	// public int Add(ItemData item)
	// {
	// 	int index = _inventory.Add(item);
	// 	return index;
	// }

	// public ItemData GetItemAtIndex(int index)
	// {
	// 	var item = _inventory.GetAtIndex(index);
	// 	return item;
	// }
	// public void RemoveFromSlot(int index)
	// {
	// 	Inventory._inventory(index);
	// 	NotifyInventoryChanged();
	// }
	public void NotifyInventoryChanged()
	{
		InventoryChanged?.Invoke(_character);
	}

}
