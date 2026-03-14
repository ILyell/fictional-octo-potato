using System;
using System.Collections.Generic;
using Godot;

public partial class Character : CharacterBody2D, IComponentHost, ICombatant
{

	private readonly ComponentRegistry _registry = new();
    public void Register(Node component) => _registry.Register(component);
    public void Unregister(Node component) => _registry.Unregister(component);
    public T GetComp<T>() where T : Node => _registry.Get<T>();
    public T GetCompOrNull<T>() where T : Node => _registry.GetOrNull<T>();
	public bool HasComp<T>() where T : Node
	{
		return GetCompOrNull<T>() != null;
	}
	[Export] public PartyMember Data;
	public Vector2 ScreenSize;
	private SelectionComponent _selectionComponent;
	private InventoryComponent _inventoryComponent;
	private EquipmentComponent _equipmentComponent;
	private StatsComponent _statsComponent;
	private AnimatedSprite2D _sprite;
	private WorldItemSpawner WorldItemSpawner;
	private IInteractable _pendingInteract;
	public event Action TurnEnded;
	public event Action<Character> InventoryChanged;
	public event Action<Character> EquipmentChanged;
	public event Action<Character> StatsChanged;
    public event Action<Character> Clicked;
	public float GetCurrentHealth() => _statsComponent.GetCurrentHealth();
	public float GetStat(StatType type) => _statsComponent.GetStat(type);
	public Dictionary<StatType, float> GetAllStats() => _statsComponent.GetAllStats();
    public InventoryItem RemoveFromInventory(InventoryItem item)
    {
        LogService.Log(LogLevel.Debug, $"Removing item from inventory: {item?.Item?.Name}", "Character");
        return _inventoryComponent.RemoveFromInventory(item);
    }

    public void AddInventoryItem(InventoryItem item)
    {
        LogService.Log(LogLevel.Debug, $"Adding item to inventory: {item?.Item?.Name}", "Character");
        _inventoryComponent.AddInventoryItem(item);
    }
	public bool CanPlaceItem(InventoryItem item, Vector2I pos) => _inventoryComponent.CanPlaceItem(item, pos);
	public Inventory GetCharacterInventory() => Data.Inventory;
	public InventoryItem GetEquiped(EquipmentSlot slot) => _equipmentComponent.GetEquipped(slot);
	public bool CanEquip(InventoryItem item) => _equipmentComponent.CanEquip(item);
	public InventoryItem GetItemAt(Vector2I cell) => _inventoryComponent.GetItemAt(cell);
    public bool TryAddItem(InventoryItem item)
    {
        var added = _inventoryComponent.TryAddItem(item);
        LogService.Log(
            added ? LogLevel.Debug : LogLevel.Warning,
            added
                ? $"Added item to inventory: {item?.Item?.Name}"
                : $"Failed to add item to inventory: {item?.Item?.Name}",
            "Character");
        return added;
    }

    public InventoryItem Equip(InventoryItem item)
    {
        LogService.Log(LogLevel.Info, $"Equipping item: {item?.Item?.Name} into {item?.GetEquipmentSlot}", "Character");

        var previousItem = _equipmentComponent.Equip(item);
        _statsComponent.EquipItem(item.Item, item.GetEquipmentSlot);

        if (previousItem != null)
        {
            LogService.Log(LogLevel.Debug, $"Replaced equipped item with: {previousItem.Item?.Name}", "Character");
        }

        return previousItem;
    }
	public SpriteFrames GetSpriteFrames()
	{
		return _sprite.SpriteFrames;
	}

    public InventoryItem Unequip(EquipmentSlot slot)
    {
        LogService.Log(LogLevel.Info, $"Unequipping slot: {slot}", "Character");

        var item = _equipmentComponent.Unequip(slot);
        _statsComponent.Unequip(slot);

        if (item == null)
        {
            LogService.Log(LogLevel.Warning, $"Nothing equipped in slot: {slot}", "Character");
        }
        else
        {
            LogService.Log(LogLevel.Debug, $"Unequipped item: {item.Item?.Name}", "Character");
        }

        return item;
    }

