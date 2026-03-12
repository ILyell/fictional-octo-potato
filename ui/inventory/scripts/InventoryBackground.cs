using System;
using Godot;

public partial class InventoryBackground : Control
{
    public event Action<DragContext, ItemDestination> EventTryMoveItem;
    // public event Action<
    [Export] public InventoryUi Ui;
    [Export] public Vector2 SlotPx = new Vector2(48, 48);
    [Export] public int PaddingPx = 4;
    [Export] public int Columns = 10;
    [Export] public int Rows = 6;

    private InventoryItem _draggedItem;
    private Vector2I _hoverCell = new(-1, -1);
    private bool _canPlaceHere = false;
    private bool _isDragHovering = false;
    private bool _isRotated = false;
    private bool _dragRotationInitialized = false;
    public override bool _CanDropData(Vector2 atPosition, Variant data)
    {
        _isDragHovering = false;
        _draggedItem = null;
        _hoverCell = new Vector2I(-1, -1);
        _canPlaceHere = false;

        if (data.VariantType != Variant.Type.Dictionary)
        {
            QueueRedraw();
            return false;
        }

        var dict = data.AsGodotDictionary();

        if (!dict.ContainsKey("drag"))
        {
            QueueRedraw();
            return false;
        }

        var drag = dict["drag"].As<DragContext>();
        if (drag == null)
        {
            QueueRedraw();
            return false;
        }

        _draggedItem = drag.Item;

        if (!_dragRotationInitialized)
        {
            _isRotated = _draggedItem.Rotated;
            _dragRotationInitialized = true;
        }

        var pivotCell = MouseToGridCell(atPosition);
        _hoverCell = GetTopLeftFromPivotCell(pivotCell, _draggedItem, _isRotated);
        _canPlaceHere = IsInsideGrid(pivotCell) && CanPlaceItemAt(_draggedItem, _hoverCell, _isRotated);
        _isDragHovering = true;

        QueueRedraw();
        return _canPlaceHere;
    }

    public override void _DropData(Vector2 atPosition, Variant data)
    {
        if (data.VariantType != Variant.Type.Dictionary)
            return;

        var dict = data.AsGodotDictionary();
        var drag = dict["drag"].As<DragContext>();
        if (drag == null)
            return;

        var pivotCell = MouseToGridCell(atPosition);
        var cell = GetTopLeftFromPivotCell(pivotCell, drag.Item, _isRotated);
        if (!IsInsideGrid(cell) || !CanPlaceItemAt(drag.Item, cell, _isRotated))
            return;

        drag.Item.Rotated = _isRotated;

        TryMoveItem(drag, new InventoryDestination(cell));

        _isDragHovering = false;
        _draggedItem = null;
        _hoverCell = new Vector2I(-1, -1);
        _canPlaceHere = false;
        QueueRedraw();
    }

