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
	public void AddToInventory(ItemData item) => _inventoryComponent.Add(item);
	public ItemData GetInvItemAtIndex(int index) => _inventoryComponent.GetItemAtIndex(index);
	public void RemoveFromInventory(int index) => _inventoryComponent.RemoveFromSlot(index);
	public ItemData GetEquiped(EquipmentSlot slot) => _equipmentComponent.GetEquiped(slot);
	public bool CanEquip(ItemData item) => _equipmentComponent.CanEquip(item);
	public ItemData Equip(ItemData item)
	{
		var previousItem = _equipmentComponent.Equip(item);
		_statsComponent.EquipItem(item, item.EquipSlot);
		return previousItem;
	} 
	public SpriteFrames GetSpriteFrames()
	{
		return _sprite.SpriteFrames;
	}
	public ItemData Unequip(EquipmentSlot slot)
	{
		var item = _equipmentComponent.Unequip(slot);
		_statsComponent.Unequip(slot);
		return item;
	} 

	public bool MoveOrSwapEquipment(EquipmentSlot from, EquipmentSlot to)
	{
		return _equipmentComponent.MoveOrSwap(from, to);
	}

	public void AddToInventoryAtIndex(ItemData item, int index)
	{
		_inventoryComponent.AddAtIndex(item, index);
	}
	public override void _Ready()
	{
		WorldItemSpawner = GetTree().GetFirstNodeInGroup("world_item_spawner") as WorldItemSpawner;

		_gridlevel = GetNodeOrNull<GridLevel>("/root/world/GridLevel");
		if (_gridlevel == null) GD.PushError("GridLevel not found at /root/world/GridLevel");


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

		_cellSize = (Vector2)_gridlevel.CellSize;
		ScreenSize = GetViewportRect().Size;

		_selectionComponent.OutlineMat = _sprite?.Material as ShaderMaterial;
		_selectionComponent?.SetSelected(false);

		ZIndex = 10;
		ZAsRelative = false;

		_target = GlobalPosition;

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
	public Inventory GetCharacterInventory()
	{
		return _inventoryComponent.Inventory;
	}

	public bool EquipFromInventory(int inventoryIndex)
	{
		if (_inventoryComponent == null || _equipmentComponent == null)
			return false;

		var item = _inventoryComponent.GetItemAtIndex(inventoryIndex);
		if (!_equipmentComponent.CanEquip(item))
			return false;

		var previous = _equipmentComponent.Equip(item);

		_inventoryComponent.RemoveFromSlot(inventoryIndex);

		_statsComponent.EquipItem(item, item.EquipSlot);
		if (previous != null)
			_inventoryComponent.Add(previous);

		return true;
	}

	public void DropFromCharacterInventory(int index)
    {   
        var item = _inventoryComponent.GetItemAtIndex(index);
        var playerGlobalPosition = GlobalPosition;
        Vector2 dir = Vector2.Right;
        var dropDistance = 24f;
        var position = playerGlobalPosition + dir * dropDistance;
        WorldItemSpawner.Drop(item, position);
        _inventoryComponent.RemoveFromSlot(index);
    }

	public void MoveOrSwapInventory(int from, int to)
	{
		_inventoryComponent.Swap(from, to);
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