    public override void _Ready()
    {
        LogService.Log(LogLevel.Info, $"Character _Ready start: {Data.Name}", "Character");

        if (Data == null)
        {
            LogService.Log(LogLevel.Error, $"Character {Data.Name} missing PartyMember Data", "Character");
            return;
        }

        var nodes = GetTree().GetNodesInGroup("Level");
        if (nodes.Count > 0)
        {
            _gridlevel = nodes[0] as GridLevel;
            LogService.Log(
                _gridlevel != null ? LogLevel.Debug : LogLevel.Warning,
                _gridlevel != null
                    ? $"Resolved level node: {_gridlevel.Name}"
                    : "Found node in Level group but failed to cast to TestLevel",
                "Character");
        }
        else
        {
            LogService.Log(LogLevel.Warning, "No nodes found in group 'Level'", "Character");
        }

        if (_gridlevel != null)
        {
            // _baseLayer = _gridlevel.GetGroundLevel();

            LogService.Log(
                LogLevel.Debug,
                $"Resolved grid level: {_gridlevel != null}" ,
                "Character");
        }

        WorldItemSpawner = GetTree().GetFirstNodeInGroup("world_item_spawner") as WorldItemSpawner;
        if (WorldItemSpawner == null)
        {
            LogService.Log(LogLevel.Warning, "WorldItemSpawner not found", "Character");
        }
        else
        {
            LogService.Log(LogLevel.Debug, $"Resolved WorldItemSpawner: {WorldItemSpawner.Name}", "Character");
        }

        _inventoryComponent = GetCompOrNull<InventoryComponent>();
        if (_inventoryComponent == null)
            LogService.Log(LogLevel.Error, "Character missing required InventoryComponent", "Character");
        else
            LogService.Log(LogLevel.Debug, "InventoryComponent resolved", "Character");
        _inventoryComponent.Setup(this);
        _equipmentComponent = GetCompOrNull<EquipmentComponent>();
        if (_equipmentComponent == null)
            LogService.Log(LogLevel.Error, "Character missing required EquipmentComponent", "Character");
        else
            LogService.Log(LogLevel.Debug, "EquipmentComponent resolved", "Character");

        _statsComponent = GetCompOrNull<StatsComponent>();
        if (_statsComponent == null)
            LogService.Log(LogLevel.Error, "Character missing required StatsComponent", "Character");
        else
            LogService.Log(LogLevel.Debug, "StatsComponent resolved", "Character");

        _sprite = GetNodeOrNull<AnimatedSprite2D>("CharacterSprite");
        if (_sprite == null)
            LogService.Log(LogLevel.Error, "Character missing AnimatedSprite2D at path 'CharacterSprite'", "Character");
        else
            LogService.Log(LogLevel.Debug, "CharacterSprite resolved", "Character");

        if (_inventoryComponent != null)
        {
            _inventoryComponent.SetInventory(Data.Inventory);
            _inventoryComponent.InventoryChanged += OnInventoryChanged;
            LogService.Log(LogLevel.Debug, "Inventory initialized and InventoryChanged handler attached", "Character");
        }

        if (_equipmentComponent != null)
        {
            _equipmentComponent.SetEquipment(Data.Equipment);
            _equipmentComponent.EquipmentChanged += OnEquipmentChanged;
            LogService.Log(LogLevel.Debug, "Equipment initialized and EquipmentChanged handler attached", "Character");
        }

        if (_statsComponent != null)
        {
            _statsComponent.StatsChanged += OnStatsChanged;
            LogService.Log(LogLevel.Debug, "StatsChanged handler attached", "Character");
        }

        if (_sprite != null)
        {
            _sprite.SpriteFrames = Data.MainSprites;

            if (Data.SelectShader is ShaderMaterial mat)
            {
                var inst = (ShaderMaterial)mat.Duplicate(true);
                _sprite.Material = inst;
                inst.SetShaderParameter("enabled", false);
                LogService.Log(LogLevel.Debug, "Selection shader material duplicated and assigned", "Character");
            }
            else
            {
                LogService.Log(LogLevel.Warning, "PartyMember SelectShader was null or not a ShaderMaterial", "Character");
            }

            _sprite.Play("idle");
            LogService.Log(LogLevel.Debug, "Character idle animation started", "Character");
        }
        _selectionComponent = GetCompOrNull<SelectionComponent>();
        if (_selectionComponent == null)
            LogService.Log(LogLevel.Error, "Character missing required SelectionComponent", "Character");
        else
            LogService.Log(LogLevel.Debug, "SelectionComponent resolved", "Character");
        _selectionComponent.SetSelectionHighlightTarget(_sprite);
        _selectionComponent.Setup();

        var area = _selectionComponent?.SelectionArea;
        if (area != null)
        {
            area.InputEvent += OnClickAreaInput;
            LogService.Log(LogLevel.Debug, "Bound SelectionArea input event", "Character");
        }
        else
        {
            LogService.Log(LogLevel.Warning, "SelectionArea not found under SelectionComponent", "Character");
        }
        ScreenSize = GetViewportRect().Size;

        if (_selectionComponent != null)
        {
            _selectionComponent.OutlineMat = _sprite?.Material as ShaderMaterial;
            _selectionComponent.SetSelected(false);
            LogService.Log(LogLevel.Debug, "Selection component initialized", "Character");
        }

        ZIndex = 10;
        ZAsRelative = false;

        LogService.Log(LogLevel.Info, $"Character _Ready complete: {Data.Name}", "Character");
    }


