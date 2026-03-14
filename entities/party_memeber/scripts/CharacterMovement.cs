using System;
using System.Collections.Generic;
using Godot;
using static Log;
using Godot.Collections;

public partial class Character
{
	public event Action<int> EventOnMovementRemainingChanged;
    private TileMapLayer _baseLayer;
    private GridLevel _gridlevel;
    private Vector2I _targetCell;
    private Vector2I _currentCell;
    private int _pathIndex = 0;
    private List<Vector2I> _path = new();
    private Vector2 _worldTarget;
    public bool CombatState { get; set; } = false;
	public bool IsMyTurn { get; private set;} = true;
	private float _worldMoveSpeed = 100f;
	public int RemainingMoves = 0;
	public void InitiateCombat()
	{
		IsMyTurn = false;
		CombatState = true;
	}
	public void EndCombat()
	{
		IsMyTurn = true;
		CombatState = false;
	}
	public void SetWorldTarget(Vector2 worldPos)
	{
		if (!IsMyTurn && CombatState)
			return;

		if (_gridlevel == null)
		{
			Error($"SetWorldTarget failed because _gridlevel is null. targetWorldPos={worldPos}", "Character");
			return;
		}

		_targetCell = _gridlevel.WorldToCell(worldPos);
		_currentCell = _gridlevel.WorldToCell(GlobalPosition);

		Vector2 targetCenter = _gridlevel.CellToWorld(_targetCell);
		Vector2I roundTrip = _gridlevel.WorldToCell(targetCenter);

		GD.Print($"clicked world={worldPos}");
		GD.Print($"current cell={_currentCell}");
		GD.Print($"target cell={_targetCell}");
		GD.Print($"target center={targetCenter}");
		GD.Print($"roundTrip={roundTrip}");

		_pathIndex = 0;
		_path = _gridlevel.GetPath(_currentCell, _targetCell);

		if (_path == null)
		{
			_path = new List<Vector2I>();
			Warning($"Pathfinding returned null. currentCell={_currentCell}, targetCell={_targetCell}", "Character");
			return;
		}

		if (_path.Count == 0)
		{
			Warning($"No path found. currentCell={_currentCell}, targetCell={_targetCell}", "Character");
			return;
		}

		if (_path[0] == _currentCell)
			_pathIndex = 1;
	}


	public void StartTurn()
	{
		Debug($"Combatant: {Data.Name} is starting turn", "Character");
		IsMyTurn = true;
		RemainingMoves = (int)GetStat(StatType.MoveSpeed) / 5;
		EventOnMovementRemainingChanged?.Invoke(RemainingMoves);
	}


	public void EndTurn()
	{
		Debug($"Combatant: {Data.Name} is ending turn", "Character");
		IsMyTurn = false;
		TurnEnded?.Invoke();
	}
	private Vector2I GetActivePathCell()
	{
		if (CombatState)
			return _path[_pathIndex];

		return _path[Mathf.Min(_pathIndex + 3, _path.Count - 1)];
	}
	
	public override void _PhysicsProcess(double delta)
	{
		if (!IsMyTurn && CombatState)
			return;

		if (_gridlevel == null || Data?.BaseStats == null || _path.Count == 0)
		{
			Velocity = Vector2.Zero;
			MoveAndSlide();
			return;
		}

		if (_pathIndex >= _path.Count)
		{
			_path.Clear();
			_pathIndex = 0;
			Velocity = Vector2.Zero;
			MoveAndSlide();
			return;
		}
		if (CombatState && RemainingMoves <= 0)
		{
			Velocity = Vector2.Zero;
			MoveAndSlide();
			return;
		}
		int targetIndex = CombatState
			? _pathIndex
			: Mathf.Min(_pathIndex + 3, _path.Count - 1);

		_worldTarget = _gridlevel.CellToWorld(_path[targetIndex]);
		Vector2 toTarget = _worldTarget - GlobalPosition;

		if (toTarget.Length() <= 2f)
		{
			var reachedCell = _path[_pathIndex];
			GlobalPosition = _worldTarget;



			if (CombatState)
			{
				RemainingMoves = Mathf.Max(0, RemainingMoves - 1);
				EventOnMovementRemainingChanged?.Invoke(RemainingMoves);
		
				if (RemainingMoves <= 0)
				{
					_path.Clear();
					_pathIndex = 0;
					Velocity = Vector2.Zero;
					MoveAndSlide();
					return;
				}
			}

			_pathIndex++;
		}
        float speed; 
		Vector2 dir = toTarget.Normalized();
		if (!CombatState)
		{
			speed = _worldMoveSpeed;
		}
		else
		{
			speed = Data.BaseStats.MoveSpeed;
		}
		Velocity = dir * speed;
		MoveAndSlide();
	}
}