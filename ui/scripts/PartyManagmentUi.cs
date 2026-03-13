using Godot;
using System;
using System.Collections.Generic;
using System.Linq;


public partial class PartyManagmentUi : Control
{
	[Export] public InventoryUi inventoryUi;
    [Export] public PortraitBar portraitBar;
    [Export] public EquipmentUi equipmentUi;
    [Export] public StatUi statUi;
	private Dictionary<PartySlot, Character> _party = new();
    public Character GetActiveCharacter() => _activeCharacter;
	private Character _activeCharacter;
    private PartyController _partyController;
    private SelectionController _selectionController;
    private bool _isOpen = false;
    public void SetPartyController(PartyController partyController) => _partyController = partyController;
    public void SetSelectionController(SelectionController selectionController) => _selectionController = selectionController;

	public override void _Ready()
	{

	}
    public void Setup()
    {
        _partyController.PartyNodesChangedEventHandler += OnPartyNodesChanged;
        _selectionController.SelectionChangedEventHandler += OnSelectionChanged;
        
        equipmentUi.EventTryMoveItem += TryMoveItem;
        inventoryUi.EventTryMoveItem += TryMoveItem;
        OnPartyNodesChanged(_partyController.GetActiveCharacters());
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
	public override void _ExitTree()
    {
        UnbindAllCharacters();
    }

    public void OnPartyNodesChanged(Godot.Collections.Array<Character> partyNodes)
    {
        UnbindAllCharacters();
        _party ??= new Dictionary<PartySlot, Character>();
        _party.Clear();

        for (int i = 0; i < partyNodes.Count && i < 4; i++)
        {
            Character ch = partyNodes[i];
            if (ch == null)
                continue;

            PartySlot slot = (PartySlot)i;
            _party[slot] = ch;

            ch.InventoryChanged += OnCharacterInventoryChanged;
            ch.EquipmentChanged += OnCharacterEquipmentChanged;
            ch.StatsChanged += OnCharacterStatsChanged;
        }

        if (_party.Count > 0)
            SetActivePartyMember(PartySlot.FirstSlot);
        else
            _activeCharacter = null;

        foreach (var kvp in _party)
        {
            PartySlot slot = kvp.Key;
            Character ch = kvp.Value;

            var portrait = ch.Data.Portrait;
            if (portrait == null)
                continue;

            portraitBar.SetButtonPortrait(portrait, slot);
        }
    }

    private void OnSelectionChanged(Godot.Collections.Array<Node> selection)
    {
        if (selection == null || selection.Count == 0)
            return;

        foreach (var node in selection)
        {
            if (node is Character character)
            {
                foreach (var kv in _party)
                {
                    if (kv.Value == character)
                    {
                        SetActivePartyMember(kv.Key);
                        break;
                    }
                }
            }
        }
    }

    public bool TryDropOnPartyMember(PartySlot slot, DragContext drag)
    {
        if (!_party.TryGetValue(slot, out var character) || character == null)
            return false;

        return _partyController.TrySwapItem(drag, new CharacterDestination(character));
    }
    
    private void UnbindAllCharacters()
    {
        foreach (var ch in _party.Values)
        {
            if (!GodotObject.IsInstanceValid(ch))
                continue;

            ch.InventoryChanged -= OnCharacterInventoryChanged;
            ch.EquipmentChanged -= OnCharacterEquipmentChanged;
            ch.StatsChanged -= OnCharacterStatsChanged;
        }

        _party.Clear();
    }
    public void SetActivePartyMember(PartySlot slot)
    {
        _activeCharacter = _party[slot];
        portraitBar.SetActiveButton(slot);
        inventoryUi.SetActiveCharacter(_activeCharacter);
        equipmentUi.SetActiveCharacter(_activeCharacter);
        statUi.SetActiveCharacter(_activeCharacter);
    }

    public void OnCharacterEquipmentChanged(Character character)
    {
        if (_activeCharacter != character) return;
        equipmentUi.Refresh();
    }
	public void OnCharacterInventoryChanged(Character character)
	{
        if (_activeCharacter != character) return;
		inventoryUi.Refresh();
	}
    public void OnCharacterStatsChanged(Character character)
    {
        if (_activeCharacter != character) return;
        statUi.Refresh();
    }
}
