namespace Backgammon.Core.Game;

public abstract class GameMode
{
    public abstract bool IsMatchOver(int[] score);

    public virtual void OnRoundEnd(Match match) { }
}
