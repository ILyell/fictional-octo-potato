using System;
using System.Collections.Generic;
using Godot;
using Godot.Collections;

public partial class Character
{
    private TestLevel _level;
    private TileMapLayer _groundLayer;
    private GridLevel _gridlevel;
    private Vector2I _targetCell;
    private Vector2I _currentCell;
    private int _pathIndex = 0;
    private List<Vector2I> _path = new();
    private Vector2 _worldTarget;
    public bool CombatState { get; set; } = false;
	public bool IsMyTurn { get; private set;} = true;
    public void SetWorldTarget(Vector2 worldPos)
    {

		if (!IsMyTurn && CombatState)
			return;
			
        if (_gridlevel == null)
        {
            LogService.Log(LogLevel.Error, $"SetWorldTarget failed because _gridlevel is null. targetWorldPos={worldPos}", "Character");
            return;
        }

        _targetCell = _gridlevel.WorldToCell(worldPos);
        _currentCell = _gridlevel.WorldToCell(Position);

        LogService.Log(
            LogLevel.Info,
            $"SetWorldTarget called. character={Name}, worldPos={worldPos}, currentCell={_currentCell}, targetCell={_targetCell}",
            "Character");

        _pathIndex = 0;
        _path = _gridlevel.GetPath(_currentCell, _targetCell);

        if (_path == null)
        {
            _path = new List<Vector2I>();

            LogService.Log(
                LogLevel.Warning,
                $"Pathfinding returned null. currentCell={_currentCell}, targetCell={_targetCell}",
                "Character");

            return;
        }

        if (_path.Count == 0)
        {
            LogService.Log(
                LogLevel.Warning,
                $"No path found. currentCell={_currentCell}, targetCell={_targetCell}",
                "Character");

            return;
        }

        if (_path.Count > 0 && _path[0] == _currentCell)
        {
            _pathIndex = 1;
        }

        LogService.Log(
            LogLevel.Info,
            $"Path computed. pathCount={_path.Count}, startIndex={_pathIndex}, nextCell={(_pathIndex < _path.Count ? _path[_pathIndex].ToString() : "none")}",
            "Character");
    }

	public void StartTurn()
	{
		IsMyTurn = true;
	}

	public void EndTurn()
	{
		IsMyTurn = false;
	}
	public override void _PhysicsProcess(double delta)
	{
		if (!IsMyTurn && CombatState)
			return;

		if (_gridlevel == null)
		{
			Velocity = Vector2.Zero;
			MoveAndSlide();
			return;
		}

		if (Data?.BaseStats == null)
		{
			LogService.Log(LogLevel.Error, "Movement aborted because Data or BaseStats is null", "Character");
			Velocity = Vector2.Zero;
			MoveAndSlide();
			return;
		}

		if (_path.Count == 0)
		{
			Velocity = Vector2.Zero;
			MoveAndSlide();
			return;
		}

		if (_pathIndex >= _path.Count)
		{
			LogService.Log(LogLevel.Debug, $"Movement complete. character={Name}, finalPosition={Position}", "Character");

			_path.Clear();
			_pathIndex = 0;
			Velocity = Vector2.Zero;
			MoveAndSlide();
			return;
		}

		_worldTarget = _gridlevel.CellToWorld(_path[_pathIndex]);
		Vector2 toTarget = _worldTarget - Position;

		if (toTarget.Length() <= 2f)
		{
			var reachedCell = _path[_pathIndex];

			Position = _worldTarget;
			_pathIndex += 1;

			LogService.Log(LogLevel.Debug, $"Reached path cell {reachedCell}. nextPathIndex={_pathIndex}", "Character");

			if (_pathIndex >= _path.Count)
			{
				LogService.Log(LogLevel.Info, $"Arrived at destination. character={Name}, targetCell={reachedCell}, worldPosition={Position}", "Character");

				_path.Clear();
				_pathIndex = 0;
				Velocity = Vector2.Zero;
				MoveAndSlide();
				return;
			}

			_worldTarget = _gridlevel.CellToWorld(_path[_pathIndex]);
			toTarget = _worldTarget - Position;
		}

		Vector2 dir = toTarget.Normalized();
		Velocity = dir * Data.BaseStats.MoveSpeed;
		MoveAndSlide();
	}
}