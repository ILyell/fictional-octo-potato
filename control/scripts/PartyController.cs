using Godot;
using Godot.Collections;
using System;
using System.Linq;
public enum PartySlot
{
    FirstSlot,
    SecondSlot,
    ThirdSlot,
    ForthSlot
}
public partial class PartyController : Node
{
	[Export] public Vector2 snap = new Vector2(32, 32);
	[Export] public Player Player;
    [Export] public Party PartyData;
    private SelectionController _selectionController;
	private readonly Array<Character> _activeCharacters = new();

    public Array<Character> GetActiveCharacters() => _activeCharacters;
	public event Action<Array<Character>> PartyNodesChangedEventHandler;
   
    public void RebuildPartyNodes()
    {

        // Clear old nodes (you may want a nicer despawn)
        foreach (var c in _activeCharacters)
            c?.QueueFree();

        _activeCharacters.Clear();

        if (PartyData == null) return;

        foreach (var member in PartyData.PartyMembers)
        {
            if (member?.CharacterScene == null) continue;

            var character = member.CharacterScene.Instantiate<Character>();

            character.Data = member; 
            character.Clicked += OnCharacterClicked;
            character.Position = new Vector2
            {
                X = 250,
                Y = 200
            };
            AddChild(character);
            _activeCharacters.Add(character);
        }

        PartyNodesChangedEventHandler?.Invoke(_activeCharacters);
    }
	public override void _Ready()
	{
        _selectionController = GetNodeOrNull<SelectionController>("/root/world/SelectionController");
		RebuildPartyNodes();
	}	
    private void OnCharacterClicked(Character character)
    {
        if (_selectionController == null) return;

        bool additive = Input.IsKeyPressed(Key.Shift);
        _selectionController.Select(character, additive);
    }
	public void MoveSelected(Vector2 worldPos)
	{

		foreach (var node in _selectionController.Selected)
		{
			if (node is Character character)
				character.SetWorldTarget(worldPos);
		}
	}	

	public void InteractSelected(IInteractable target)
    {
        var actor = PickActor(_selectionController); 
        if (actor == null) return;

        if (target.CanInteract(actor))
        {
            target.Interact(actor);
        }
        else
        {
            // actor.MoveToAndThenInteract(target);
        }
    }

    private Character PickActor(SelectionController selection)
    {
        foreach (var n in _selectionController.Selected)
            if (n is Character c) return c;
        return null;
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public bool TrySwapItem(DragContext drag, ItemDestination destination)
	{
		if (drag == null || drag.Item == null)
			return false;

		return destination switch
		{
			CharacterDestination dest => TryMoveItemToCharacter(drag, dest.character),
			_ => false
		};
	}

    public bool TryMoveItemToCharacter(DragContext context, Character destinationCharacter)
    {
        if (context.SourceType != DragSourceType.Character)
            return false;

        var item = context.Item;
        var dCharacter = _activeCharacters.First(c => c == destinationCharacter);
        var sourceCharacter = _activeCharacters.First(c => c == context.SourceCharacter);

        var itemCopy = sourceCharacter.RemoveFromInventory(item);
        if (itemCopy == null)
            return false;

        if (!dCharacter.TryAddItem(itemCopy))
        {
            sourceCharacter.TryAddItem(itemCopy);
            return false;
        }
        return true;
    }
    public override void _ExitTree()
    {
        foreach (var ch in _activeCharacters)
        {
            if (ch == null) continue;
            ch.Clicked -= OnCharacterClicked;
        }
    }

}
