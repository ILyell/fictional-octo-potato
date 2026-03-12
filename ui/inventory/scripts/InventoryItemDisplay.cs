using Godot;

public partial class InventoryItemDisplay : Control
{
    [Export] public TextureRect Icon;

    public InventoryItem ItemState { get; private set; }
	public Character activeCharacter;
	public EquipmentSlot GetEquipmentSlot() => ItemState.Item.EquipSlot;
	public bool IsEquipable() => ItemState.Item.IsEquipable;

	private bool _isDragging;
	public override Variant _GetDragData(Vector2 atPosition)
	{
		if (ItemState == null)
			return new Variant();

		var dragRoot = new Control();
		dragRoot.CustomMinimumSize = Vector2.Zero;
		dragRoot.MouseFilter = Control.MouseFilterEnum.Ignore;

		var preview = Duplicate() as Control;
		if (preview != null)
		{
			preview.MouseFilter = Control.MouseFilterEnum.Ignore;
			preview.Modulate = Colors.LightGray;
			preview.Size = Size;
			preview.Position = -preview.Size / 2.0f;
			dragRoot.AddChild(preview);
		}

		SetDragPreview(dragRoot);
		_isDragging = true;

		var drag = new DragContext
		{
			Item = ItemState,
			SourceType = DragSourceType.Inventory,
			InventoryPosition = ItemState.Position,
			SourceCharacter = activeCharacter
		};

		return new Godot.Collections.Dictionary
		{
			{ "drag", drag }
		};
	}

    public override void _Ready()
    {
		MouseFilter = MouseFilterEnum.Stop;
    }

	public void Setup(InventoryItem itemState, Vector2I slotPx)
    {
        ItemState = itemState;

        Size = new Vector2(
            itemState.Width * slotPx.X,
            itemState.Height * slotPx.Y
        );

        CustomMinimumSize = Size;

        if (Icon == null)
            return;

        Icon.Texture = itemState.Item.InvDisplay;
		Icon.SetAnchorsPreset(LayoutPreset.FullRect);
		Icon.OffsetLeft = 0;
		Icon.OffsetTop = 0;
		Icon.OffsetRight = 0;
		Icon.OffsetBottom = 0;
		Icon.StretchMode = TextureRect.StretchModeEnum.Scale;
		Icon.ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize;
        Icon.Position = Vector2.Zero;

        CallDeferred(nameof(ApplyIconRotation));
    }

    private void ApplyIconRotation()
    {
        if (Icon == null || ItemState == null)
            return;

        Icon.PivotOffset = Icon.Size / 2f;
        Icon.RotationDegrees = ItemState.Rotated ? 0f : 0f;
    }
}