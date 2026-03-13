using Godot;
using System;

public partial class Player : Node
{
    [Export] PartyController PartyController;

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is InputEventMouseButton mb &&
            mb.Pressed && mb.ButtonIndex == MouseButton.Left)
        {
            var mouse = GetViewport().GetMousePosition();
            var clicked = FindSelectableUnderMouse(mouse);
            var additive = Input.IsKeyPressed(Key.Shift);

            LogService.Log(
                LogLevel.Debug,
                $"Left click detected. mouse={mouse}, clicked={clicked?.Name}, additive={additive}",
                "Player");

            var sel = GetNodeOrNull<SelectionController>("/root/world/SelectionController");
            if (sel == null)
            {
                LogService.Log(LogLevel.Warning, "SelectionController not found at /root/world/SelectionManager", "Player");
                return;
            }

            if (clicked != null)
            {
                var target = clicked.Owner ?? clicked;

                LogService.Log(
                    LogLevel.Info,
                    $"Selecting node={target.Name}, additive={additive}",
                    "Player");

                sel.Select(target, additive);
            }
            else
            {
                LogService.Log(LogLevel.Info, "Clearing selection from left click on empty space", "Player");
                sel.Clear();
            }
        }
    }

    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventMouseButton mouseEvent &&
            mouseEvent.ButtonIndex == MouseButton.Right &&
            mouseEvent.Pressed)
        {
            var mouse = GetViewport().GetMousePosition();
            var clicked = FindSelectableUnderMouse(mouse);

            LogService.Log(
                LogLevel.Debug,
                $"Right click detected. mouse={mouse}, clicked={clicked?.Name}",
                "Player");

            if (clicked is IInteractable interactable)
            {
                if (PartyController == null)
                {
                    LogService.Log(LogLevel.Error, "PartyController export is null during interact command", "Player");
                    return;
                }

                LogService.Log(
                    LogLevel.Info,
                    $"Issuing interact command against target={clicked.Name}",
                    "Player");

                PartyController.InteractSelected(interactable);
            }
            else
            {
                Vector2 mouseGlobal = GetViewport().GetCanvasTransform().AffineInverse()
                    * mouseEvent.Position;

                LogService.Log(
                    LogLevel.Info,
                    $"Issuing move command to {mouseGlobal}",
                    "Player");

                IssueMoveCommand(mouseGlobal);
            }
        }
    }

    private void IssueMoveCommand(Vector2 worldPos)
    {
        var party = GetNodeOrNull<PartyController>("/root/world/PartyController");
        if (party == null)
        {
            LogService.Log(
                LogLevel.Error,
                $"IssueMoveCommand failed. PartyController not found at /root/world/PartyController. worldPos={worldPos}",
                "Player");
            return;
        }

        LogService.Log(
            LogLevel.Debug,
            $"Forwarding move command to PartyController. worldPos={worldPos}",
            "Player");

        party.MoveSelected(worldPos);
    }

    private Node FindSelectableUnderMouse(Vector2 screenPosition)
    {
        Vector2 worldPos = GetViewport().GetCanvasTransform().AffineInverse() * screenPosition;
        var space = GetViewport().World2D.DirectSpaceState;

        uint selectableMask = 1u << 3;
        uint interactableMask = 1u << 2;

        var query = new PhysicsPointQueryParameters2D
        {
            Position = worldPos,
            CollideWithAreas = true,
            CollideWithBodies = true,
            CollisionMask = selectableMask | interactableMask,
        };

        var results = space.IntersectPoint(query, maxResults: 16);
        IInteractable bestInteractable = null;

        LogService.Log(
            LogLevel.Debug,
            $"FindSelectableUnderMouse screen={screenPosition}, world={worldPos}, hits={results.Count}",
            "Player");

        foreach (var hit in results)
        {
            var collider = hit["collider"].As<Node>();
            if (collider == null)
            {
                LogService.Log(LogLevel.Warning, "IntersectPoint returned a hit with null collider", "Player");
                continue;
            }

            LogService.Log(
                LogLevel.Debug,
                $"Inspecting collider={collider.Name}, type={collider.GetType().Name}",
                "Player");

            if (collider is Character character)
            {
                LogService.Log(
                    LogLevel.Debug,
                    $"FindSelectableUnderMouse resolved Character directly: {character.Name}",
                    "Player");
                return character;
            }

            if (collider is SelectionArea area)
            {
                var owner = area.Owner as Node;

                LogService.Log(
                    LogLevel.Debug,
                    $"FindSelectableUnderMouse resolved SelectionArea owner: {owner?.Name}",
                    "Player");

                return owner;
            }

            var parentCharacter = collider.GetParentOrNull<Character>();
            if (parentCharacter != null)
            {
                LogService.Log(
                    LogLevel.Debug,
                    $"FindSelectableUnderMouse resolved parent Character: {parentCharacter.Name}",
                    "Player");

                return parentCharacter;
            }

            for (var n = collider; n != null; n = n.GetParent())
            {
                if (n is IInteractable interactable)
                {
                    bestInteractable ??= interactable;

                    LogService.Log(
                        LogLevel.Debug,
                        $"FindSelectableUnderMouse found interactable candidate: {(n as Node)?.Name}",
                        "Player");
                }
            }
        }

        var result = bestInteractable as Node;

        LogService.Log(
            LogLevel.Debug,
            $"FindSelectableUnderMouse returning {result?.Name ?? "null"}",
            "Player");

        return result;
    }

    public override void _Ready()
    {
        LogService.Log(LogLevel.Info, $"Player _Ready start: {Name}", "Player");

        if (PartyController == null)
        {
            LogService.Log(LogLevel.Warning, "PartyController export is null", "Player");
        }
        else
        {
            LogService.Log(LogLevel.Debug, $"Resolved PartyController export: {PartyController.Name}", "Player");
        }

        LogService.Log(LogLevel.Info, $"Player _Ready complete: {Name}", "Player");
    }

    public override void _Process(double delta)
    {
    }
}