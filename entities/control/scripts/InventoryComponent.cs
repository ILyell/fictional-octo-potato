using Godot;
using System;

public partial class InventoryComponent : GameComponent
{
    public event Action<Character> InventoryChanged;

    public WorldItemSpawner WorldSpawner;

    private Character _character;
    private Inventory _inventory;

    public void SetInventory(Inventory inventory)
    {
        _inventory = inventory ?? new Inventory();

        LogService.Log(
            inventory != null ? LogLevel.Info : LogLevel.Warning,
            inventory != null
                ? "SetInventory applied provided Inventory instance"
                : "SetInventory received null, created new Inventory instance",
            "InventoryComponent");

        NotifyInventoryChanged();
    }

    public InventoryItem GetItem(InventoryItem item)
    {
        if (_inventory == null)
        {
            LogService.Log(LogLevel.Error, "GetItem failed because inventory is null", "InventoryComponent");
            return null;
        }

        return _inventory.GetItem(item);
    }

    public override void _Ready()
    {

    }

    public void Setup(Character character)
    {
        _character = character;
        _inventory = character.Data.Inventory;
        if (_inventory == null)
        {
            LogService.Log(LogLevel.Warning, "InventoryComponent _Ready with null inventory; waiting for SetInventory", "InventoryComponent");
        }

        LogService.Log(LogLevel.Info, $"InventoryComponent _Ready complete: {Name}", "InventoryComponent");
    }
    public bool InventoryContains(InventoryItem item)
    {
        if (_inventory == null)
        {
            LogService.Log(LogLevel.Error, "InventoryContains failed because inventory is null", "InventoryComponent");
            return false;
        }

        var contains = _inventory.Items.Contains(item);

        LogService.Log(
            LogLevel.Debug,
            $"InventoryContains item={item?.Item?.Name}, id={item?.Id}, result={contains}",
            "InventoryComponent");

        return contains;
    }

    public bool CanPlaceItem(InventoryItem item, Vector2I pos)
    {
        if (_inventory == null)
        {
            LogService.Log(LogLevel.Error, "CanPlaceItem failed because inventory is null", "InventoryComponent");
            return false;
        }

        if (item == null)
        {
            LogService.Log(LogLevel.Warning, $"CanPlaceItem failed because item is null at pos={pos}", "InventoryComponent");
            return false;
        }

        if (pos.X < 0 || pos.Y < 0)
        {
            LogService.Log(LogLevel.Debug, $"CanPlaceItem rejected negative position pos={pos} for item={item.Item?.Name}", "InventoryComponent");
            return false;
        }

        if (pos.X + item.Width > _inventory.Width || pos.Y + item.Height > _inventory.Height)
        {
            LogService.Log(
                LogLevel.Debug,
                $"CanPlaceItem rejected out-of-bounds placement for item={item.Item?.Name} at pos={pos} size=({item.Width},{item.Height}) inventory=({_inventory.Width},{_inventory.Height})",
                "InventoryComponent");
            return false;
        }

        foreach (var other in _inventory.Items)
        {
            if (other == null || other == item || other.Item == null)
                continue;

            if (RectsOverlap(
                pos, new Vector2I(item.Width, item.Height),
                other.Position, new Vector2I(other.Width, other.Height)))
            {
                LogService.Log(
                    LogLevel.Debug,
                    $"CanPlaceItem rejected overlap. item={item.Item?.Name} at pos={pos} overlaps other={other.Item?.Name} at {other.Position}",
                    "InventoryComponent");
                return false;
            }
        }

        return true;
    }

    public bool TryAddItem(InventoryItem item)
    {
        if (_inventory == null)
        {
            LogService.Log(LogLevel.Error, "TryAddItem failed because inventory is null", "InventoryComponent");
            return false;
        }

        if (item == null)
        {
            LogService.Log(LogLevel.Warning, "TryAddItem failed because item is null", "InventoryComponent");
            return false;
        }

        LogService.Log(LogLevel.Debug, $"TryAddItem start item={item.Item?.Name}, id={item.Id}", "InventoryComponent");

        if (TryFindSpace(item, out var pos))
        {
            item.Position = pos;
            item.Rotated = false;

            var added = AddInventoryItem(item);

            LogService.Log(
                added ? LogLevel.Info : LogLevel.Warning,
                added
                    ? $"TryAddItem succeeded without rotation. item={item.Item?.Name}, pos={pos}"
                    : $"TryAddItem failed during add after finding space. item={item.Item?.Name}, pos={pos}",
                "InventoryComponent");

            return added;
        }

        if (item.Item?.CanRotate == true)
        {
            item.Rotated = true;

            if (TryFindSpace(item, out pos))
            {
                item.Position = pos;

                var added = AddInventoryItem(item);

                LogService.Log(
                    added ? LogLevel.Info : LogLevel.Warning,
                    added
                        ? $"TryAddItem succeeded with rotation. item={item.Item?.Name}, pos={pos}"
                        : $"TryAddItem failed during add after rotated fit. item={item.Item?.Name}, pos={pos}",
                    "InventoryComponent");

                return added;
            }

            item.Rotated = false;
        }

        LogService.Log(LogLevel.Warning, $"TryAddItem failed. No space found for item={item.Item?.Name}", "InventoryComponent");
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
        if (_inventory == null)
        {
            LogService.Log(LogLevel.Error, "AddItemFromData failed because inventory is null", "InventoryComponent");
            return false;
        }

        var added = _inventory.AddItem(item, position, rotated);
        if (added)
        {
            LogService.Log(
                LogLevel.Info,
                $"AddItemFromData succeeded. item={item?.Name}, position={position}, rotated={rotated}",
                "InventoryComponent");

            NotifyInventoryChanged();
            return true;
        }

        LogService.Log(
            LogLevel.Warning,
            $"AddItemFromData failed. item={item?.Name}, position={position}, rotated={rotated}",
            "InventoryComponent");

        return false;
    }

