using System;
using Godot;

public interface IComponentHost
{
    void Register(Node component);
    void Unregister(Node component);
    T GetComp<T>() where T : Node;
    T GetCompOrNull<T>() where T : Node;
    public bool HasComp<T>() where T : Node
    {
        return GetCompOrNull<T>() != null;
    }
}