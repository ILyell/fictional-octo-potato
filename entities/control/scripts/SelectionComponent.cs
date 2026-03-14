using Godot;
using System;

public partial class SelectionComponent : GameComponent
{
    [Export] public Area2D SelectionArea;
    [Export] public CollisionShape2D SelectionCollision;
    private AnimatedSprite2D _highlightTarget;
    public ShaderMaterial OutlineMat { get; set; }

    public override void _Ready()
    {
   
    }

    public void SetSelectionHighlightTarget(AnimatedSprite2D highlightTarget)
    {
        _highlightTarget = highlightTarget;
    }
    public void Setup()
    {
        LogService.Log(LogLevel.Info, $"SelectionComponent _Ready start: {Name}", "SelectionComponent");

        if (_highlightTarget == null)
        {
            LogService.Log(LogLevel.Warning, "HighlightTarget is null", "SelectionComponent");
        }
        else
        {
            LogService.Log(LogLevel.Debug, $"Resolved HighlightTarget: {_highlightTarget.Name}", "SelectionComponent");
        }

        var rect = new RectangleShape2D();

        if (_highlightTarget is AnimatedSprite2D a)
        {
            if (a.SpriteFrames == null)
            {
                LogService.Log(LogLevel.Warning, "HighlightTarget AnimatedSprite2D has null SpriteFrames", "SelectionComponent");
            }
            else
            {
                var tex = a.SpriteFrames.GetFrameTexture(a.Animation, a.Frame);
                if (tex != null)
                {
                    rect.Size = tex.GetSize() * a.Scale.Abs();

                    LogService.Log(
                        LogLevel.Debug,
                        $"Built selection rectangle from sprite frame. animation={a.Animation}, frame={a.Frame}, size={rect.Size}",
                        "SelectionComponent");
                }
                else
                {
                    LogService.Log(
                        LogLevel.Warning,
                        $"Could not resolve frame texture for animation={a.Animation}, frame={a.Frame}",
                        "SelectionComponent");
                }
            }
        }
        else if (_highlightTarget != null)
        {
            LogService.Log(
                LogLevel.Debug,
                $"HighlightTarget is not AnimatedSprite2D. type={_highlightTarget.GetType().Name}",
                "SelectionComponent");
        }

        SelectionCollision.Shape = rect;
        SelectionCollision.Position = Vector2.Zero;

        LogService.Log(LogLevel.Debug, $"Assigned collision shape with size={rect.Size}", "SelectionComponent");

        SelectionArea.InputPickable = true;
        SelectionArea.CollisionLayer = 1u << 3;
        SelectionArea.CollisionMask = 0;

        LogService.Log(
            LogLevel.Debug,
            $"Configured SelectionArea. InputPickable={SelectionArea.InputPickable}, CollisionLayer={SelectionArea.CollisionLayer}, CollisionMask={SelectionArea.CollisionMask}",
            "SelectionComponent");

        if (_highlightTarget is Node2D target2D)
        {
            var rt = new RemoteTransform2D
            {
                UpdatePosition = true,
                UpdateRotation = true,
                UpdateScale = true
            };

            target2D.AddChild(rt);
            rt.RemotePath = rt.GetPathTo(SelectionArea);

            LogService.Log(
                LogLevel.Debug,
                $"Attached RemoteTransform2D under {target2D.Name} targeting area path={rt.RemotePath}",
                "SelectionComponent");
        }
        else if (_highlightTarget != null)
        {
            LogService.Log(
                LogLevel.Warning,
                $"HighlightTarget does not inherit Node2D, so RemoteTransform2D was not created. type={_highlightTarget.GetType().Name}",
                "SelectionComponent");
        }

        LogService.Log(LogLevel.Info, $"SelectionComponent _Ready complete: {Name}", "SelectionComponent");
    }
    public void SetSelected(bool selected)
    {
        if (OutlineMat == null)
        {
            LogService.Log(
                LogLevel.Debug,
                $"SetSelected called with no OutlineMat. selected={selected}",
                "SelectionComponent");
            return;
        }

        OutlineMat.SetShaderParameter("enabled", selected);

        LogService.Log(
            LogLevel.Debug,
            $"SetSelected applied. selected={selected}",
            "SelectionComponent");
    }

    public override void _Process(double delta)
    {
    }
}