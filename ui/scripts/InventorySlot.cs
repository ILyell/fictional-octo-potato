using Godot;
using System;

public partial class InventorySlot : Control
{

    public event Action<DragContext, ItemDestination> EventTryMoveItem;
    [Export] Texture2D NormalTexture;
    [Export] Texture2D HoverTexture;
    [Export] EquipmentSlot Slot;
    private InventoryItem _item;
    private Panel _panel;
    private TextureRect _background;
    private TextureRect _icon;
    public override void _Ready()
    {
        MouseFilter = Control.MouseFilterEnum.Stop;
        CustomMinimumSize = new Vector2(40, 40);

        MouseEntered += OnMouseEntered;
        MouseExited += OnMouseExited;

        _panel = GetNode<Panel>("Panel");
        _icon = GetNode<TextureRect>("Panel/ItemDisplay");
        _background = GetNode<TextureRect>("Panel/Background");
        if (_background != null && NormalTexture != null)
            _background.Texture = NormalTexture;
        
        _background.SetAnchorsPreset(LayoutPreset.FullRect);
        _background.OffsetLeft = 0;
        _background.OffsetTop = 0;
        _background.OffsetRight = 0;
        _background.OffsetBottom = 0;
        _background.MouseFilter = Control.MouseFilterEnum.Ignore;
        
        _icon.SetAnchorsPreset(LayoutPreset.FullRect);
        int padding = 4; 
        _icon.OffsetLeft = padding;
        _icon.OffsetTop = padding;
        _icon.OffsetRight = -padding;
        _icon.OffsetBottom = -padding;
        _icon.MouseFilter = Control.MouseFilterEnum.Ignore;

        _panel.SetAnchorsPreset(LayoutPreset.FullRect);
        _panel.OffsetLeft = 0;
        _panel.OffsetTop = 0;
        _panel.OffsetRight = 0;
        _panel.OffsetBottom = 0;
        _panel.MouseFilter = Control.MouseFilterEnum.Ignore;
    }

    public override Variant _GetDragData(Vector2 atPosition)
    {
        if (_item == null)
            return new Variant();

        var root = new Control();
        root.CustomMinimumSize = new Vector2(40, 40);
        root.MouseFilter = MouseFilterEnum.Ignore;

        var preview = new TextureRect();
        preview.Texture = _item.GetItemDisplay;
        preview.SetAnchorsPreset(LayoutPreset.FullRect);
        preview.OffsetLeft = 4;
        preview.OffsetTop = 4;
        preview.OffsetRight = -4;
        preview.OffsetBottom = -4;
        preview.StretchMode = TextureRect.StretchModeEnum.Scale;
        preview.MouseFilter = MouseFilterEnum.Ignore;
        preview.Modulate = new Color(1, 1, 1, 0.8f);

        root.AddChild(preview);
        preview.Position = -root.CustomMinimumSize / 2f;

        SetDragPreview(root);

        var drag = new DragContext
        {
            Item = _item,
            SourceType = DragSourceType.Equipment,
            EquipmentSlot = Slot
        };

        return new Godot.Collections.Dictionary
        {
            { "drag", drag }
        };
    }

    public void UpdateItem(InventoryItem item)
    {
        _item = item;
        if (item != null)
        {
            _icon.Texture = item.GetItemDisplay;
            return;
        }
        _icon.Texture = null;
    }
    private void OnMouseEntered()
    {
        if (_background != null && HoverTexture != null)
            _background.Texture = HoverTexture;
    }

    private void OnMouseExited()
    {
        if (_background != null && NormalTexture != null)
            _background.Texture = NormalTexture;
    }
    public override bool _CanDropData(Vector2 atPosition, Variant data)
    {
        if (data.VariantType != Variant.Type.Dictionary)
            return false;

        var dict = data.AsGodotDictionary();
        var drag = dict["drag"].As<DragContext>();
        if (drag == null)
            return false;
        if (drag.Item.GetEquipmentSlot != Slot || !drag.Item.IsEquipable)
            return false;

        return true;
    }

    public override void _DropData(Vector2 atPosition, Variant data)
    {
        if (data.VariantType != Variant.Type.Dictionary)
            return;

        var dict = data.AsGodotDictionary();
        var drag = dict["drag"].As<DragContext>();
        if (drag == null)
            return;
        if (drag.Item.GetEquipmentSlot != Slot || !drag.Item.IsEquipable)
            return;

        TryMoveItem(drag, new EquipmentDestination(Slot));
    }

    public void TryMoveItem(DragContext dragContext, ItemDestination destination)
    {
        EventTryMoveItem?.Invoke(dragContext, destination);
    }
}   
