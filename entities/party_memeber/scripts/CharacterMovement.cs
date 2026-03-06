using Godot;


public partial class Character
{
    private GridLevel _gridlevel;
	private Vector2I _snap;
	private bool _hasTarget = false;
	private Vector2 _target = Vector2.Zero;
	private Vector2I _targetCell;
	private Vector2[] _pathWorld = System.Array.Empty<Vector2>();
	private int _pathIndex = 0;
	private const float WaypointEpsilon = 2f;
	private bool _hasPath = false;
    private Vector2I _lastCell;
    private Vector2 _cellSize;
    public void SetTarget(Vector2 t)
	{	
		_target = t;
		_hasTarget = true;
		RebuildGridLinePath();
		QueueRedraw();
	}

    private void RebuildGridLinePath()
    {
        Vector2I start = WorldToCell(GlobalPosition);

        int dx = Mathf.Sign(_targetCell.X - start.X);
        int dy = Mathf.Sign(_targetCell.Y - start.Y);

        int stepsX = Mathf.Abs(_targetCell.X - start.X);
        int stepsY = Mathf.Abs(_targetCell.Y - start.Y);

        var points = new System.Collections.Generic.List<Vector2>(1 + stepsX + stepsY);

        // start cell center
        points.Add(CellToWorld(start));

        // horizontal leg
        for (int i = 1; i <= stepsX; i++)
            points.Add(CellToWorld(new Vector2I(start.X + i * dx, start.Y)));

        // vertical leg
        for (int i = 1; i <= stepsY; i++)
            points.Add(CellToWorld(new Vector2I(_targetCell.X, start.Y + i * dy)));

        _pathWorld = points.ToArray();
        _pathIndex = Mathf.Min(1, _pathWorld.Length - 1);
        _hasPath = _pathWorld.Length > 0;
    }

	private void ClearPath()
	{
		_hasTarget = false;
		_pathWorld = System.Array.Empty<Vector2>();
		QueueRedraw();
	}

    private Vector2I WorldToCell(Vector2 world)
    {
        return (Vector2I)(world / _cellSize).Floor();
    }

    private Vector2 CellToWorld(Vector2I cell)
    {
        return (Vector2)cell * _cellSize + _cellSize * 0.5f;
    }
	
    private bool IsSameCell(Vector2 a, Vector2 b)
    {
        return WorldToCell(a) == WorldToCell(b);
    }

	public override void _Draw()
	{
		if (!_hasTarget || _pathWorld.Length < 2) return;

		for (int i = 0; i < _pathWorld.Length - 1; i++)
		{
			Vector2 a = ToLocal(_pathWorld[i]);
			Vector2 b = ToLocal(_pathWorld[i + 1]);
			DrawLine(a, b, Colors.Red, 2.0f);
		}
	}

	public void MoveToAndThenInteract(IInteractable target)
	{
		_pendingInteract = target;
		SetTargetWorld(target.GetWorldPosition());
	}

	public void SetTargetWorld(Vector2 worldPos)
	{
        _targetCell = WorldToCell(worldPos);
        _target = CellToWorld(_targetCell);

		_hasTarget = true;

		RebuildGridLinePath();
		QueueRedraw();
	}
	public override void _PhysicsProcess(double delta)
	{
		if (_hasPath && _pathIndex < _pathWorld.Length)
		{
			Vector2 waypoint = _pathWorld[_pathIndex];
			Vector2 toWp = waypoint - GlobalPosition;

			if (toWp.Length() <= WaypointEpsilon)
			{
				_pathIndex++;

				// Reached final waypoint: clear line + stop
				if (_pathIndex >= _pathWorld.Length)
				{
					_hasPath = false;
					_pathWorld = new Vector2[0];
					Velocity = Vector2.Zero;
					QueueRedraw();
				}
			}
			else
			{
				Velocity = toWp.Normalized() * Speed;
			}
		}
		else
		{
			Velocity = Vector2.Zero;
		}
		if (!_hasPath && _pendingInteract != null)
		{
			// reached destination; check range and interact
			if (_pendingInteract.CanInteract(this))
				_pendingInteract.Interact(this);

			_pendingInteract = null;
		}
		MoveAndSlide();

		// Optional: keep the line anchored to the player's current cell as they move
		// (otherwise the line stays as originally built)
        var currentCell = WorldToCell(GlobalPosition);
        if (_hasPath && currentCell != _lastCell)
        {
            _lastCell = currentCell;
            RebuildGridLinePath();
            QueueRedraw();
        }

		// Animation (add braces so the else block behaves as intended)
		if (Velocity == Vector2.Zero)
		{
			if (_sprite.Animation != "idle") _sprite.Play("idle");
		}
		else
		{
			if (_sprite.Animation != "walk") _sprite.Play("walk");
			if (Velocity.X != 0) _sprite.FlipH = Velocity.X < 0;
		}
	}
}