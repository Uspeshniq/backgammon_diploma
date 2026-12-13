namespace Backgammon.Core.Game;

// The match ends when a player reaches the target number of wins.
public class ClassicMode : GameMode
{
    private readonly int targetWins;

    public ClassicMode(int targetWins)
    {
        this.targetWins = targetWins;
    }

    public override bool IsMatchOver(int[] score)
    {
        return score[0] >= targetWins || score[1] >= targetWins;
    }
}
