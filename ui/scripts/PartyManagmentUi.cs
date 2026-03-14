using Godot;
using System;
using Godot.Collections;
using System.Linq;


public partial class PartyManagmentUi : Control
{
    public event Action<Character> EventOnCharacterEquipmentChanged;
    public event Action<Character> EventOnCharacterInventoryChanged;
    public event Action<Character> EventOnCharacterStatsChanged;
    public event Action<PartySlot, DragContext> EventOnItemDroppedOnPortrait;
    public event Action<PartySlot> EventOnPartySlotPressed;
	[Export] public InventoryUi inventoryUi;
    [Export] public PortraitBar portraitBar;
    [Export] public EquipmentUi equipmentUi;
    [Export] public StatUi statUi;
    public Character GetActiveCharacter() => _activeCharacter;
	private Character _activeCharacter;

    private bool _isOpen = false;

	public override void _Ready()
	{

	}
    public void Setup(Character activeCharacter)
    {
        _activeCharacter = activeCharacter;
        equipmentUi.EventTryMoveItem += TryMoveItem;
        inventoryUi.EventTryMoveItem += TryMoveItem;
        portraitBar.EventOnPartySlotPressed += OnPartySlotPressed;
        portraitBar.EventOnItemDroppedOnPortrait += OnItemDroppedOnPortrait;
        Close();
    }
    public void TryMoveItem(DragContext dragContext, ItemDestination destination)
    {
        _activeCharacter.TryMoveItem(dragContext, destination);
    }

    public void ToggleVisibilty()
    {
        if (_isOpen)
        {
            Close();
        }
        else
        {
            Open();
        }
    }
    private void Close()
	{
		GetTree().Paused = false;
		Visible = false;
		_isOpen = false;
	}

	private void Open()
	{
		GetTree().Paused = true;
		Visible = true;
		_isOpen = true;
	}

    public void OnItemDroppedOnPortrait(PartySlot slot, DragContext drag)
    {
        EventOnItemDroppedOnPortrait?.Invoke(slot, drag);
    }
    
    public void SetButtonPortaits(Dictionary<PartySlot, Character> party)
    {
        foreach (var kvp in party)
        {
            PartySlot slot = kvp.Key;
            Character ch = kvp.Value;

            var portrait = ch.Data.Portrait;
            if (portrait == null)
                continue;

            portraitBar.SetButtonPortrait(portrait, slot);
        }
    }
    public void SetActivePartyMember(PartySlot slot, Character character)
    {
        _activeCharacter = character;
        portraitBar.SetActiveButton(slot);
        equipmentUi.SetActiveCharacter(_activeCharacter);
        inventoryUi.SetActiveCharacter(_activeCharacter);
        statUi.SetActiveCharacter(_activeCharacter);
    }

    public void OnCharacterEquipmentChanged(Character character)
    {
        if (_activeCharacter != character) return;
        EventOnCharacterEquipmentChanged?.Invoke(character);
        equipmentUi.Refresh();
    }
	public void OnCharacterInventoryChanged(Character character)
	{
        if (_activeCharacter != character) return;
        EventOnCharacterInventoryChanged?.Invoke(character);
		inventoryUi.Refresh();
	}
    public void OnCharacterStatsChanged(Character character)
    {
        if (_activeCharacter != character) return;
        EventOnCharacterStatsChanged?.Invoke(character);
        statUi.Refresh();
    }

    public void OnPartySlotPressed(PartySlot slot)
    {
        EventOnPartySlotPressed?.Invoke(slot);
    }

    public void Refresh()
    {
        equipmentUi.Refresh();
        inventoryUi.Refresh();
        statUi.Refresh();
    }
}
