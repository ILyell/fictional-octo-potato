using Godot;

public partial class InvSlotButton : TextureButton
{
    public int Index { get; set; }
    public IItemSlotHost SlotHost { get; set; }

    public override void _Ready()
    {
        MouseFilter = MouseFilterEnum.Stop;
    }

    public override void _GuiInput(InputEvent @event)
    {
        if (@event is InputEventMouseButton mb && mb.ButtonIndex == MouseButton.Left)
            GD.Print($"InvSlotButton {Index} got left mouse: pressed={mb.Pressed}");

        if (@event is InputEventMouseMotion)
            GD.Print($"InvSlotButton {Index} got mouse motion");
    }
    public override Variant _GetDragData(Vector2 atPosition)
    {
        if (SlotHost == null) return default;
        if (!SlotHost.IsButtonActive(this)) return default;
        if (!SlotHost.SlotHasItem(Index)) return default;

        var payload = new Godot.Collections.Dictionary
        {
            { "from", Index },
            { "source_type", (int)SlotHost.GetDragSourceType() }
        };

        var item = SlotHost.GetItemDataAtIndex(Index);
        if (item?.InvDisplay != null)
        {
            var preview = new TextureRect
            {
                Texture = item.InvDisplay,
                CustomMinimumSize = new Vector2(24, 24),
                StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
                MouseFilter = MouseFilterEnum.Ignore
            };

            SetDragPreview(preview);
        }

        GD.Print("_GetDragData started drag from index ", Index);
        return payload;
    }

    public override bool _CanDropData(Vector2 atPosition, Variant data)
    {
        if (SlotHost == null) return false;
        if (data.VariantType != Variant.Type.Dictionary) return false;

        GD.Print("_CanDropData target index ", Index);
        return SlotHost.CanAcceptDrop(Index, data.AsGodotDictionary());
    }

    public override void _DropData(Vector2 atPosition, Variant data)
    {
        if (SlotHost == null) return;

        GD.Print("_DropData target index ", Index);
        SlotHost.HandleDrop(Index, data.AsGodotDictionary());
    }
}