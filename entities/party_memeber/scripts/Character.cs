using System;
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
	private SelectionComponent _selectable;
	private InventoryComponent _inventory;
	private AnimatedSprite2D _sprite;

	private IInteractable _pendingInteract;
	
	public event Action<ulong, Inventory> InventoryChanged;
    public event Action<Character> Clicked;
	public void AddToInventory(ItemData item) => _inventory.Add(item);
	public void RemoveFromInventory(int index) => _inventory.RemoveFromSlot(index);
	
	public override void _Ready()
	{
		_gridlevel = GetNodeOrNull<GridLevel>("/root/world/GridLevel");

		_selectable = GetCompOrNull<SelectionComponent>();
		_inventory  = GetCompOrNull<InventoryComponent>();
		_sprite     = GetNodeOrNull<AnimatedSprite2D>("CharacterSprite");

		if (_gridlevel == null) GD.PushError("GridLevel not found at /root/world/GridLevel");
		if (_selectable == null) GD.PushError("Character missing Selectable component");
		if (_inventory == null) GD.PushError("Character missing InventoryComponent");
		if (_sprite == null) GD.PushError("CharacterSprite node not found");
		var area = _selectable?.GetNodeOrNull<Area2D>("SelectionArea");
		if (area != null)
			area.InputEvent += OnClickAreaInput;
		_inventory?.SetInventory(Data.Inventory);
		if (_inventory != null) _inventory.InventoryChanged += OnInventoryChanged;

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

		_selectable.OutlineMat = _sprite?.Material as ShaderMaterial;
		_selectable?.SetSelected(false);

		ZIndex = 10;
		ZAsRelative = false;

		_target = GlobalPosition;
	}
	public void OnInventoryChanged(ulong id, Inventory inventory)
	{
		InventoryChanged?.Invoke(id, inventory);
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
		var area = _selectable?.GetNodeOrNull<Area2D>("SelectionArea");
		if (area != null)
			area.InputEvent -= OnClickAreaInput;

		if (_inventory != null)
			_inventory.InventoryChanged -= OnInventoryChanged;
	}
}
