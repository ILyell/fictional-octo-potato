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
		foreach (var n in Selected)
		{
			if (n is IComponentHost host)
				host.GetCompOrNull<SelectionComponent>()?.SetSelected(false);
		}
		Selected.Clear();

		SelectionChangedEventHandler?.Invoke(ToGodotArray());
		// EmitSignal(SignalName.SelectionChanged, ToGodotArray());
	}

	public void Select(Node node, bool additive = false)
	{
		if (!additive) Clear();

		if (Selected.Add(node))
		{
			if (node is IComponentHost host)
				host.GetCompOrNull<SelectionComponent>()?.SetSelected(true);

			SelectionChangedEventHandler?.Invoke(ToGodotArray());
		}
	}

	public void Deselect(Node node)
	{
		if (Selected.Remove(node))
		{
			if (node is IComponentHost host)
				host.GetCompOrNull<SelectionComponent>()?.SetSelected(false);

			SelectionChangedEventHandler?.Invoke(ToGodotArray());
		}
	}
	public void Toggle(Node node)
	{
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
        foreach (var n in Selected) arr.Add(n);
        return arr;
    }
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