    public void OnInventoryChanged(Character character)
    {
        LogService.Log(LogLevel.Debug, $"InventoryChanged fired for {character?.Data.Name}", "Character");
        InventoryChanged?.Invoke(character);
    }

    private void OnEquipmentChanged(Character character)
    {
        LogService.Log(LogLevel.Debug, $"EquipmentChanged fired for {character?.Data.Name}", "Character");
        EquipmentChanged?.Invoke(character);
    }

    private void OnStatsChanged(Character character)
    {
        LogService.Log(LogLevel.Debug, $"StatsChanged fired for {character?.Data.Name}", "Character");
        StatsChanged?.Invoke(character);
    }

    public bool TryMoveItem(DragContext drag, ItemDestination destination)
    {
        if (drag == null)
        {
            LogService.Log(LogLevel.Warning, "TryMoveItem called with null drag context", "Character");
            return false;
        }

        if (drag.Item == null)
        {
            LogService.Log(LogLevel.Warning, "TryMoveItem called with null drag item", "Character");
            return false;
        }

        LogService.Log(
            LogLevel.Debug,
            $"TryMoveItem source={drag.SourceType}, item={drag.Item.Item?.Name}, destination={destination?.GetType().Name}",
            "Character");

        var result = destination switch
        {
            InventoryDestination inv => TryMoveToInventory(drag, inv.Cell),
            EquipmentDestination eq => TryMoveToEquipment(drag, eq.Slot),
            AutoInventoryDestination => TryAutoMoveItemToInventory(drag),
            WorldDestination => TryMoveItemToWorld(drag),
            _ => false
        };

        LogService.Log(
            result ? LogLevel.Debug : LogLevel.Warning,
            result
                ? $"TryMoveItem succeeded for {drag.Item.Item?.Name}"
                : $"TryMoveItem failed for {drag.Item.Item?.Name}",
            "Character");

        return result;
    }

