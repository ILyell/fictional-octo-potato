using Godot;
using System;

public partial class SelectionComponent : GameComponent
{
    [Export] public CanvasItem HighlightTarget;

    public ShaderMaterial OutlineMat { get; set; }

    public override void _Ready()
    {
        LogService.Log(LogLevel.Info, $"SelectionComponent _Ready start: {Name}", "SelectionComponent");

        if (HighlightTarget == null)
        {
            LogService.Log(LogLevel.Warning, "HighlightTarget is null", "SelectionComponent");
        }
        else
        {
            LogService.Log(LogLevel.Debug, $"Resolved HighlightTarget: {HighlightTarget.Name}", "SelectionComponent");
        }

        var area = GetNodeOrNull<Area2D>("SelectionArea");
        var collision = GetNodeOrNull<CollisionShape2D>("SelectionArea/SelectionCollision");

        if (area == null || collision == null)
        {
            LogService.Log(
                LogLevel.Error,
                $"Missing required selection nodes. areaFound={area != null}, collisionFound={collision != null}",
                "SelectionComponent");
            return;
        }

        var rect = new RectangleShape2D();

        if (HighlightTarget is AnimatedSprite2D a)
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
        else if (HighlightTarget != null)
        {
            LogService.Log(
                LogLevel.Debug,
                $"HighlightTarget is not AnimatedSprite2D. type={HighlightTarget.GetType().Name}",
                "SelectionComponent");
        }

        collision.Shape = rect;
        collision.Position = Vector2.Zero;

        LogService.Log(LogLevel.Debug, $"Assigned collision shape with size={rect.Size}", "SelectionComponent");

        area.InputPickable = true;
        area.CollisionLayer = 1u << 3;
        area.CollisionMask = 0;

        LogService.Log(
            LogLevel.Debug,
            $"Configured SelectionArea. InputPickable={area.InputPickable}, CollisionLayer={area.CollisionLayer}, CollisionMask={area.CollisionMask}",
            "SelectionComponent");

        if (HighlightTarget is Node2D target2D)
        {
            var rt = new RemoteTransform2D
            {
                UpdatePosition = true,
                UpdateRotation = true,
                UpdateScale = true
            };

            target2D.AddChild(rt);
            rt.RemotePath = rt.GetPathTo(area);

            LogService.Log(
                LogLevel.Debug,
                $"Attached RemoteTransform2D under {target2D.Name} targeting area path={rt.RemotePath}",
                "SelectionComponent");
        }
        else if (HighlightTarget != null)
        {
            LogService.Log(
                LogLevel.Warning,
                $"HighlightTarget does not inherit Node2D, so RemoteTransform2D was not created. type={HighlightTarget.GetType().Name}",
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