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
        LogService.Log(LogLevel.Info, "RebuildPartyNodes start", "PartyController");

        foreach (var c in _activeCharacters)
        {
            if (c == null) continue;

            LogService.Log(LogLevel.Debug, $"Despawning existing character node: {c.Name}", "PartyController");
            c.Clicked -= OnCharacterClicked;
            c.QueueFree();
        }

        _activeCharacters.Clear();
        LogService.Log(LogLevel.Debug, "Cleared active character list", "PartyController");

        if (PartyData == null)
        {
            LogService.Log(LogLevel.Warning, "RebuildPartyNodes aborted because PartyData is null", "PartyController");
            return;
        }

        if (PartyData.PartyMembers == null)
        {
            LogService.Log(LogLevel.Warning, "RebuildPartyNodes aborted because PartyData.PartyMembers is null", "PartyController");
            return;
        }

        int spawnedCount = 0;
        int skippedCount = 0;

        foreach (var member in PartyData.PartyMembers)
        {
            if (member == null)
            {
                skippedCount++;
                LogService.Log(LogLevel.Warning, "Skipped null PartyMember during rebuild", "PartyController");
                continue;
            }

            if (member.CharacterScene == null)
            {
                skippedCount++;
                LogService.Log(LogLevel.Warning, $"Skipped PartyMember with null CharacterScene: {member}", "PartyController");
                continue;
            }

            var character = member.CharacterScene.Instantiate<Character>();
            if (character == null)
            {
                skippedCount++;
                LogService.Log(LogLevel.Error, $"Failed to instantiate Character from CharacterScene for member: {member}", "PartyController");
                continue;
            }

            character.Data = member;
            character.Clicked += OnCharacterClicked;
            character.Position = new Vector2
            {
                X = 250,
                Y = 200
            };

            AddChild(character);
            _activeCharacters.Add(character);
            spawnedCount++;

            LogService.Log(
                LogLevel.Info,
                $"Spawned party character: node={character.Name}, position={character.Position}",
                "PartyController");
        }

        LogService.Log(
            LogLevel.Info,
            $"RebuildPartyNodes complete. spawned={spawnedCount}, skipped={skippedCount}, active={_activeCharacters.Count}",
            "PartyController");

        PartyNodesChangedEventHandler?.Invoke(_activeCharacters);
        LogService.Log(LogLevel.Debug, "PartyNodesChangedEventHandler invoked", "PartyController");
    }

    public override void _Ready()
    {
        LogService.Log(LogLevel.Info, $"PartyController _Ready start: {Name}", "PartyController");

        if (Player == null)
        {
            LogService.Log(LogLevel.Warning, "PartyController Player export is null", "PartyController");
        }
        else
        {
            LogService.Log(LogLevel.Debug, $"Resolved Player export: {Player.Name}", "PartyController");
        }

        if (PartyData == null)
        {
            LogService.Log(LogLevel.Warning, "PartyController PartyData export is null", "PartyController");
        }
        else
        {
            LogService.Log(LogLevel.Debug, "Resolved PartyData export", "PartyController");
        }

        _selectionController = GetNodeOrNull<SelectionController>("/root/world/SelectionController");
        if (_selectionController == null)
        {
            LogService.Log(LogLevel.Warning, "SelectionController not found at /root/world/SelectionController", "PartyController");
        }
        else
        {
            LogService.Log(LogLevel.Debug, $"Resolved SelectionController: {_selectionController.Name}", "PartyController");
        }

        RebuildPartyNodes();

        LogService.Log(LogLevel.Info, $"PartyController _Ready complete: {Name}", "PartyController");
    }

    private void OnCharacterClicked(Character character)
    {
        if (character == null)
        {
            LogService.Log(LogLevel.Warning, "OnCharacterClicked called with null character", "PartyController");
            return;
        }

        if (_selectionController == null)
        {
            LogService.Log(LogLevel.Warning, $"Character click ignored because SelectionController is null: {character.Name}", "PartyController");
            return;
        }

        bool additive = Input.IsKeyPressed(Key.Shift);

        LogService.Log(
            LogLevel.Debug,
            $"Character clicked: {character.Name}, additive={additive}",
            "PartyController");

        _selectionController.Select(character, additive);
    }

    public void MoveSelected(Vector2 worldPos)
    {
        if (_selectionController == null)
        {
            LogService.Log(LogLevel.Warning, $"MoveSelected ignored because SelectionController is null. target={worldPos}", "PartyController");
            return;
        }

        int moved = 0;

        foreach (var node in _selectionController.Selected)
        {
            if (node is Character character)
            {
                character.SetWorldTarget(worldPos);
                moved++;

                LogService.Log(
                    LogLevel.Debug,
                    $"Issued move order to {character.Name} -> {worldPos}",
                    "PartyController");
            }
        }

        LogService.Log(
            LogLevel.Info,
            $"MoveSelected complete. target={worldPos}, charactersMoved={moved}",
            "PartyController");
    }

    public void StartCombat()
    {
        LogService.Log(LogLevel.Info, $"StartCombat called. activeCharacters={_activeCharacters.Count}", "PartyController");

        foreach (var character in _activeCharacters)
        {
            if (character == null)
            {
                LogService.Log(LogLevel.Warning, "Encountered null active character while starting combat", "PartyController");
                continue;
            }

            character.CombatState = true;
            LogService.Log(LogLevel.Debug, $"Set CombatState=true for {character.Name}", "PartyController");
        }
    }

    public void EndCombat()
    {
        LogService.Log(LogLevel.Info, $"EndCombat called. activeCharacters={_activeCharacters.Count}", "PartyController");

        foreach (var character in _activeCharacters)
        {
            if (character == null)
            {
                LogService.Log(LogLevel.Warning, "Encountered null active character while ending combat", "PartyController");
                continue;
            }

            character.CombatState = false;
            LogService.Log(LogLevel.Debug, $"Set CombatState=false for {character.Name}", "PartyController");
        }
    }

    public void InteractSelected(IInteractable target)
    {
        if (target == null)
        {
            LogService.Log(LogLevel.Warning, "InteractSelected called with null target", "PartyController");
            return;
        }

        if (_selectionController == null)
        {
            LogService.Log(LogLevel.Warning, "InteractSelected ignored because SelectionController is null", "PartyController");
            return;
        }

        var actor = PickActor(_selectionController);
        if (actor == null)
        {
            LogService.Log(LogLevel.Warning, "InteractSelected could not find an actor in current selection", "PartyController");
            return;
        }

        LogService.Log(LogLevel.Debug, $"InteractSelected actor={actor.Name}, target={target}", "PartyController");

        if (target.CanInteract(actor))
        {
            LogService.Log(LogLevel.Info, $"Actor {actor.Name} interacting immediately with target {target}", "PartyController");
            target.Interact(actor);
        }
        else
        {
            LogService.Log(LogLevel.Debug, $"Actor {actor.Name} cannot interact yet with target {target}", "PartyController");
            // actor.MoveToAndThenInteract(target);
        }
    }

    private Character PickActor(SelectionController selection)
    {
        if (selection == null)
        {
            LogService.Log(LogLevel.Warning, "PickActor called with null SelectionController", "PartyController");
            return null;
        }

        foreach (var n in selection.Selected)
        {
            if (n is Character c)
            {
                LogService.Log(LogLevel.Debug, $"PickActor selected actor: {c.Name}", "PartyController");
                return c;
            }
        }

        LogService.Log(LogLevel.Debug, "PickActor found no Character in selection", "PartyController");
        return null;
    }

    public bool TrySwapItem(DragContext drag, ItemDestination destination)
    {
        if (drag == null)
        {
            LogService.Log(LogLevel.Warning, "TrySwapItem called with null drag context", "PartyController");
            return false;
        }

        if (drag.Item == null)
        {
            LogService.Log(LogLevel.Warning, "TrySwapItem called with null drag item", "PartyController");
            return false;
        }

        LogService.Log(
            LogLevel.Debug,
            $"TrySwapItem sourceType={drag.SourceType}, item={drag.Item.Item?.Name}, destination={destination?.GetType().Name}",
            "PartyController");

        var result = destination switch
        {
            CharacterDestination dest => TryMoveItemToCharacter(drag, dest.character),
            _ => false
        };

        LogService.Log(
            result ? LogLevel.Debug : LogLevel.Warning,
            result
                ? $"TrySwapItem succeeded for {drag.Item.Item?.Name}"
                : $"TrySwapItem failed for {drag.Item.Item?.Name}",
            "PartyController");

        return result;
    }

    public bool TryMoveItemToCharacter(DragContext context, Character destinationCharacter)
    {
        if (context == null)
        {
            LogService.Log(LogLevel.Warning, "TryMoveItemToCharacter called with null context", "PartyController");
            return false;
        }

        if (context.Item == null)
        {
            LogService.Log(LogLevel.Warning, "TryMoveItemToCharacter called with null item", "PartyController");
            return false;
        }

        if (destinationCharacter == null)
        {
            LogService.Log(LogLevel.Warning, "TryMoveItemToCharacter called with null destinationCharacter", "PartyController");
            return false;
        }

        if (context.SourceType != DragSourceType.Character)
        {
            LogService.Log(LogLevel.Warning, $"TryMoveItemToCharacter rejected source type: {context.SourceType}", "PartyController");
            return false;
        }

        var item = context.Item;

        LogService.Log(
            LogLevel.Debug,
            $"TryMoveItemToCharacter item={item.Item?.Name}, sourceCharacter={context.SourceCharacter?.Name}, destinationCharacter={destinationCharacter.Name}",
            "PartyController");

        var dCharacter = _activeCharacters.FirstOrDefault(c => c == destinationCharacter);
        if (dCharacter == null)
        {
            LogService.Log(LogLevel.Warning, $"Destination character is not in active party: {destinationCharacter.Name}", "PartyController");
            return false;
        }

        var sourceCharacter = _activeCharacters.FirstOrDefault(c => c == context.SourceCharacter);
        if (sourceCharacter == null)
        {
            LogService.Log(LogLevel.Warning, $"Source character is not in active party: {context.SourceCharacter?.Name}", "PartyController");
            return false;
        }

        var itemCopy = sourceCharacter.RemoveFromInventory(item);
        if (itemCopy == null)
        {
            LogService.Log(LogLevel.Warning, $"Failed to remove item from source inventory: {item.Item?.Name}", "PartyController");
            return false;
        }

        LogService.Log(
            LogLevel.Debug,
            $"Removed item {itemCopy.Item?.Name} from {sourceCharacter.Name}, attempting add to {dCharacter.Name}",
            "PartyController");

        if (!dCharacter.TryAddItem(itemCopy))
        {
            LogService.Log(
                LogLevel.Warning,
                $"Failed to add item {itemCopy.Item?.Name} to destination {dCharacter.Name}, attempting rollback to {sourceCharacter.Name}",
                "PartyController");

            var rollback = sourceCharacter.TryAddItem(itemCopy);
            LogService.Log(
                rollback ? LogLevel.Debug : LogLevel.Error,
                rollback
                    ? $"Rollback succeeded for item {itemCopy.Item?.Name} to {sourceCharacter.Name}"
                    : $"Rollback failed for item {itemCopy.Item?.Name} to {sourceCharacter.Name}",
                "PartyController");

            return false;
        }

        LogService.Log(
            LogLevel.Info,
            $"Moved item {itemCopy.Item?.Name} from {sourceCharacter.Name} to {dCharacter.Name}",
            "PartyController");

        return true;
    }

    public override void _ExitTree()
    {
        LogService.Log(LogLevel.Info, $"PartyController _ExitTree start: {Name}", "PartyController");

        foreach (var ch in _activeCharacters)
        {
            if (ch == null) continue;

            ch.Clicked -= OnCharacterClicked;
            LogService.Log(LogLevel.Debug, $"Detached Clicked handler from {ch.Name}", "PartyController");
        }

        LogService.Log(LogLevel.Info, $"PartyController _ExitTree complete: {Name}", "PartyController");
    }
}