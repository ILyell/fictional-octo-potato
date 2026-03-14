using System.Linq;
using Godot;
using Godot.Collections;



public partial class MainUi : Control
{
    [Export] public PartyController PartyController;
	[Export] public PartyManagmentUi partyUI;
	[Export] public Hud HUD;
	[Export] public CombatController combatController;
	[Export] public SelectionController selectionController;
    [Export] public PartyController partyController;

	private Array<Character> activeCharacters;
	private Dictionary<PartySlot, Character> _party = new();
    public Character GetActiveCharacter() => _activeCharacter;
	private Character _activeCharacter;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		MouseFilter = MouseFilterEnum.Ignore;
		HUD.EventCombatToggled += ToggleCombat;
		HUD.EventEndCharacterTurn += EndCharacterTurn;
		partyController.PartyNodesChangedEventHandler += OnPartyNodesChanged;
		_party = partyController.GetActiveCharacters();
		SetActivePartyMember(PartySlot.FirstSlot);
		partyUI.Setup(_activeCharacter);
		partyUI.SetButtonPortaits(_party);
		partyUI.SetActivePartyMember(PartySlot.FirstSlot, _activeCharacter);
		partyUI.EventOnPartySlotPressed += SetActivePartyMember;
		partyUI.EventOnItemDroppedOnPortrait += OnItemDroppedOnPortrait;
		partyUI.EventOnPartySlotPressed += OnPartySlotPressed;
        selectionController.SelectionChangedEventHandler += OnSelectionChanged;
	}
	public void OnPartySlotPressed(PartySlot slot)
	{
		SetActivePartyMember(slot);
	}
	public void OnItemDroppedOnPortrait(PartySlot slot, DragContext drag)
	{
		partyController.TryMoveItemToCharacter(drag, _party[slot]);
	}
    public void SetActivePartyMember(PartySlot slot)
    {
		if (_activeCharacter != null)
		{
			_activeCharacter.InventoryChanged -= partyUI.OnCharacterInventoryChanged;
			_activeCharacter.EquipmentChanged -= partyUI.OnCharacterEquipmentChanged;
			_activeCharacter.StatsChanged -= partyUI.OnCharacterStatsChanged;
		}

        _activeCharacter = _party[slot];
		partyUI.SetActivePartyMember(slot, _activeCharacter);
		_activeCharacter.InventoryChanged += partyUI.OnCharacterInventoryChanged;
		_activeCharacter.EquipmentChanged += partyUI.OnCharacterEquipmentChanged;
		_activeCharacter.StatsChanged += partyUI.OnCharacterStatsChanged;

		partyUI.Refresh();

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

	public override void _Input(InputEvent @event)
    {
        if (@event.IsActionPressed("inv"))
		{
			partyUI.ToggleVisibilty();
		}
    }

	public void EndCharacterTurn(bool turn)
	{
		combatController.EndCurrentTurn();
	}
	public void ToggleCombat(bool toggle)
	{
		combatController.ToggleCombat(toggle);
	}
	public void UpdateCharacters(Array<Character> character)
	{
		activeCharacters = character;
		UpdateCharacterInventories();
	}

	public void UpdateCharacterInventories()
	{
		foreach (var c in activeCharacters)
		{
			// inventoryUi.UpdateCharacterInventory(c.InventoryComponent);
		}
	}
	public void AddCharacter(Character character)
	{
		if (activeCharacters.Count > 4) return;
		var c = activeCharacters.FirstOrDefault(c => c.Name == character.Name);
		if (c is not null) return;
		activeCharacters.Add(character);
		UpdateCharacterInventories();
	}
	public void RemoveCharacter(Character character)
	{
		if (activeCharacters.Count == 0) return;
		activeCharacters.Remove(character);
		UpdateCharacterInventories();
	}

	private void UnbindAllCharacters()
    {
        foreach (var ch in _party.Values)
        {
            if (!GodotObject.IsInstanceValid(ch))
                continue;

            ch.InventoryChanged -= partyUI.OnCharacterInventoryChanged;
            ch.EquipmentChanged -= partyUI.OnCharacterEquipmentChanged;
            ch.StatsChanged -= partyUI.OnCharacterStatsChanged;
        }

        _party.Clear();
    }

	public void OnPartyNodesChanged(Dictionary<PartySlot, Character> partyNodes)
    {
        UnbindAllCharacters();
        _party ??= new Dictionary<PartySlot, Character>();
        _party.Clear();
		_party = partyNodes;
        if (_party.Count > 0)
            SetActivePartyMember(PartySlot.FirstSlot);
        else
            _activeCharacter = null;

		partyUI.SetButtonPortaits(_party);

    }
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public override void _ExitTree()
    {
        UnbindAllCharacters();
    }

}
