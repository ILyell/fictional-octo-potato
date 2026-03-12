using Godot;

public partial class DropCatch : Control
{
    [Export] public PartyManagmentUi PartyUi;

    public override void _Ready()
    {
        MouseFilter = Control.MouseFilterEnum.Pass;
        SetAnchorsPreset(LayoutPreset.FullRect);
        OffsetLeft = 0;
        OffsetTop = 0;
        OffsetRight = 0;
        OffsetBottom = 0;
    }

    public override bool _CanDropData(Vector2 atPosition, Variant data)
    {
        if (PartyUi == null || PartyUi.GetActiveCharacter() == null)
            return false;

        if (data.VariantType != Variant.Type.Dictionary)
            return false;

        var dict = data.AsGodotDictionary();
        if (!dict.ContainsKey("drag"))
            return false;

        var drag = dict["drag"].As<DragContext>();
        if (drag == null || drag.Item == null)
            return false;

        return true;
    }

    public override void _DropData(Vector2 atPosition, Variant data)
    {
        if (PartyUi == null)
            return;

        var character = PartyUi.GetActiveCharacter();
        if (character == null)
            return;

        if (data.VariantType != Variant.Type.Dictionary)
            return;

        var dict = data.AsGodotDictionary();
        var drag = dict["drag"].As<DragContext>();
        if (drag == null || drag.Item == null)
            return;

        character.TryMoveItem(drag, new WorldDestination());
    }
}