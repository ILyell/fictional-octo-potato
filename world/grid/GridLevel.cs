using Godot;
using Godot.Collections;
using System.Collections.Generic;
using System.Linq;

public partial class GridLevel : Node2D
{
    [Export] TileMapLayer GroundLayer { get; set; }

    private Vector2I _cellSize;

    [Export] public Vector2I GridSize = new Vector2I(20, 20);

    public CameraRig Camera { get; set; }
    public AStarGrid2D AstarGrid = new AStarGrid2D();

    private int HalfWidth => _cellSize.X / 2;
    private int HalfHeight => _cellSize.Y / 2;
    private bool _drawGrid = false;

    public override void _Ready()
    {
        LogService.Log(LogLevel.Info, $"GridLevel _Ready start: {Name}", "GridLevel");

        if (GroundLayer == null)
        {
            LogService.Log(LogLevel.Error, "GroundLayer is null", "GridLevel");
            return;
        }

        if (GroundLayer.TileSet == null)
        {
            LogService.Log(LogLevel.Error, "GroundLayer.TileSet is null", "GridLevel");
            return;
        }

        _cellSize = GroundLayer.TileSet.TileSize;

        LogService.Log(
            LogLevel.Debug,
            $"Resolved GroundLayer and TileSize={_cellSize}",
            "GridLevel");

        InitializeGrid();

        LogService.Log(LogLevel.Info, $"GridLevel _Ready complete: {Name}", "GridLevel");
    }

    public List<Vector2I> GetPath(Vector2I start, Vector2I goal)
    {
        LogService.Log(
            LogLevel.Debug,
            $"GetPath start={start}, goal={goal}",
            "GridLevel");

        var path = AstarGrid.GetIdPath(start, goal);
        var result = path.ToList();

        LogService.Log(
            result.Count > 0 ? LogLevel.Debug : LogLevel.Warning,
            $"GetPath resultCount={result.Count}, start={start}, goal={goal}",
            "GridLevel");

        return result;
    }

    private void InitializeGrid()
    {
        AstarGrid.Region = new Rect2I(Vector2I.Zero, GridSize);
        AstarGrid.CellShape = AStarGrid2D.CellShapeEnum.IsometricRight;
        AstarGrid.CellSize = _cellSize;
        AstarGrid.DiagonalMode = AStarGrid2D.DiagonalModeEnum.Always;
        AstarGrid.Update();

        LogService.Log(
            LogLevel.Info,
            $"InitializeGrid complete. region={AstarGrid.Region}, cellSize={AstarGrid.CellSize}, cellShape={AstarGrid.CellShape}, diagonalMode={AstarGrid.DiagonalMode}",
            "GridLevel");
    }

    public Vector2 CellToWorld(Vector2I cell)
    {
        if (GroundLayer == null)
        {
            LogService.Log(LogLevel.Error, $"CellToWorld failed because GroundLayer is null. cell={cell}", "GridLevel");
            return Vector2.Zero;
        }

        return GroundLayer.ToGlobal(GroundLayer.MapToLocal(cell));
    }

    public Vector2I WorldToCell(Vector2 world)
    {
        if (GroundLayer == null)
        {
            LogService.Log(LogLevel.Error, $"WorldToCell failed because GroundLayer is null. world={world}", "GridLevel");
            return Vector2I.Zero;
        }

        return GroundLayer.LocalToMap(GroundLayer.ToLocal(world));
    }

    public bool IsSameCell(Vector2 a, Vector2 b)
    {
        var same = WorldToCell(a) == WorldToCell(b);

        LogService.Log(
            LogLevel.Debug,
            $"IsSameCell a={a}, b={b}, result={same}",
            "GridLevel");

        return same;
    }

