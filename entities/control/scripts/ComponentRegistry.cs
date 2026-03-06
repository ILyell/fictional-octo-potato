using Godot;
using System;
using System.Collections.Generic;

public sealed class ComponentRegistry
{
    private readonly Dictionary<Type, Node> _components = new();

    public void Register(Node component) => _components[component.GetType()] = component;

    public void Unregister(Node component)
    {
        if (_components.TryGetValue(component.GetType(), out var existing) && existing == component)
            _components.Remove(component.GetType());
    }

    public T Get<T>() where T : Node => (T)_components[typeof(T)];

    public T GetOrNull<T>() where T : Node
        => _components.TryGetValue(typeof(T), out var c) ? (T)c : null;
}