 	private bool TryAutoMoveItemToInventory(DragContext drag)
    {
        LogService.Log(LogLevel.Debug, $"TryAutoMoveItemToInventory source={drag.SourceType}", "Character");

        switch (drag.SourceType)
        {
            case DragSourceType.World:
            {
                var added = _inventoryComponent.TryAddItem(drag.Item);
                if (!added)
                {
                    LogService.Log(LogLevel.Warning, $"Failed to auto-add world item to inventory: {drag.Item?.Item?.Name}", "Character");
                    return false;
                }

                drag.WorldItem?.QueueFree();
                LogService.Log(LogLevel.Info, $"Picked up world item into inventory: {drag.Item?.Item?.Name}", "Character");
                return true;
            }

            case DragSourceType.Equipment:
            {
                var unequipped = Unequip(drag.EquipmentSlot);
                if (unequipped == null)
                {
                    LogService.Log(LogLevel.Warning, $"Failed to unequip slot during auto-move: {drag.EquipmentSlot}", "Character");
                    return false;
                }

                var added = _inventoryComponent.TryAddItem(unequipped);
                LogService.Log(
                    added ? LogLevel.Info : LogLevel.Warning,
                    added
                        ? $"Moved equipped item to inventory: {unequipped.Item?.Name}"
                        : $"Failed to move equipped item to inventory: {unequipped.Item?.Name}",
                    "Character");

                return added;
            }

            case DragSourceType.Inventory:
            {
                var added = _inventoryComponent.TryAddItem(drag.Item);
                LogService.Log(
                    added ? LogLevel.Debug : LogLevel.Warning,
                    added
                        ? $"Auto-move inventory item succeeded: {drag.Item?.Item?.Name}"
                        : $"Auto-move inventory item failed: {drag.Item?.Item?.Name}",
                    "Character");

                return added;
            }
        }

        LogService.Log(LogLevel.Warning, $"Unhandled DragSourceType in TryAutoMoveItemToInventory: {drag.SourceType}", "Character");
        return false;
    }

	private bool TryMoveToInventory(DragContext drag, Vector2I targetCell)
    {
        var item = drag.Item;
        item.Position = targetCell;

        LogService.Log(LogLevel.Debug, $"TryMoveToInventory item={item?.Item?.Name}, source={drag.SourceType}, targetCell={targetCell}", "Character");

        switch (drag.SourceType)
        {
            case DragSourceType.Inventory:
            {
                if (!_inventoryComponent.CanPlaceItem(item, targetCell))
                {
                    LogService.Log(LogLevel.Warning, $"Cannot place item {item?.Item?.Name} at {targetCell}", "Character");
                    return false;
                }

                _inventoryComponent.MoveOrSwap(item);
                LogService.Log(LogLevel.Info, $"Moved inventory item {item?.Item?.Name} to {targetCell}", "Character");
                return true;
            }

            case DragSourceType.Equipment:
            {
                if (!_inventoryComponent.CanPlaceItem(item, targetCell))
                {
                    LogService.Log(LogLevel.Warning, $"Cannot place unequipped item {item?.Item?.Name} at {targetCell}", "Character");
                    return false;
                }

                var unequipped = Unequip(drag.EquipmentSlot);
                if (unequipped == null)
                {
                    LogService.Log(LogLevel.Warning, $"Failed to unequip {drag.EquipmentSlot} for move to inventory", "Character");
                    return false;
                }

                unequipped.Position = targetCell;
                AddInventoryItem(unequipped);
                LogService.Log(LogLevel.Info, $"Moved equipped item {unequipped.Item?.Name} to inventory cell {targetCell}", "Character");
                return true;
            }
        }

        LogService.Log(LogLevel.Warning, $"Unhandled DragSourceType in TryMoveToInventory: {drag.SourceType}", "Character");
        return false;
    }

