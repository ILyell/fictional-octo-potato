using System.Linq;
using Godot;
using Godot.Collections;



public partial class MainUi : Control
{
	[Export] public InventoryUi inventoryUi;
	private Array<Character> activeCharacters;
	private Character selectedCharacter;
	private int MaxPartySize = 4;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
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
