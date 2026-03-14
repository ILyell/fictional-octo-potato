using System;

public interface ICombatant
{
    public void StartTurn();
    public void InitiateCombat();
    public void EndTurn();
    event Action TurnEnded;
}