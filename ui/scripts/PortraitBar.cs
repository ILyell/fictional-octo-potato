using Godot;
using System.Collections.Generic;

public partial class PortraitBar : Control
{
    private PartyManagmentUi _party_ui;

    [Export] public VBoxContainer PortraitContainer;

    private Dictionary<PartySlot, PartySelector> _portraits = new();
    private ButtonGroup _portraitGroup = new ButtonGroup();

    public override void _Ready()
    {
        _party_ui = GetParent<PartyManagmentUi>();
        if (_party_ui == null)
        {
            GD.PrintErr("Party UI not found in PortraitBar");
            return;
        }

        var children = PortraitContainer.GetChildren();

        int i = 0;
        foreach (var child in children)
        {
            if (child is not PartySelector button)
                continue;

            if (i >= System.Enum.GetValues(typeof(PartySlot)).Length)
                break;

            PartySlot slot = (PartySlot)i;

            button.ToggleMode = true;
            button.ButtonGroup = _portraitGroup;
            button.Slot = slot;
            PartySlot capturedSlot = slot;
            button.Pressed += () => SetActivePartyMember(capturedSlot);
            button.EventItemDroppedOnPortait += OnItemDroppedOnPortrait;
            _portraits[slot] = button;

            i++;
        }

    }
    private void OnItemDroppedOnPortrait(PartySlot slot, DragContext drag)
    {
        drag.SourceType = DragSourceType.Character;
        _party_ui.TryDropOnPartyMember(slot, drag);
    }
    public void SetButtonPortrait(Texture2D texture, PartySlot slot)
    {
        if (_portraits.TryGetValue(slot, out var button))
            button.SetButtonPortrait(texture);
    }

    public void SetActiveButton(PartySlot slot)
    {   
        PartySelector button;
        _portraits.TryGetValue(slot,out button);
        button.ButtonPressed = true;
    }
    public void SetActivePartyMember(PartySlot slot)
    {
        _party_ui.SetActivePartyMember(slot);
    }
}