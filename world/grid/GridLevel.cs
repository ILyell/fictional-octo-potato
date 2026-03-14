using Godot;
using Godot.Collections;
using System.Collections.Generic;
using System.Linq;

public partial class GridLevel : Node2D
{
    [Export] TileMapLayer GroundLayer { get; set; }
    [Export] TileMapLayer BaseLayer{ get; set; }
    private Vector2I _cellSize;
    [Export] TileSet gridSet;

    // public CameraRig Camera { get; set; }
    public AStarGrid2D AstarGrid = new AStarGrid2D();
    private int HalfWidth => _cellSize.X / 2;
    private int HalfHeight => _cellSize.Y / 2;
    [Export] public TileMapLayer GridOverlayLayer { get; set; }
    [Export] public TileMapLayer GridHighlightLayer { get; set; }
    [Export] public TileMapLayer PathHighlightSource { get; set; }

    [Export] public CameraRig CameraRig { get; set; }
    private Camera2D _camera;
    [Export] public float MaxGridZoomToShow = 2.0f;

    // The tile in the tileset to use for the overlay.
    [Export] public int OverlaySourceId = 0;
    [Export] public Vector2I OverlayAtlasCoords = new Vector2I(0, 1);
    [Export] public int OverlayAlternativeTile = 0;
    [Export] public int HighlightSourceId = 0;
    [Export] public Vector2I HighlightAtlasCoords = new Vector2I(0, 1);
    [Export] public int HighlightAlternativeTile = 0;
    [Export] public int PathHighlightSourceId = 0;
    [Export] public Vector2I PathHighlightAtlasCoords = new Vector2I(0, 2);
    [Export] public int PathHighlightAlternativeTile = 0;
    private HashSet<Vector2I> _currentPathCells = new();
    private readonly HashSet<Vector2I> _visibleOverlayCells = new();    private HashSet<Vector2I> _currentHighlightCells = new();
    public bool CombatState { get; set; } = false;
    public override void _Ready()
    {
        GridHighlightLayer.Modulate = new Color(0.85f, 0.85f, 0.85f, 0.35f);

        LogService.Log(LogLevel.Info, $"GridLevel _Ready start: {Name}", "GridLevel");

        _cellSize = BaseLayer.TileSet.TileSize;
        LogService.Log(
            LogLevel.Debug,
            $"Resolved GroundLayer and TileSize={_cellSize}",
            "GridLevel");
        _camera = CameraRig.Cam;
        InitializeGrid();

        LogService.Log(LogLevel.Info, $"GridLevel _Ready complete: {Name}", "GridLevel");
    }
    
    public List<Vector2I> GetPath(Vector2I start, Vector2I goal)
    {
        if (!AstarGrid.IsInBoundsv(start) || !AstarGrid.IsInBoundsv(goal))
        {
            LogService.Log(
                LogLevel.Warning,
                $"GetPath out of bounds. start={start}, goal={goal}, region={AstarGrid.Region}",
                "GridLevel");

            return new List<Vector2I>();
        }

        return AstarGrid.GetIdPath(start, goal).ToList();
    }

    private void InitializeGrid()
    {
        Rect2I groundRect = GroundLayer.GetUsedRect();

        Vector2I groundTopLeft = groundRect.Position;
        Vector2I groundTopRight = new Vector2I(groundRect.End.X - 1, groundRect.Position.Y);
        Vector2I groundBottomLeft = new Vector2I(groundRect.Position.X, groundRect.End.Y - 1);
        Vector2I groundBottomRight = groundRect.End - Vector2I.One;

        Vector2I[] baseCells =
        {
            WorldToBaseCellFromGroundCell(groundTopLeft),
            WorldToBaseCellFromGroundCell(groundTopRight),
            WorldToBaseCellFromGroundCell(groundBottomLeft),
            WorldToBaseCellFromGroundCell(groundBottomRight)
        };

        int minX = baseCells.Min(c => c.X);
        int maxX = baseCells.Max(c => c.X);
        int minY = baseCells.Min(c => c.Y);
        int maxY = baseCells.Max(c => c.Y);

        AstarGrid.Region = new Rect2I(
            new Vector2I(minX, minY),
            new Vector2I(maxX - minX + 1, maxY - minY + 1)
        );

        AstarGrid.CellShape = AStarGrid2D.CellShapeEnum.IsometricDown;
        AstarGrid.CellSize = _cellSize;
        AstarGrid.DiagonalMode = AStarGrid2D.DiagonalModeEnum.OnlyIfNoObstacles;
        AstarGrid.Update();

        LogService.Log(
            LogLevel.Info,
            $"InitializeGrid complete. groundRect={groundRect}, region={AstarGrid.Region}, cellSize={AstarGrid.CellSize}",
            "GridLevel");
    }

    private Vector2I WorldToBaseCellFromGroundCell(Vector2I groundCell)
    {
        Vector2 world = GroundLayer.ToGlobal(GroundLayer.MapToLocal(groundCell));
        return BaseLayer.LocalToMap(BaseLayer.ToLocal(world));
    }

    public Vector2I WorldToCell(Vector2 world)
    {
        return BaseLayer.LocalToMap(BaseLayer.ToLocal(world));
    }

