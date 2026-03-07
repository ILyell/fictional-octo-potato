using Godot;

public partial class InvSlotButton : TextureButton
{
    public int Index { get; set; }
    public IItemSlotHost SlotHost { get; set; }

    private bool _pressed;
    private Vector2 _pressPos;
    private bool _dragging;

    public override void _Ready()
    {
        MouseFilter = MouseFilterEnum.Stop;
        GuiInput += OnGuiInput;
    }

    private void OnGuiInput(InputEvent e)
    {
        if (SlotHost == null) return;
        if (!SlotHost.IsButtonActive(this)) return;
        if (!IsInsideTree()) return;

        var vp = GetViewport();
        if (vp == null) return;

        if (e is InputEventMouseButton mb &&
            mb.ButtonIndex == MouseButton.Right &&
            mb.Pressed)
        {
            if (!GetGlobalRect().HasPoint(GetGlobalMousePosition()))
                return;

            if (SlotHost.SlotHasItem(Index))
            {
                SlotHost.DropFromPlayer(Index);
                vp.SetInputAsHandled();
            }
        }

        if (e is InputEventMouseButton mbl && mbl.ButtonIndex == MouseButton.Left)
        {
            _pressed = mbl.Pressed;
            _pressPos = mbl.Position;
            return;
        }

        if (_pressed && e is InputEventMouseMotion mm)
        {
            if (!SlotHost.SlotHasItem(Index)) return;
            if (mm.Position.DistanceTo(_pressPos) < 6f) return;

            var payload = new Godot.Collections.Dictionary
            {
                { "from", Index },
                { "source_type", (int)SlotHost.GetDragSourceType() }
            };

            Control preview = null;
            var item = SlotHost.GetItemDataAtIndex(Index);
            if (item?.InvDisplay != null)
            {
                var tex = new TextureRect
                {
                    Texture = item.InvDisplay,
                    CustomMinimumSize = new Vector2(24, 24),
                    StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
                    MouseFilter = MouseFilterEnum.Ignore,
                    TopLevel = true,
                    ZIndex = 20
                };
                preview = tex;
            }

            _dragging = true;
            ForceDrag(payload, preview);

            _pressed = false;
            AcceptEvent();
        }
    }

    public override bool _CanDropData(Vector2 atPosition, Variant data)
    {
        if (SlotHost == null) return false;
        if (data.VariantType != Variant.Type.Dictionary) return false;

        return SlotHost.CanAcceptDrop(Index, data.AsGodotDictionary());
    }

    public override void _DropData(Vector2 atPosition, Variant data)
    {
        if (SlotHost == null) return;
        SlotHost.HandleDrop(Index, data.AsGodotDictionary());
    }

    public override void _Notification(int what)
    {
        if (what == (int)NotificationDragEnd)
        {
            if (IsDragSuccessful())
            {
                _dragging = false;
                return;
            }

            _dragging = false;
        }
    }
}