	private bool TryMoveItemToWorld(DragContext drag)
    {
        if (drag.Item?.Item == null)
        {
            LogService.Log(LogLevel.Warning, "TryMoveItemToWorld called with null item", "Character");
            return false;
        }

        if (WorldItemSpawner == null)
        {
            LogService.Log(LogLevel.Error, "TryMoveItemToWorld failed because WorldItemSpawner is null", "Character");
            return false;
        }

        LogService.Log(LogLevel.Debug, $"TryMoveItemToWorld item={drag.Item.Item.Name}, source={drag.SourceType}", "Character");

        switch (drag.SourceType)
        {
            case DragSourceType.Inventory:
            {
                var item = _inventoryComponent.GetItem(drag.Item);
                if (item == null)
                {
                    LogService.Log(LogLevel.Warning, $"Inventory item not found for world drop: {drag.Item?.Item?.Name}", "Character");
                    return false;
                }

                RemoveFromInventory(item);

                Vector2 dropPos = GlobalPosition + Vector2.Right * 24f;
                WorldItemSpawner.Drop(item.Item, dropPos);

                LogService.Log(LogLevel.Info, $"Dropped inventory item to world: {item.Item?.Name} at {dropPos}", "Character");
                return true;
            }

            case DragSourceType.Equipment:
            {
                var item = Unequip(drag.EquipmentSlot);
                if (item == null)
                {
                    LogService.Log(LogLevel.Warning, $"Failed to unequip slot {drag.EquipmentSlot} for world drop", "Character");
                    return false;
                }

                Vector2 dropPos = GlobalPosition + Vector2.Right * 24f;
                WorldItemSpawner.Drop(item.Item, dropPos);

                LogService.Log(LogLevel.Info, $"Dropped equipped item to world: {item.Item?.Name} at {dropPos}", "Character");
                return true;
            }
        }

        LogService.Log(LogLevel.Warning, $"Unhandled DragSourceType in TryMoveItemToWorld: {drag.SourceType}", "Character");
        return false;
    }

