using Godot;

public partial class DragPreviewLayer : Control
{
    public InventoryItem DraggedItem { get; private set; }
    public Vector2I SlotPx { get; set; } = new Vector2I(38, 38);
    public int PaddingPx { get; set; } = 8;

    public Vector2 MouseLocal { get; private set; }
    public Vector2I HoverCell { get; private set; } = new Vector2I(-1, -1);
    public bool CanPlaceHere { get; private set; }

    // public void BeginDrag(InventoryItem item)
    // {
    //     DraggedItem = item;
    //     QueueRedraw();
    // }

    // public void UpdateDrag(Vector2 mouseLocal, Vector2I hoverCell, bool canPlaceHere)
    // {
    //     MouseLocal = mouseLocal;
    //     HoverCell = hoverCell;
    //     CanPlaceHere = canPlaceHere;
    //     QueueRedraw();
    // }

    // public void EndDrag()
    // {
    //     DraggedItem = null;
    //     HoverCell = new Vector2I(-1, -1);
    //     QueueRedraw();
    // }

    // public override void _Draw()
    // {
    //     if (DraggedItem == null || DraggedItem.Item == null)
    //         return;

    //     var previewSize = new Vector2(
    //         DraggedItem.Width * SlotPx.X,
    //         DraggedItem.Height * SlotPx.Y
    //     );

    //     var targetRect = new Rect2(
    //         PaddingPx + HoverCell.X * SlotPx.X,
    //         PaddingPx + HoverCell.Y * SlotPx.Y,
    //         previewSize.X,
    //         previewSize.Y
    //     );

    //     if (HoverCell.X >= 0 && HoverCell.Y >= 0)
    //     {
    //         var fill = CanPlaceHere
    //             ? new Color(0, 1, 0, 0.20f)
    //             : new Color(1, 0, 0, 0.20f);

    //         var outline = CanPlaceHere
    //             ? new Color(0, 1, 0, 0.8f)
    //             : new Color(1, 0, 0, 0.8f);

    //         DrawRect(targetRect, fill, true);
    //         DrawRect(targetRect, outline, false, 2.0f);
    //     }

    //     if (DraggedItem.Item.InvDisplay != null)
    //     {
    //         var iconRect = new Rect2(
    //             MouseLocal - previewSize / 2f,
    //             previewSize
    //         );

    //         DrawTextureRect(
    //             DraggedItem.Item.InvDisplay,
    //             iconRect,
    //             false,
    //             new Color(1, 1, 1, 0.75f)
    //         );
    //     }
    // }
}