    public void SetupCamera()
    {
        if (Camera == null)
        {
            LogService.Log(LogLevel.Warning, "SetupCamera skipped because Camera is null", "GridLevel");
            return;
        }

        if (Camera.Cam == null)
        {
            LogService.Log(LogLevel.Warning, "SetupCamera skipped because Camera.Cam is null", "GridLevel");
            return;
        }

        Vector2 cameraCenter = Camera.Cam.GlobalPosition;
        Vector2 viewportSize = GetViewportRect().Size * Camera.Cam.Zoom;

        Rect2 visibleRect = new Rect2(
            cameraCenter - viewportSize / 2,
            viewportSize
        );

        Vector2I minCell = ScreenToGrid(visibleRect.Position);
        Vector2I maxCell = ScreenToGrid(visibleRect.End);

        minCell -= new Vector2I(2, 2);
        maxCell += new Vector2I(2, 2);

        _drawGrid = true;

        LogService.Log(
            LogLevel.Debug,
            $"SetupCamera complete. cameraCenter={cameraCenter}, viewportSize={viewportSize}, minCell={minCell}, maxCell={maxCell}, drawGrid={_drawGrid}",
            "GridLevel");
    }

    public void ShowGrid()
    {
        _drawGrid = true;
        QueueRedraw();

        LogService.Log(LogLevel.Info, "ShowGrid called. Grid drawing enabled", "GridLevel");
    }

    public void HideGrid()
    {
        _drawGrid = false;
        QueueRedraw();

        LogService.Log(LogLevel.Info, "HideGrid called. Grid drawing disabled", "GridLevel");
    }

    private Vector2I ScreenToGrid(Vector2 pos)
    {
        float x = pos.X / HalfWidth;
        float y = pos.Y / HalfHeight;

        int gx = Mathf.FloorToInt((x + y) / 2f);
        int gy = Mathf.FloorToInt((y - x) / 2f);

        return new Vector2I(gx, gy);
    }

    private void DrawIsoTile(Vector2 center, Color color, float width = 1.0f)
    {
        Vector2 top = new Vector2(center.X, center.Y - HalfHeight);
        Vector2 right = new Vector2(center.X + HalfWidth, center.Y);
        Vector2 bottom = new Vector2(center.X, center.Y + HalfHeight);
        Vector2 left = new Vector2(center.X - HalfWidth, center.Y);

        DrawLine(top, right, color, width);
        DrawLine(right, bottom, color, width);
        DrawLine(bottom, left, color, width);
        DrawLine(left, top, color, width);
    }

    private void DrawGrid()
    {
        Camera2D camera = GetViewport().GetCamera2D();
        if (camera == null)
        {
            LogService.Log(LogLevel.Debug, "DrawGrid skipped because no active Camera2D was found", "GridLevel");
            return;
        }

        Vector2 viewportSize = GetViewportRect().Size * camera.Zoom;
        Vector2 cameraCenter = camera.GlobalPosition;

        Rect2 visibleWorldRect = new Rect2(
            cameraCenter - viewportSize / 2f,
            viewportSize
        );

        Vector2 worldTopLeft = visibleWorldRect.Position;
        Vector2 worldTopRight = new Vector2(visibleWorldRect.End.X, visibleWorldRect.Position.Y);
        Vector2 worldBottomRight = visibleWorldRect.End;
        Vector2 worldBottomLeft = new Vector2(visibleWorldRect.Position.X, visibleWorldRect.End.Y);

        Vector2I c1 = WorldToCell(worldTopLeft);
        Vector2I c2 = WorldToCell(worldTopRight);
        Vector2I c3 = WorldToCell(worldBottomRight);
        Vector2I c4 = WorldToCell(worldBottomLeft);

        int minX = Mathf.Min(Mathf.Min(c1.X, c2.X), Mathf.Min(c3.X, c4.X)) - 2;
        int maxX = Mathf.Max(Mathf.Max(c1.X, c2.X), Mathf.Max(c3.X, c4.X)) + 2;
        int minY = Mathf.Min(Mathf.Min(c1.Y, c2.Y), Mathf.Min(c3.Y, c4.Y)) - 2;
        int maxY = Mathf.Max(Mathf.Max(c1.Y, c2.Y), Mathf.Max(c3.Y, c4.Y)) + 2;

        for (int y = minY; y <= maxY; y++)
        {
            for (int x = minX; x <= maxX; x++)
            {
                Vector2 worldCenter = CellToWorld(new Vector2I(x, y));
                Vector2 localCenter = ToLocal(worldCenter);
                DrawIsoTile(localCenter, Colors.Black, 1.0f);
            }
        }
    }

    public override void _Draw()
    {
        if (!_drawGrid)
            return;

        DrawGrid();
        DrawCircle(Vector2.Zero, 3.0f, Colors.Red);
    }
}