 	private bool TryMoveToEquipment(DragContext drag, EquipmentSlot targetSlot)
    {
        var item = drag.Item;

        if (item?.Item == null)
        {
            LogService.Log(LogLevel.Warning, "TryMoveToEquipment called with null item", "Character");
            return false;
        }

        if (!item.Item.IsEquipable)
        {
            LogService.Log(LogLevel.Warning, $"Item is not equipable: {item.Item.Name}", "Character");
            return false;
        }

        if (item.Item.EquipSlot != targetSlot)
        {
            LogService.Log(LogLevel.Warning, $"Equip slot mismatch for {item.Item.Name}: item slot={item.Item.EquipSlot}, target slot={targetSlot}", "Character");
            return false;
        }

        LogService.Log(LogLevel.Debug, $"TryMoveToEquipment item={item.Item.Name}, source={drag.SourceType}, targetSlot={targetSlot}", "Character");

        switch (drag.SourceType)
        {
            case DragSourceType.Inventory:
            {
                var inventoryItem = _inventoryComponent.GetItem(item);
                if (inventoryItem == null)
                {
                    LogService.Log(LogLevel.Warning, $"Inventory item not found for equip: {item.Item.Name}", "Character");
                    return false;
                }

                RemoveFromInventory(inventoryItem);

                var previous = _equipmentComponent.Equip(inventoryItem);
                _statsComponent.EquipItem(inventoryItem.Item, targetSlot);

                LogService.Log(LogLevel.Info, $"Equipped item from inventory: {inventoryItem.Item.Name} into {targetSlot}", "Character");

                if (previous != null)
                {
                    var addedBack = _inventoryComponent.TryAddItem(previous);
                    if (!addedBack)
                    {
                        LogService.Log(LogLevel.Error, $"Failed to return replaced item to inventory during equip rollback: {previous.Item?.Name}", "Character");

                        var current = Unequip(targetSlot);
                        if (current != null)
                            AddInventoryItem(current);

                        AddInventoryItem(previous);
                        AddInventoryItem(inventoryItem);

                        LogService.Log(LogLevel.Warning, $"Rolled back equip operation for {inventoryItem.Item.Name}", "Character");
                        return false;
                    }

                    LogService.Log(LogLevel.Debug, $"Returned replaced equipped item to inventory: {previous.Item?.Name}", "Character");
                }

                return true;
            }

            case DragSourceType.Equipment:
            {
                if (drag.EquipmentSlot == targetSlot)
                {
                    LogService.Log(LogLevel.Debug, $"Item already equipped in target slot: {targetSlot}", "Character");
                    return true;
                }

                var sourceItem = GetEquiped(drag.EquipmentSlot);
                if (sourceItem == null)
                {
                    LogService.Log(LogLevel.Warning, $"No source item equipped in slot: {drag.EquipmentSlot}", "Character");
                    return false;
                }

                var targetItem = GetEquiped(targetSlot);

                if (targetItem != null && targetItem.Item.EquipSlot != drag.EquipmentSlot)
                {
                    LogService.Log(LogLevel.Warning, $"Target item {targetItem.Item?.Name} cannot swap into source slot {drag.EquipmentSlot}", "Character");
                    return false;
                }

                var removedSource = Unequip(drag.EquipmentSlot);
                if (removedSource == null)
                {
                    LogService.Log(LogLevel.Warning, $"Failed to unequip source slot for swap: {drag.EquipmentSlot}", "Character");
                    return false;
                }

                InventoryItem removedTarget = null;
                if (targetItem != null)
                    removedTarget = Unequip(targetSlot);

                _equipmentComponent.Equip(removedSource);
                _statsComponent.EquipItem(removedSource.Item, targetSlot);

                if (removedTarget != null)
                {
                    _equipmentComponent.Equip(removedTarget);
                    _statsComponent.EquipItem(removedTarget.Item, drag.EquipmentSlot);

                    LogService.Log(LogLevel.Info, $"Swapped equipped items: {removedSource.Item?.Name} <-> {removedTarget.Item?.Name}", "Character");
                }
                else
                {
                    LogService.Log(LogLevel.Info, $"Moved equipped item {removedSource.Item?.Name} from {drag.EquipmentSlot} to {targetSlot}", "Character");
                }

                return true;
            }
        }

        LogService.Log(LogLevel.Warning, $"Unhandled DragSourceType in TryMoveToEquipment: {drag.SourceType}", "Character");
        return false;
    }



    private void OnClickAreaInput(Node viewport, InputEvent @event, long shapeIdx)
    {
        if (@event is InputEventMouseButton mb &&
            mb.ButtonIndex == MouseButton.Left &&
            mb.Pressed)
        {
            LogService.Log(LogLevel.Debug, $"Character clicked: {Data.Name}", "Character");
            Clicked?.Invoke(this);
        }
    }

	public override void _ExitTree()
    {
        LogService.Log(LogLevel.Info, $"Character _ExitTree start: {Data.Name}", "Character");

        var area = _selectionComponent?.GetNodeOrNull<Area2D>("SelectionArea");
        if (area != null)
        {
            area.InputEvent -= OnClickAreaInput;
            LogService.Log(LogLevel.Debug, "Unbound SelectionArea input event", "Character");
        }

        if (_inventoryComponent != null)
        {
            _inventoryComponent.InventoryChanged -= OnInventoryChanged;
            LogService.Log(LogLevel.Debug, "Detached InventoryChanged handler", "Character");
        }

        if (_equipmentComponent != null)
        {
            _equipmentComponent.EquipmentChanged -= OnEquipmentChanged;
            LogService.Log(LogLevel.Debug, "Detached EquipmentChanged handler", "Character");
        }

        if (_statsComponent != null)
        {
            _statsComponent.StatsChanged -= OnStatsChanged;
            LogService.Log(LogLevel.Debug, "Detached StatsChanged handler", "Character");
        }

        LogService.Log(LogLevel.Info, $"Character _ExitTree complete: {Data.Name}", "Character");
    }
}
