using Godot;

public partial class InvSlotButton : TextureButton
{
    public int Index { get; set; }
    public InventoryUi Ui { get; set; }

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
        if (Ui == null) return;
        if (!Ui.IsButtonActive(this)) return;
        if (!IsInsideTree()) return;

        var vp = GetViewport();
        if (vp == null) return;

        if (e is InputEventMouseButton mb &&
        mb.ButtonIndex == MouseButton.Right &&
        mb.Pressed)
        {
            // Only respond if the mouse is actually over THIS slot
            if (!GetGlobalRect().HasPoint(GetGlobalMousePosition()))
                return;

            if (Ui.SlotHasItem(Index))
            {
                Ui.DropFromPlayer(Index); // better: removes from inv + drops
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
            if (!Ui.SlotHasItem(Index)) return;
            if (mm.Position.DistanceTo(_pressPos) < 6f) return;

            var payload = new Godot.Collections.Dictionary { { "from", Index } };

            Control preview = null;
            var item = Ui.GetItemDataAtIndex(Index);
            if (item?.InvDisplay != null)
            {
                var tex = new TextureRect
                {
                    Texture = item.InvDisplay,
                    CustomMinimumSize = new Vector2(24, 24),
                    StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
                    MouseFilter = MouseFilterEnum.Ignore, // IMPORTANT: don't block hover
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
		if (data.VariantType != Variant.Type.Dictionary) return false;
		var dict = data.AsGodotDictionary();
		if (!dict.ContainsKey("from")) return false;

		int from = (int)dict["from"];
		return from != Index; // valid if not dropping onto itself
	}

	// Optional: You can leave this empty since you handle swap on DragEnd,
	// but implementing it also works and is cleaner.
	public override void _DropData(Vector2 atPosition, Variant data)
	{
		var dict = data.AsGodotDictionary();
		int from = (int)dict["from"];
		int to = Index;
		if (from == to) return;

		Ui?.MoveOrSwap(from, to);
	}
	public override void _Notification(int what)
	{
		if (what == (int)NotificationDragEnd)
		{
			// If the drop was successful (some Control accepted it),
			// _DropData already handled the swap.
			if (IsDragSuccessful())
			{
				_dragging = false;
				return;
			}

			// Only handle "dropped nowhere" here (optional)
			// Ui?.DropItemToWorld(Index);

			_dragging = false;
		}
	}
}