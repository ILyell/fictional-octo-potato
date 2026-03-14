using Godot;

public partial class DragPreviewLayer : Control
{
    public InventoryItem DraggedItem { get; private set; }
    public Vector2I SlotPx { get; set; } = new Vector2I(38, 38);
    public int PaddingPx { get; set; } = 8;

    public Vector2 MouseLocal { get; private set; }
    public Vector2I HoverCell { get; private set; } = new Vector2I(-1, -1);
    public bool CanPlaceHere { get; private set; }


}