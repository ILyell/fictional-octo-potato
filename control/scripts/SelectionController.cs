using Godot;
using Godot.Collections;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class SelectionController : Node
{
    public event Action<Godot.Collections.Array<Node>> SelectionChangedEventHandler;

    public readonly HashSet<Node> Selected = new();

    public void Clear()
    {

        LogService.Log(LogLevel.Debug, $"Clearing selection. count={Selected.Count}", "SelectionController");

        foreach (var n in Selected)
        {
            if (n == null)
            {
                LogService.Log(LogLevel.Warning, "Encountered null node while clearing selection", "SelectionController");
                continue;
            }

            if (n is IComponentHost host)
            {
                host.GetCompOrNull<SelectionComponent>()?.SetSelected(false);
                LogService.Log(LogLevel.Debug, $"Deselected node during clear: {n.Name}", "SelectionController");
            }
            else
            {
                LogService.Log(LogLevel.Debug, $"Cleared node without IComponentHost: {n.Name}", "SelectionController");
            }
        }

        Selected.Clear();

        var selection = ToGodotArray();
        SelectionChangedEventHandler?.Invoke(selection);

        LogService.Log(LogLevel.Info, $"Selection cleared. newCount={selection.Count}", "SelectionController");
    }

    public void Select(Node node, bool additive = false)
    {
        if (node == null)
        {
            LogService.Log(LogLevel.Warning, $"Select called with null node. additive={additive}", "SelectionController");
            return;
        }

        LogService.Log(LogLevel.Debug, $"Select called for node={node.Name}, additive={additive}", "SelectionController");

        if (!additive)
            Clear();

        if (Selected.Add(node))
        {
            if (node is IComponentHost host)
            {
                host.GetCompOrNull<SelectionComponent>()?.SetSelected(true);
            }

            var selection = ToGodotArray();
            SelectionChangedEventHandler?.Invoke(selection);

            LogService.Log(LogLevel.Info, $"Selected node: {node.Name}. selectionCount={selection.Count}", "SelectionController");
        }
        else
        {
            LogService.Log(LogLevel.Debug, $"Select ignored because node already selected: {node.Name}", "SelectionController");
        }
    }

    public void Deselect(Node node)
    {
        if (node == null)
        {
            LogService.Log(LogLevel.Warning, "Deselect called with null node", "SelectionController");
            return;
        }

        if (Selected.Remove(node))
        {
            if (node is IComponentHost host)
            {
                host.GetCompOrNull<SelectionComponent>()?.SetSelected(false);
            }

            var selection = ToGodotArray();
            SelectionChangedEventHandler?.Invoke(selection);

            LogService.Log(LogLevel.Info, $"Deselected node: {node.Name}. selectionCount={selection.Count}", "SelectionController");
        }
        else
        {
            LogService.Log(LogLevel.Debug, $"Deselect ignored because node was not selected: {node.Name}", "SelectionController");
        }
    }

    public void Toggle(Node node)
    {
        if (node == null)
        {
            LogService.Log(LogLevel.Warning, "Toggle called with null node", "SelectionController");
            return;
        }

        LogService.Log(LogLevel.Debug, $"Toggle called for node={node.Name}", "SelectionController");

        if (Selected.Contains(node))
        {
            Deselect(node);
        }
        else
        {
            Select(node, true);
        }
    }

    private Godot.Collections.Array<Node> ToGodotArray()
    {
        var arr = new Godot.Collections.Array<Node>();
        foreach (var n in Selected)
            arr.Add(n);

        return arr;
    }

    public override void _Ready()
    {
        LogService.Log(LogLevel.Info, $"SelectionController _Ready: {Name}", "SelectionController");
    }

    public override void _Process(double delta)
    {
    }
}