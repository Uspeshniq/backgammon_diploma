using System;
using Backgammon.Core.Types;

namespace Backgammon.Core.Game;

// The score and the current round. Starts a new round until GameMode says the match is over.
public class Match
{
    private readonly int[] score = new int[2];
    private readonly GameMode mode;
    private readonly Random rng;

    public Match(GameMode mode, int seed)
    {
        this.mode = mode;
        rng = new Random(seed);
        StartRound();
    }

    public Round Round { get; private set; } = null!;

    public int Score(PlayerColor color) => score[(int)color];

    public void StartRound()
    {
        Round = new Round(rng.Next());
    }

    public void OnRoundEnd(PlayerColor winner)
    {
        score[(int)winner]++;
        mode.OnRoundEnd(this);
    }

    public bool IsOver() => mode.IsMatchOver(score);
}
