using Godot;
using Godot.Collections;
using System.Collections.Generic;
using System.Linq;
// using System.Linq;
public partial class GridLevel : Node2D
{
    [Export] TileMapLayer GroundLayer { get; set; }
    private Vector2I _cellSize;
    [Export] public Vector2I GridSize = new Vector2I(20, 20);

    public AStarGrid2D AstarGrid = new AStarGrid2D();

    private int HalfWidth => _cellSize.X / 2;
    private int HalfHeight => _cellSize.Y / 2;

    public override void _Ready()
    {
        _cellSize = GroundLayer.TileSet.TileSize;
        InitializeGrid();
        // QueueRedraw();
    }
    public List<Vector2I> GetPath(Vector2I start, Vector2I goal)
    {
        var path = AstarGrid.GetIdPath(start, goal);

        return path.ToList();
    }
    private void InitializeGrid()
    {
        AstarGrid.Region = new Rect2I(Vector2I.Zero, GridSize);
        AstarGrid.CellShape = AStarGrid2D.CellShapeEnum.IsometricRight;
        AstarGrid.CellSize = _cellSize;
        // AstarGrid.Offset = _cellSize / 2;
        AstarGrid.DiagonalMode = AStarGrid2D.DiagonalModeEnum.Always;
        AstarGrid.Update();
    }

    // private Vector2 GetGridCenterOffset()
    // {
    //     // Compute the center of the whole diamond map so we can subtract it.
    //     // These are the centers of the extreme tiles in map space.
    //     Vector2 top = GridToScreenRaw(new Vector2I(0, 0));
    //     Vector2 right = GridToScreenRaw(new Vector2I(GridSize.X - 1, 0));
    //     Vector2 bottom = GridToScreenRaw(new Vector2I(GridSize.X - 1, GridSize.Y - 1));
    //     Vector2 left = GridToScreenRaw(new Vector2I(0, GridSize.Y - 1));

	// 	float minX = Mathf.Min(Mathf.Min(top.X, right.X), Mathf.Min(bottom.X, left.X)) - HalfWidth;
	// 	float maxX = Mathf.Max(Mathf.Max(top.X, right.X), Mathf.Max(bottom.X, left.X)) + HalfWidth;

	// 	float minY = Mathf.Min(Mathf.Min(top.Y, right.Y), Mathf.Min(bottom.Y, left.Y)) - HalfHeight;
	// 	float maxY = Mathf.Max(Mathf.Max(top.Y, right.Y), Mathf.Max(bottom.Y, left.Y)) + HalfHeight;
    //     Vector2 center = new Vector2((minX + maxX) * 0.5f, (minY + maxY) * 0.5f);
    //     return center;
    // }

    // private Vector2 GridToScreenRaw(Vector2I cell)
    // {
    //     float x = (cell.X - cell.Y) * HalfWidth;
    //     float y = (cell.X + cell.Y) * HalfHeight;
    //     return new Vector2(x, y);
    // }

    // private Vector2 GridToScreen(Vector2I cell)
    // {
    //     return GridToScreenRaw(cell) - GetGridCenterOffset();
    // }

    // private void DrawIsoTile(Vector2 center, Color color, float width = 1.0f)
    // {
    //     Vector2 top = new Vector2(center.X, center.Y - HalfHeight);
    //     Vector2 right = new Vector2(center.X + HalfWidth, center.Y);
    //     Vector2 bottom = new Vector2(center.X, center.Y + HalfHeight);
    //     Vector2 left = new Vector2(center.X - HalfWidth, center.Y);

    //     DrawLine(top, right, color, width);
    //     DrawLine(right, bottom, color, width);
    //     DrawLine(bottom, left, color, width);
    //     DrawLine(left, top, color, width);
    // }

    // private void DrawGrid()
    // {
    //     for (int y = 0; y < GridSize.Y; y++)
    //     {
    //         for (int x = 0; x < GridSize.X; x++)
    //         {
    //             Vector2 center = GridToScreen(new Vector2I(x, y));
    //             DrawIsoTile(center, Colors.Black, 1.0f);
    //         }
    //     }
    // }

    // public override void _Draw()
    // {
    //     DrawGrid();

    //     // Optional: show local origin
    //     DrawCircle(Vector2.Zero, 3.0f, Colors.Red);
    // }
}