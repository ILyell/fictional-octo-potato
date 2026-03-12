using System;
using Godot;

public partial class PartySelector : TextureButton
{

    public event Action<PartySlot, DragContext> EventItemDroppedOnPortait;
    [Export] public TextureRect Portrait;
    [Export] public float PressedPortraitOffsetX = -8f;
    public PartySlot Slot { get; set;}
    private Vector2 _portraitBasePosition;

    public override void _Ready()
    {
        if (Portrait != null)
            _portraitBasePosition = Portrait.Position;

        Toggled += OnToggled;
    }

    private void OnToggled(bool pressed)
    {
        if (Portrait == null)
            return;

        Portrait.Position = pressed
            ? _portraitBasePosition + new Vector2(PressedPortraitOffsetX, 0)
            : _portraitBasePosition;
    }

    public void SetButtonPortrait(Texture2D texture)
    {
        Portrait.Texture = texture;
    }

    public override bool _CanDropData(Vector2 atPosition, Variant data)
    {
        if (data.VariantType != Variant.Type.Dictionary)
            return false;

        var dict = data.AsGodotDictionary();
        if (!dict.ContainsKey("drag"))
            return false;

        var drag = dict["drag"].As<DragContext>();
        return drag != null && drag.Item != null;
    }

    public override void _DropData(Vector2 atPosition, Variant data)
    {
        if (data.VariantType != Variant.Type.Dictionary)
            return;

        var dict = data.AsGodotDictionary();
        var drag = dict["drag"].As<DragContext>();
        if (drag == null || drag.Item == null)
            return;

        EventItemDroppedOnPortait.Invoke(Slot, drag);
    }
}