    public Vector2 CellToWorld(Vector2I cell)
    {
        return BaseLayer.ToGlobal(BaseLayer.MapToLocal(cell));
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

    private Rect2 GetCameraWorldRect()
    {
        Vector2 viewportSize = GetViewportRect().Size;
        Vector2 scaledSize = viewportSize * _camera.Zoom;
        Vector2 topLeft = _camera.GlobalPosition - scaledSize / 2f;

        return new Rect2(topLeft, scaledSize);
    }
    public void ClearGridOverlay()
    {
        foreach (var cell in _visibleOverlayCells)
            GridOverlayLayer.EraseCell(cell);

        _visibleOverlayCells.Clear();
    }
    // public void ShowGrid()
    // {
    //     _drawGrid = true;
    //     QueueRedraw();

    //     LogService.Log(LogLevel.Info, "ShowGrid called. Grid drawing enabled", "GridLevel");
    // }

    // public void HideGrid()
    // {
    //     ClearHighlight();
    // }

    // private Vector2I ScreenToGrid(Vector2 pos)
    // {
    //     float x = pos.X / HalfWidth;
    //     float y = pos.Y / HalfHeight;

    //     int gx = Mathf.FloorToInt((x + y) / 2f);
    //     int gy = Mathf.FloorToInt((y - x) / 2f);

    //     return new Vector2I(gx, gy);
    // }


    public void UpdateMovementHighlight(Vector2 worldPos, int radius)
    {
        Vector2I centerCell = WorldToCell(worldPos);
        HashSet<Vector2I> newCells = GetReachableCells(centerCell, radius);

        foreach (var cell in _currentHighlightCells)
        {
            if (!newCells.Contains(cell))
                GridHighlightLayer.EraseCell(cell);
        }

        foreach (var cell in newCells)
        {
            if (!_currentHighlightCells.Contains(cell))
            {
                GridHighlightLayer.SetCell(
                    cell,
                    HighlightSourceId,
                    HighlightAtlasCoords,
                    HighlightAlternativeTile
                );
            }
        }

        _currentHighlightCells = newCells;
    }
    public void UpdatePathHighlight(List<Vector2I> pathCells)
    {
        HashSet<Vector2I> newCells = pathCells.ToHashSet();

        foreach (var cell in _currentPathCells)
        {
            if (!newCells.Contains(cell))
                PathHighlightSource.EraseCell(cell);
        }

        foreach (var cell in newCells)
        {
            if (!_currentPathCells.Contains(cell))
            {
                PathHighlightSource.SetCell(
                    cell,
                    PathHighlightSourceId,
                    PathHighlightAtlasCoords,
                    PathHighlightAlternativeTile
                );
            }
        }

        _currentPathCells = newCells;
    }

    public void ClearPathHighlight()
    {
        foreach (var cell in _currentPathCells)
            PathHighlightSource.EraseCell(cell);

        _currentPathCells.Clear();
    }
    public HashSet<Vector2I> GetReachableCells(Vector2I startCell, int maxMoves)
    {
        HashSet<Vector2I> reachable = new();

        for (int y = startCell.Y - maxMoves; y <= startCell.Y + maxMoves; y++)
        {
            for (int x = startCell.X - maxMoves; x <= startCell.X + maxMoves; x++)
            {
                Vector2I cell = new Vector2I(x, y);

                if (!AstarGrid.IsInBoundsv(cell))
                    continue;

                if (AstarGrid.IsPointSolid(cell))
                    continue;

                var path = AstarGrid.GetIdPath(startCell, cell);

                if (path.Count == 0)
                    continue;

                int steps = path.Count - 1;
                if (steps <= maxMoves)
                    reachable.Add(cell);
            }
        }

        return reachable;
    }

    public void UpdateGridOverlay()
    {
        if (_camera == null || GridOverlayLayer == null || BaseLayer == null)
            return;

        // Hide when zoomed too far out.
        if (_camera.Zoom.X < MaxGridZoomToShow || _camera.Zoom.Y < MaxGridZoomToShow)
        {
            ClearGridOverlay();
            GridOverlayLayer.Visible = false;
            return;
        }

        GridOverlayLayer.Visible = true;

        Rect2 visibleWorldRect = GetCameraWorldRect();

        Vector2[] corners =
        {
            visibleWorldRect.Position,
            new Vector2(visibleWorldRect.End.X, visibleWorldRect.Position.Y),
            new Vector2(visibleWorldRect.Position.X, visibleWorldRect.End.Y),
            visibleWorldRect.End
        };

        Vector2I[] cells = corners
            .Select(WorldToCell)
            .ToArray();

        int minX = cells.Min(c => c.X) - 2;
        int maxX = cells.Max(c => c.X) + 2;
        int minY = cells.Min(c => c.Y) - 2;
        int maxY = cells.Max(c => c.Y) + 2;

        HashSet<Vector2I> newVisibleCells = new();

        for (int y = minY; y <= maxY; y++)
        {
            for (int x = minX; x <= maxX; x++)
            {
                Vector2I cell = new Vector2I(x, y);

                if (!AstarGrid.IsInBoundsv(cell))
                    continue;

                newVisibleCells.Add(cell);

                if (!_visibleOverlayCells.Contains(cell))
                {
                    GridOverlayLayer.SetCell(
                        cell,
                        OverlaySourceId,
                        OverlayAtlasCoords,
                        OverlayAlternativeTile
                    );
                }
            }
        }

        foreach (var oldCell in _visibleOverlayCells)
        {
            if (!newVisibleCells.Contains(oldCell))
                GridOverlayLayer.EraseCell(oldCell);
        }

        _visibleOverlayCells.Clear();
        foreach (var cell in newVisibleCells)
            _visibleOverlayCells.Add(cell);
    }
    
    public void ClearMovementHighlight()
    {
        foreach (var cell in _currentHighlightCells)
            GridHighlightLayer.EraseCell(cell);

        _currentHighlightCells.Clear();
    }

    public override void _Process(double delta)
    {
        if (!CombatState)
            return;
        UpdateGridOverlay();
    }

}