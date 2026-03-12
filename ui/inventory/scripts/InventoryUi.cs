using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class InventoryUi : Control
{

    public event Action<DragContext, ItemDestination> EventTryMoveItem;
    [Export] public InventoryBackground Background;
    [Export] public DragPreviewLayer DragPreviewLayer;
    [Export] public Control ItemLayer;
    [Export] public PackedScene InventoryItemScene;
    [Export] public PartyManagmentUi PartyUi;
    [Export] public Vector2I SlotPx = new Vector2I(38, 38);
    [Export] public int PaddingPx = 8;
    private InventoryItem _draggedItem;
    private Vector2I _dragOriginCell;
    private bool _isDragging;
    private Godot.Collections.Dictionary _dragData;
    private Character _activeCharacter;
    private readonly HashSet<InvSlotButton> _activeButtons = new();
    public bool IsButtonActive(InvSlotButton b) => _activeButtons.Contains(b);
    public SlotHostType GetDragSourceType() => SlotHostType.Inventory;
    public Character GetActiveCharacter() => _activeCharacter;

    public override void _Ready()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        Background.MouseFilter = MouseFilterEnum.Stop;
        ItemLayer.MouseFilter = MouseFilterEnum.Ignore;
        DragPreviewLayer.MouseFilter = MouseFilterEnum.Ignore;
        DragPreviewLayer.ZIndex = 10;

        Background.EventTryMoveItem += TryMoveItem;
    }

    private void AddItemControl(InventoryItem itemState)
    {
        var control = InventoryItemScene.Instantiate<InventoryItemDisplay>();
        ItemLayer.AddChild(control);

        control.Setup(itemState, SlotPx);
        control.activeCharacter = _activeCharacter;
        control.Position = new Vector2(
            itemState.Position.X * SlotPx.X,
            itemState.Position.Y * SlotPx.Y
        );
    }
    private Vector2I MouseToCell(Vector2 mousePos)
    {
        Vector2 local = mousePos - new Vector2(PaddingPx, PaddingPx);

        return new Vector2I(
            Mathf.FloorToInt(local.X / SlotPx.X),
            Mathf.FloorToInt(local.Y / SlotPx.Y)
        );
    }

    public void SetActiveCharacter(Character character) {
            _activeCharacter = character;
            Refresh();
    }

    public void TryMoveItem(DragContext dragContext, ItemDestination destination)
    {
        EventTryMoveItem?.Invoke(dragContext, destination);
    }

    public void Refresh()
    {
        if (_activeCharacter == null)
            return;

        var inventory = _activeCharacter.GetCharacterInventory();
        if (inventory == null)
            return;

        foreach (Node child in ItemLayer.GetChildren())
            child.QueueFree();

        Vector2 gridSize = new Vector2(
            inventory.Width * SlotPx.X,
            inventory.Height * SlotPx.Y
        );

        var totalSize = gridSize + new Vector2(PaddingPx * 2, PaddingPx * 2);

        CustomMinimumSize = totalSize;
        Size = totalSize;


        ItemLayer.CustomMinimumSize = gridSize;
        ItemLayer.Size = gridSize;
        ItemLayer.Position = new Vector2(PaddingPx, PaddingPx);

        foreach (var itemState in inventory.Items)
        {
            if (itemState == null || itemState.Item == null)
                continue;

            AddItemControl(itemState);
        }
        DragPreviewLayer.CustomMinimumSize = totalSize;
        DragPreviewLayer.Size = totalSize;
        DragPreviewLayer.SlotPx = SlotPx;
        DragPreviewLayer.PaddingPx = PaddingPx;
        Background.CustomMinimumSize = totalSize;
        Background.Size = totalSize;
        Background.Rows = inventory.Height;
        Background.Columns = inventory.Width;
        Background.SlotPx = SlotPx;
        Background.PaddingPx = PaddingPx;
        Background.QueueRedraw();

    }

}