using System;
using System.Collections.Generic;
using Godot;

public partial class Character : CharacterBody2D, IComponentHost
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
	public const float Speed = 100.0f;
	public const float JumpVelocity = -400.0f;
	public Vector2 ScreenSize;
	private SelectionComponent _selectionComponent;
	private InventoryComponent _inventoryComponent;
	private EquipmentComponent _equipmentComponent;
	private StatsComponent _statsComponent;
	private AnimatedSprite2D _sprite;
	private WorldItemSpawner WorldItemSpawner;
	private IInteractable _pendingInteract;
	
	public event Action<Character> InventoryChanged;
	public event Action<Character> EquipmentChanged;
	public event Action<Character> StatsChanged;
    public event Action<Character> Clicked;
	public float GetCurrentHealth() => _statsComponent.GetCurrentHealth();
	public float GetStat(StatType type) => _statsComponent.GetStat(type);
	public Dictionary<StatType, float> GetAllStats() => _statsComponent.GetAllStats();
	// public ItemData GetInvItemAtIndex(int index) => _inventoryComponent.GetItemAtIndex(index);
	public InventoryItem RemoveFromInventory(InventoryItem item) => _inventoryComponent.RemoveFromInventory(item);
	public void AddInventoryItem(InventoryItem item) => _inventoryComponent.AddInventoryItem(item);
	public bool CanPlaceItem(InventoryItem item, Vector2I pos) => _inventoryComponent.CanPlaceItem(item, pos);
	public Inventory GetCharacterInventory() => Data.Inventory;
	public InventoryItem GetEquiped(EquipmentSlot slot) => _equipmentComponent.GetEquiped(slot);
	public bool CanEquip(InventoryItem item) => _equipmentComponent.CanEquip(item);
	public InventoryItem GetItemAt(Vector2I cell) => _inventoryComponent.GetItemAt(cell);
	public bool TryAddItem(InventoryItem item) => _inventoryComponent.TryAddItem(item);
	public InventoryItem Equip(InventoryItem item)
	{
		var previousItem = _equipmentComponent.Equip(item);
		_statsComponent.EquipItem(item.Item, item.GetEquipmentSlot);
		return previousItem;
	} 

	public SpriteFrames GetSpriteFrames()
	{
		return _sprite.SpriteFrames;
	}

	public InventoryItem Unequip(EquipmentSlot slot)
	{
		var item = _equipmentComponent.Unequip(slot);
		_statsComponent.Unequip(slot);
		return item;
	} 

	public override void _Ready()
	{
		var nodes = GetTree().GetNodesInGroup("Level");

		if (nodes.Count > 0)
		{
			_level = nodes[0] as TestLevel;
		}
		_gridlevel = _level.GetGridLevel();
		_groundLayer = _level.GetGroundLayer();
		WorldItemSpawner = GetTree().GetFirstNodeInGroup("world_item_spawner") as WorldItemSpawner;

		_selectionComponent = GetCompOrNull<SelectionComponent>();
		if (_selectionComponent == null) GD.PushError("Character missing Selectable component");

		_inventoryComponent  = GetCompOrNull<InventoryComponent>();
		if (_inventoryComponent == null) GD.PushError("Character missing InventoryComponent");

		_equipmentComponent = GetCompOrNull<EquipmentComponent>();
		if (_equipmentComponent == null) GD.PushError("Character missing EquipmentComponent");

		_statsComponent = GetCompOrNull<StatsComponent>();
		if (_statsComponent == null) GD.PushError("Character missing StatsComponent");

		_sprite     = GetNodeOrNull<AnimatedSprite2D>("CharacterSprite");
		if (_sprite == null) GD.PushError("CharacterSprite node not found");

		var area = _selectionComponent?.GetNodeOrNull<Area2D>("SelectionArea");
		if (area != null)
			area.InputEvent += OnClickAreaInput;

		_inventoryComponent?.SetInventory(Data.Inventory);
		if (_inventoryComponent != null) _inventoryComponent.InventoryChanged += OnInventoryChanged;

		_equipmentComponent.SetEquipment(Data.Equipment);
		if (_equipmentComponent != null) _equipmentComponent.EquipmentChanged += OnEquipmentChanged;

		if (_statsComponent != null) _statsComponent.StatsChanged += OnStatsChanged;
		if (_sprite != null)
		{
			_sprite.SpriteFrames = Data.MainSprites;

			if (Data.SelectShader is ShaderMaterial mat)
			{
				var inst = (ShaderMaterial)mat.Duplicate(true);
				_sprite.Material = inst;
				inst.SetShaderParameter("enabled", false);
			}

			_sprite.Play("idle");
		}

		// _cellSize = (Vector2)_gridlevel.Cell
		ScreenSize = GetViewportRect().Size;

		_selectionComponent.OutlineMat = _sprite?.Material as ShaderMaterial;
		_selectionComponent?.SetSelected(false);

		ZIndex = 10;
		ZAsRelative = false;


	}
	public void OnInventoryChanged(Character character)
	{
		InventoryChanged?.Invoke(character);
	}
	private void OnEquipmentChanged(Character character)
	{
		EquipmentChanged?.Invoke(character);
	}
	private void OnStatsChanged(Character character)
	{
		StatsChanged?.Invoke(character);
	}

	public bool TryMoveItem(DragContext drag, ItemDestination destination)
	{
		if (drag == null || drag.Item == null)
			return false;

		return destination switch
		{
			InventoryDestination inv => TryMoveToInventory(drag, inv.Cell),
			EquipmentDestination eq => TryMoveToEquipment(drag, eq.Slot),
			AutoInventoryDestination => TryAutoMoveItemToInventory(drag),
			WorldDestination => TryMoveItemToWorld(drag),
			_ => false
		};
	}
	private bool TryAutoMoveItemToInventory(DragContext drag)
	{
		switch (drag.SourceType)
		{
			case DragSourceType.World:
			{
				var added = _inventoryComponent.TryAddItem(drag.Item);
				if (!added)
					return false;

				drag.WorldItem?.QueueFree();
				return true;
			}

			case DragSourceType.Equipment:
			{
				var unequipped = Unequip(drag.EquipmentSlot);
				if (unequipped == null)
					return false;

				return _inventoryComponent.TryAddItem(unequipped);
			}

			case DragSourceType.Inventory:
				return _inventoryComponent.TryAddItem(drag.Item);
		}

		return false;
	}

	private bool TryMoveToInventory(DragContext drag, Vector2I targetCell)
	{
		var item = drag.Item;
		item.Position = targetCell;

		switch (drag.SourceType)
		{
			case DragSourceType.Inventory:
			{
				if (!_inventoryComponent.CanPlaceItem(item, targetCell))
					return false;

				_inventoryComponent.MoveOrSwap(item);
				return true;
			}

			case DragSourceType.Equipment:
			{
				if (!_inventoryComponent.CanPlaceItem(item, targetCell))
					return false;

				var unequipped = Unequip(drag.EquipmentSlot);
				if (unequipped == null)
					return false;

				unequipped.Position = targetCell;
				AddInventoryItem(unequipped);
				return true;
			}
		}

		return false;
	}
	private bool TryMoveItemToWorld(DragContext drag)
	{
		if (drag.Item?.Item == null || WorldItemSpawner == null)
			return false;

		switch (drag.SourceType)
		{
			case DragSourceType.Inventory:
			{
				var item = _inventoryComponent.GetItem(drag.Item);
				if (item == null)
					return false;

				RemoveFromInventory(item);

				Vector2 dropPos = GlobalPosition + Vector2.Right * 24f;
				WorldItemSpawner.Drop(item.Item, dropPos);
				return true;
			}

			case DragSourceType.Equipment:
			{
				var item = Unequip(drag.EquipmentSlot);
				if (item == null)
					return false;

				Vector2 dropPos = GlobalPosition + Vector2.Right * 24f;
				WorldItemSpawner.Drop(item.Item, dropPos);
				return true;
			}
		}

		return false;
	}

	private bool TryMoveToEquipment(DragContext drag, EquipmentSlot targetSlot)
	{
		var item = drag.Item;

		if (item.Item == null || !item.Item.IsEquipable)
			return false;

		if (item.Item.EquipSlot != targetSlot)
			return false;

		switch (drag.SourceType)
		{
			case DragSourceType.Inventory:
			{
				var inventoryItem = _inventoryComponent.GetItem(item);
				if (inventoryItem == null)
					return false;

				RemoveFromInventory(inventoryItem);

				var previous = _equipmentComponent.Equip(inventoryItem);
				_statsComponent.EquipItem(inventoryItem.Item, targetSlot);

				if (previous != null)
				{
					var addedBack = _inventoryComponent.TryAddItem(previous);
					if (!addedBack)
					{
						// rollback
						var current = Unequip(targetSlot);
						if (current != null)
							AddInventoryItem(current);

						AddInventoryItem(previous);
						AddInventoryItem(inventoryItem);
						return false;
					}
				}

				return true;
			}

			case DragSourceType.Equipment:
			{
				if (drag.EquipmentSlot == targetSlot)
					return true;

				var sourceItem = GetEquiped(drag.EquipmentSlot);
				if (sourceItem == null)
					return false;

				var targetItem = GetEquiped(targetSlot);

				if (targetItem != null && targetItem.Item.EquipSlot != drag.EquipmentSlot)
					return false;

				var removedSource = Unequip(drag.EquipmentSlot);
				if (removedSource == null)
					return false;

				InventoryItem removedTarget = null;
				if (targetItem != null)
					removedTarget = Unequip(targetSlot);

				var previous = _equipmentComponent.Equip(removedSource);
				_statsComponent.EquipItem(removedSource.Item, targetSlot);

				if (removedTarget != null)
				{
					_equipmentComponent.Equip(removedTarget);
					_statsComponent.EquipItem(removedTarget.Item, drag.EquipmentSlot);
				}

				return true;
			}
		}

		return false;
	}


	private void OnClickAreaInput(Node viewport, InputEvent @event, long shapeIdx)
    {
        if (@event is InputEventMouseButton mb &&
            mb.ButtonIndex == MouseButton.Left &&
            mb.Pressed)
        {
            Clicked?.Invoke(this);
        }
    }
	public override void _ExitTree()
	{
		var area = _selectionComponent?.GetNodeOrNull<Area2D>("SelectionArea");
		if (area != null)
			area.InputEvent -= OnClickAreaInput;

		if (_inventoryComponent != null)
			_inventoryComponent.InventoryChanged -= OnInventoryChanged;
	}
}
