using Godot;
using System;
using System.Collections.Generic;

public partial class PartyManagmentUi : Control
{
	[Export] public InventoryUi inventoryUi;
    [Export] public PortraitBar portraitBar;
    [Export] public EquipmentUi equipmentUi;
    [Export] public StatUi statUi;
	private Godot.Collections.Array<Character> _partyNodes = new();

	private readonly List<Character> _subscribedCharacters = new();

	private Character _activeCharacter;
    private int _activePartyIndex = 0;
    private bool isOpen = false;
	public override void _Ready()
	{
		var partyController = GetNodeOrNull<PartyController>("/root/world/PartyController");
        if (partyController == null)
        {
            GD.PushError("PartyController not found at /root/world/PartyController");
            return;
        }
        var selectionController = GetNodeOrNull<SelectionController>("/root/world/SelectionController");
        if (selectionController == null)
        {
            GD.PushError("SelectionController not found at /root/world/SelectionController");
            return;
        }
        partyController.PartyNodesChanged += OnPartyNodesChanged;
        selectionController.SelectionChanged += OnSelectionChanged;
        OnPartyNodesChanged(partyController.GetActiveCharacters());
        Close();
	}
    public override void _Input(InputEvent @event)
    {
        if (@event.IsActionPressed("inv"))
		{
			if (isOpen)
			{
				Close();
			}
			else
			{
				Open();
			}
		}
    }

    private void Close()
	{
		GetTree().Paused = false;
		Visible = false;
		isOpen = false;
	}

	private void Open()
	{
		GetTree().Paused = true;
		Visible = true;
		isOpen = true;
	}
	public override void _ExitTree()
    {
        UnbindAllCharacters();
    }
	public void OnPartyNodesChanged(Godot.Collections.Array<Character> partyNodes)
    {
        UnbindAllCharacters();
        _partyNodes = partyNodes ?? new Godot.Collections.Array<Character>();

        foreach (var ch in _partyNodes)
        {
            if (ch == null) continue;

            ch.InventoryChanged += OnCharacterInventoryChanged;
            ch.EquipmentChanged += OnCharacterEquipmentChanged;
            ch.StatsChanged += OnCharacterStatsChanged;
            _subscribedCharacters.Add(ch);
        }

        if (_partyNodes.Count > 0)
            SetActivePartyMember(Mathf.Clamp(_activePartyIndex, 0, _partyNodes.Count - 1));
        else
            _activeCharacter = null;
        for( var i = 0; i < _partyNodes.Count; i++)
        {
            var portait = _partyNodes[i].Data.Portrait;
            if (portait == null) continue;
            portraitBar.SetButtonPortrait(portait, i);
        }
    }

    private void OnSelectionChanged(Godot.Collections.Array<Node> selection)
    {
        if (selection == null || selection.Count == 0)
            return;

        Character bestCharacter = null;
        int bestIndex = int.MaxValue;

        foreach (var node in selection)
        {
            if (node is Character character)
            {
                int partyIndex = _partyNodes.IndexOf(character);
                if (partyIndex >= 0 && partyIndex < bestIndex)
                {
                    bestIndex = partyIndex;
                    bestCharacter = character;
                }
            }
        }

        if (bestCharacter != null)
            SetActivePartyMember(bestCharacter);
    }
	private void UnbindAllCharacters()
    {
        foreach (var ch in _subscribedCharacters)
        {
            if (GodotObject.IsInstanceValid(ch))
                ch.InventoryChanged -= OnCharacterInventoryChanged;
        }

        _subscribedCharacters.Clear();
    }

    public void SetActivePartyMember(int index)
    {
        if (_partyNodes == null || _partyNodes.Count == 0)
            return;

        index = Mathf.Clamp(index, 0, _partyNodes.Count - 1);
        SetActivePartyMember(_partyNodes[index]);
    }
    public void SetActivePartyMember(Character character)
    {
        if (character == null)
            return;

        int index = _partyNodes.IndexOf(character);
        if (index < 0)
            return;

        _activePartyIndex = index;
        _activeCharacter = character;

        inventoryUi.SetActiveCharacter(_activeCharacter);
        equipmentUi.SetActiveCharacter(_activeCharacter);
        statUi.SetActiveCharacter(_activeCharacter);
    }
    public void HandleInventoryToEquipmentDrop(Character character, int inventoryIndex, EquipmentSlot targetSlot)
    {
        if (character == null) return;

        var item = character.GetInvItemAtIndex(inventoryIndex);
        if (item == null || !item.IsEquipable) return;
        if (item.EquipSlot != targetSlot) return;

        var equippedItem = character.GetEquiped(targetSlot);

        character.RemoveFromInventory(inventoryIndex);
        character.Equip(item); // or character.EquipToSlot(item, targetSlot)

        if (equippedItem != null)
            character.AddToInventory(equippedItem);

        inventoryUi.RefreshInventory(character);
        equipmentUi.SetActiveCharacter(character);
    }

    public void HandleEquipmentToInventoryDrop(Character character, int equipmentIndex, int inventoryIndex)
    {
        if (character == null) return;

        var slot = equipmentUi.IndexToSlot(equipmentIndex);
        var item = character.GetEquiped(slot);
        if (item == null) return;

        // var inventory = character.GetCharacterInventory();
        var existing = character.GetInvItemAtIndex(inventoryIndex);

        if (existing != null)
        {
            // Optional: swap inventory item with equipped item only if inventory item can equip into that slot
            if (!existing.IsEquipable || existing.EquipSlot != slot)
                return;

            character.RemoveFromInventory(inventoryIndex);
            character.Unequip(slot);
            character.Equip(existing);
            character.AddToInventory(item);
        }
        else
        {
            character.Unequip(slot);
            character.AddToInventory(item); // if you have this method
        }

        inventoryUi.RefreshInventory(character);
        equipmentUi.SetActiveCharacter(character);
    }
    public void OnCharacterEquipmentChanged(Character character)
    {
        if (_activeCharacter != character) return;
        statUi.Refresh();
    }
	public void OnCharacterInventoryChanged(Character character)
	{
        if (_activeCharacter != character) return;
		inventoryUi.RefreshInventory(character);
	}
    public void OnCharacterStatsChanged(Character character)
    {
        if (_activeCharacter != character) return;
        statUi.Refresh();
    }
	// Called when the node enters the scene tree for the first time.


	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