    public override void _Notification(int what)
    {
        if (what == NotificationDragEnd)
        {
            _isDragHovering = false;
            _draggedItem = null;
            _hoverCell = new Vector2I(-1, -1);
            _canPlaceHere = false;
            _dragRotationInitialized = false;
            QueueRedraw();
        }
    }
    public override void _Draw()
    {
        for (int y = 0; y < Rows; y++)
        {
            for (int x = 0; x < Columns; x++)
            {
                var rect = new Rect2(
                    PaddingPx + x * SlotPx.X,
                    PaddingPx + y * SlotPx.Y,
                    SlotPx.X,
                    SlotPx.Y
                );

                DrawRect(rect, new Color(1, 1, 1, 0.08f), true);
                DrawRect(rect, Colors.Black, false, 1.0f);
            }
        }

        if (!_isDragHovering || _draggedItem == null)
            return;

        int drawWidth = _isRotated
            ? _draggedItem.Item.GridHeight
            : _draggedItem.Item.GridWidth;

        int drawHeight = _isRotated
            ? _draggedItem.Item.GridWidth
            : _draggedItem.Item.GridHeight;

        if (!IsFullyInsideGrid(_draggedItem, _hoverCell, _isRotated))
            return;

        var targetRect = new Rect2(
            PaddingPx + _hoverCell.X * SlotPx.X,
            PaddingPx + _hoverCell.Y * SlotPx.Y,
            drawWidth * SlotPx.X,
            drawHeight * SlotPx.Y
        );
        var fill = _canPlaceHere
            ? new Color(0, 1, 0, 0.20f)
            : new Color(1, 0, 0, 0.20f);

        var outline = _canPlaceHere
            ? new Color(0, 1, 0, 0.8f)
            : new Color(1, 0, 0, 0.8f);

        DrawRect(targetRect, fill, true);
        DrawRect(targetRect, outline, false, 2.0f);

        if (_draggedItem.Item?.InvDisplay != null)
        {
            DrawTextureRect(
                _draggedItem.Item.InvDisplay,
                targetRect,
                false,
                new Color(1, 1, 1, 0.75f)
            );
        }
    }
    private bool IsFullyInsideGrid(InventoryItem item, Vector2I cell, bool rotated)
    {
        int width = rotated ? item.Item.GridHeight : item.Item.GridWidth;
        int height = rotated ? item.Item.GridWidth : item.Item.GridHeight;

        return cell.X >= 0
            && cell.Y >= 0
            && cell.X + width <= Columns
            && cell.Y + height <= Rows;
    }
    private Vector2I GetTopLeftFromPivotCell(Vector2I pivotCell, InventoryItem item, bool rotated)
    {
        int width = rotated ? item.Item.GridHeight : item.Item.GridWidth;
        int height = rotated ? item.Item.GridWidth : item.Item.GridHeight;

        int pivotOffsetX = width / 2;
        int pivotOffsetY = height / 2;

        return new Vector2I(
            pivotCell.X - pivotOffsetX,
            pivotCell.Y - pivotOffsetY
        );
    }
    private Vector2I MouseToGridCell(Vector2 localMouse)
    {
        var raw = localMouse - new Vector2(PaddingPx, PaddingPx);

        int cellX = Mathf.FloorToInt(raw.X / SlotPx.X);
        int cellY = Mathf.FloorToInt(raw.Y / SlotPx.Y);

        return new Vector2I(cellX, cellY);
    }

    private bool IsInsideGrid(Vector2I cell)
    {
        return cell.X >= 0 && cell.Y >= 0 && cell.X < Columns && cell.Y < Rows;
    }

    private bool CanPlaceItemAt(InventoryItem item, Vector2I cell, bool rotated)
    {
        int width = rotated ? item.Item.GridHeight : item.Item.GridWidth;
        int height = rotated ? item.Item.GridWidth : item.Item.GridHeight;

        if (cell.X < 0 || cell.Y < 0)
            return false;

        if (cell.X + width > Columns || cell.Y + height > Rows)
            return false;

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (IsOccupied(cell.X + x, cell.Y + y))
                    return false;
            }
        }

        return true;
    }

    private bool IsOccupied(int x, int y)
    {
        // Your inventory occupancy lookup here.
        return false;
    }

    private void TryMoveItem(DragContext drag, ItemDestination destination)
    {
        EventTryMoveItem?.Invoke(drag, destination);
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (!_isDragHovering || _draggedItem == null)
            return;

        if (@event is InputEventKey key && key.Pressed && !key.Echo)
        {
            if (key.Keycode == Key.R)
            {
                _isRotated = !_isRotated;

                Vector2 localMouse = GetLocalMousePosition();
                Vector2I pivotCell = MouseToGridCell(localMouse);
                _hoverCell = GetTopLeftFromPivotCell(pivotCell, _draggedItem, _isRotated);
                _canPlaceHere = IsInsideGrid(pivotCell) && CanPlaceItemAt(_draggedItem, _hoverCell, _isRotated);

                QueueRedraw();
                GetViewport().SetInputAsHandled();
            }
        }
    }
}