using Godot;

public abstract partial class GameComponent : Node
{
    public IComponentHost Host { get; private set;}

    public override void _EnterTree()
    {
        Host = FindHostUpTree();
        if (Host == null)
        {
            LogService.Log(LogLevel.Error, $"{GetType().Name} requires a parent that implements IComponentHost.", "GameComponent");
            return;
        }
        Host.Register(this);
    }

    public override void _ExitTree()
    {
        Host?.Unregister(this);
    }
    
    private IComponentHost FindHostUpTree()
    {
        Node n = GetParent();
        while (n != null)
        {
            if (n is IComponentHost host) return host;
            n = n.GetParent();
        }
        return null;
    }
}