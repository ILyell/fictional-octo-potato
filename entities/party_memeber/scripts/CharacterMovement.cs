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
	
    private bool IsSameCell(Vector2 a, Vector2 b)
    {
        return WorldToCell(a) == WorldToCell(b);
    }

	public void SetWorldTarget(Vector2 worldPos)
	{
		_targetCell = WorldToCell(worldPos);
		_currentCell = WorldToCell(Position);

		_pathIndex = 0;
		_path = _gridlevel.GetPath(_currentCell, _targetCell);

		if (_path.Count > 0 && _path[0] == _currentCell)
		{
			_pathIndex = 1;
		}
	}
	private Vector2 CellToWorld(Vector2I cell)
	{
		return _groundLayer.ToGlobal(_groundLayer.MapToLocal(cell));
	}

	private Vector2I WorldToCell(Vector2 world)
	{
		return _groundLayer.LocalToMap(_groundLayer.ToLocal(world));
	}
	public override void _PhysicsProcess(double delta)
	{
		if (_path.Count == 0)
		{
			Velocity = Vector2.Zero;
			MoveAndSlide();
			return;
		}

		if(_pathIndex >= _path.Count)
		{
			_path.Clear();
			_pathIndex = 0;
			Velocity = Vector2.Zero;
			MoveAndSlide();
			return;
		}
		_worldTarget = CellToWorld(_path[_pathIndex]);
		Vector2 toTarget = _worldTarget - Position;
		if (toTarget.Length() <= 2f)
		{
		 	Position = _worldTarget;
			_pathIndex += 1;
			
			if(_pathIndex >= _path.Count)
			{
				_path.Clear();
				_pathIndex = 0;
				Velocity = Vector2.Zero;
				MoveAndSlide();
				return;
			}
			_worldTarget = CellToWorld(_path[_pathIndex]);
			toTarget = _worldTarget - Position;
		}

		Vector2 dir = toTarget.Normalized();
		Velocity = dir * Data.BaseStats.MoveSpeed;
		MoveAndSlide();

	}
}