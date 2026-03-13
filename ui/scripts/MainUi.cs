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
	private Array<Character> activeCharacters;
	private Character selectedCharacter;
	private int MaxPartySize = 4;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		MouseFilter = MouseFilterEnum.Ignore;
		partyUI.SetPartyController(PartyController);
		partyUI.SetSelectionController(selectionController);
		partyUI.Setup();
		HUD.EventCombatToggled += ToggleCombat;
		HUD.EventEndCharacterTurn += EndCharacterTurn;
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
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