    public bool AddInventoryItem(InventoryItem item)
    {
        if (_inventory == null)
        {
            LogService.Log(LogLevel.Error, "AddInventoryItem failed because inventory is null", "InventoryComponent");
            return false;
        }

        var added = _inventory.AddInventoryItem(item);
        if (added)
        {
            LogService.Log(LogLevel.Info, $"AddInventoryItem succeeded. item={item?.Item?.Name}, id={item?.Id}", "InventoryComponent");
            NotifyInventoryChanged();
            return true;
        }

        LogService.Log(LogLevel.Warning, $"AddInventoryItem failed. item={item?.Item?.Name}, id={item?.Id}", "InventoryComponent");
        return false;
    }

    public InventoryItem RemoveFromInventory(InventoryItem item)
    {
        if (_inventory == null)
        {
            LogService.Log(LogLevel.Error, "RemoveFromInventory failed because inventory is null", "InventoryComponent");
            return null;
        }

        var previous = _inventory.RemoveItem(item);
        if (previous == null)
        {
            LogService.Log(LogLevel.Warning, $"RemoveFromInventory failed. item={item?.Item?.Name}, id={item?.Id}", "InventoryComponent");
            return null;
        }

        LogService.Log(LogLevel.Info, $"RemoveFromInventory succeeded. item={previous.Item?.Name}, id={previous.Id}", "InventoryComponent");
        NotifyInventoryChanged();
        return previous;
    }

    public bool TryFindSpace(InventoryItem item, out Vector2I foundPos)
    {
        if (_inventory == null)
        {
            LogService.Log(LogLevel.Error, "TryFindSpace failed because inventory is null", "InventoryComponent");
            foundPos = Vector2I.Zero;
            return false;
        }

        if (item == null || item.Item == null)
        {
            LogService.Log(LogLevel.Warning, "TryFindSpace failed because item or item.Item is null", "InventoryComponent");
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

                    LogService.Log(
                        LogLevel.Debug,
                        $"TryFindSpace found position for item={item.Item?.Name} at {foundPos}",
                        "InventoryComponent");

                    return true;
                }
            }
        }

        foundPos = Vector2I.Zero;

        LogService.Log(
            LogLevel.Debug,
            $"TryFindSpace found no position for item={item.Item?.Name}",
            "InventoryComponent");

        return false;
    }

    public InventoryItem GetItemAt(Vector2I cell)
    {
        if (_inventory == null)
        {
            LogService.Log(LogLevel.Error, $"GetItemAt failed because inventory is null. cell={cell}", "InventoryComponent");
            return null;
        }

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
                LogService.Log(
                    LogLevel.Debug,
                    $"GetItemAt found item={item.Item?.Name} at cell={cell}",
                    "InventoryComponent");

                return item;
            }
        }

        LogService.Log(LogLevel.Debug, $"GetItemAt found no item at cell={cell}", "InventoryComponent");
        return null;
    }

    public bool RotateItem(InventoryItem item)
    {
        if (_inventory == null)
        {
            LogService.Log(LogLevel.Error, "RotateItem failed because inventory is null", "InventoryComponent");
            return false;
        }

        if (item == null || item.Item == null || !item.Item.CanRotate)
        {
            LogService.Log(LogLevel.Warning, $"RotateItem failed. item={item?.Item?.Name}, canRotate={item?.Item?.CanRotate}", "InventoryComponent");
            return false;
        }

        item.Rotated = !item.Rotated;

        if (!CanPlaceItem(item, item.Position))
        {
            item.Rotated = !item.Rotated;

            LogService.Log(
                LogLevel.Warning,
                $"RotateItem rejected because rotated placement is invalid. item={item.Item?.Name}, pos={item.Position}",
                "InventoryComponent");

            return false;
        }

        _inventory.EmitChanged();

        LogService.Log(
            LogLevel.Info,
            $"RotateItem succeeded. item={item.Item?.Name}, rotated={item.Rotated}, pos={item.Position}",
            "InventoryComponent");

        return true;
    }

    public void MoveOrSwap(InventoryItem item)
    {
        if (_inventory == null)
        {
            LogService.Log(LogLevel.Error, "MoveOrSwap failed because inventory is null", "InventoryComponent");
            return;
        }

        if (item == null)
        {
            LogService.Log(LogLevel.Warning, "MoveOrSwap failed because item is null", "InventoryComponent");
            return;
        }

        var oldItem = _inventory.GetItem(item);
        if (oldItem == null)
        {
            LogService.Log(LogLevel.Warning, $"MoveOrSwap failed because original item was not found. item={item.Item?.Name}, id={item.Id}", "InventoryComponent");
            return;
        }

        var oldPos = oldItem.Position;
        oldItem.Position = item.Position;

        LogService.Log(
            LogLevel.Info,
            $"MoveOrSwap moved item={oldItem.Item?.Name} from {oldPos} to {oldItem.Position}",
            "InventoryComponent");

        NotifyInventoryChanged();
    }

    public void NotifyInventoryChanged()
    {
        LogService.Log(
            LogLevel.Debug,
            _character != null
                ? $"NotifyInventoryChanged for character={_character.Name}"
                : "NotifyInventoryChanged with null character",
            "InventoryComponent");

        InventoryChanged?.Invoke(_character);
    }
}