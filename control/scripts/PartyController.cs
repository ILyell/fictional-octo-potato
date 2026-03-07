using Godot;
using Godot.Collections;
using System;

public partial class PartyController : Node
{
	[Export] public Vector2 snap = new Vector2(32, 32);
	[Export] public Player Player;
    [Export] public Party PartyData;
    private SelectionController _selectionController;
	private readonly Array<Character> _activeCharacters = new();

    public Array<Character> GetActiveCharacters() => _activeCharacters;
	[Signal] public delegate void PartyNodesChangedEventHandler(Array<Character> partyNodes);
   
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

            // If your Character node “uses” the PartyMember resource:
            character.Data = member; // or character.Init(member)
            character.Clicked += OnCharacterClicked;
            AddChild(character);
            _activeCharacters.Add(character);
        }

        EmitSignal(SignalName.PartyNodesChanged, _activeCharacters);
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
		var selection = GetNode<SelectionController>("/root/world/SelectionController");

		foreach (var node in selection.Selected)
		{
			if (node is Character character)
				character.SetTargetWorld(worldPos);
		}
	}	

	public void InteractSelected(IInteractable target)
    {
        var selection = GetNode<SelectionController>("/root/world/SelectionManager");
        var actor = PickActor(selection); // leader/first/nearest etc.
        if (actor == null) return;

        if (target.CanInteract(actor))
        {
            target.Interact(actor);
        }
        else
        {
            // Move into range, then interact when arrived
            actor.MoveToAndThenInteract(target);
        }
    }

    private Character PickActor(SelectionController selection)
    {
        // simplest: first selected
        foreach (var n in selection.Selected)
            if (n is Character c) return c;
        return null;
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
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
