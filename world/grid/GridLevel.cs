using Godot;
using System;

public partial class GridLevel : Node2D
{
	[Export] public Vector2I CellSize = new Vector2I(16, 16);

	private AStarGrid2D astarGrid = new AStarGrid2D();
	private Vector2I gridSize;
	
	private void initializeGrid()
	{
		Vector2 viewportSize = GetViewportRect().Size;
		gridSize = (Vector2I)(viewportSize / CellSize);
		astarGrid.Region = new Rect2I(Vector2I.Zero, gridSize);
		astarGrid.CellSize = CellSize;
		astarGrid.Offset = CellSize / 2;
		astarGrid.Update();
	}

	private void drawGrid()
	{
		// Vertical lines
		for (int x = 0; x <= gridSize.X; x++)
		{
			var startPoint = new Vector2(x * CellSize.X, 0);
			var endPoint = new Vector2(x * CellSize.X, gridSize.Y * CellSize.Y);
			DrawLine(startPoint, endPoint, Colors.Black, 1.0f);
		}

		// Horizontal lines
		for (int y = 0; y <= gridSize.Y; y++)
		{
			var startPoint = new Vector2(0, y * CellSize.Y);
			var endPoint = new Vector2(gridSize.X * CellSize.X, y * CellSize.Y);
			DrawLine(startPoint, endPoint, Colors.Black, 1.0f);
		}
	}
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		initializeGrid();
	}

    public override void _Draw()
	{
		drawGrid();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
