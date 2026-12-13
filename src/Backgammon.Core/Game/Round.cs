using System.Collections.Generic;
using System.Diagnostics;
using Backgammon.Core.Commands;
using Backgammon.Core.Rules;
using Backgammon.Core.Types;

namespace Backgammon.Core.Game;

// One game of backgammon: the state, the turn, the dice and every command played.
public class Round
{
    private readonly Dice dice;
    private readonly DiceRoll openingRoll;
    private readonly PlayerColor firstPlayer;
    private readonly List<Command> history = new();
    private readonly TurnController turn = new();
    private GameState state;

    public Round(int seed)
    {
        dice = new Dice(seed);

        // Each player throws one die and a tie is thrown again. The first value
        // is White's and the second is Black's.
        DiceRoll roll = dice.Roll();
        while (roll.IsDouble)
        {
            roll = dice.Roll();
        }

        openingRoll = roll;
        firstPlayer = roll.Values[0] > roll.Values[1] ? PlayerColor.White : PlayerColor.Black;

        state = new GameState(firstPlayer);
        BeginTurn(state, turn);
    }

    public GameState State => state;

    public TurnPhase Phase => turn.Phase;

    public IReadOnlyList<Command> History => history;

    public PlayerColor? Winner => RulesEngine.CheckEnd(state);

    public bool CanUndo => turn.Phase == TurnPhase.Move && history[^1] is MoveChecker;

    public bool Execute(Command cmd)
    {
        if (!turn.CanExecute(cmd) || !cmd.Validate(state))
        {
            return false;
        }

        Run(cmd, state, turn);
        history.Add(cmd);
        Debug.Assert(state.CheckInvariants());
        return true;
    }

    public void Undo()
    {
        if (CanUndo)
        {
            history.RemoveAt(history.Count - 1);
            state = Replay();
        }
    }

    // Plays the whole history again from the starting position.
    public GameState Replay()
    {
        var replayed = new GameState(firstPlayer);
        var phases = new TurnController();
        BeginTurn(replayed, phases);

        foreach (Command cmd in history)
        {
            Run(cmd, replayed, phases);
        }
        return replayed;
    }

    // The very first roll is the opening roll.
    public RollDice NextRoll()
    {
        return new RollDice(state.Current, history.Count == 0 ? openingRoll : dice.Roll());
    }

    private static void Run(Command cmd, GameState state, TurnController turn)
    {
        cmd.Execute(state);

        // More moves can follow a move, so the phase only changes after a roll or an end of turn.
        if (cmd is MoveChecker)
        {
            return;
        }

        turn.Advance(state);
        if (turn.Phase == TurnPhase.End)
        {
            turn.Advance(state);
            if (turn.Phase == TurnPhase.Start)
            {
                BeginTurn(state, turn);
            }
        }
    }

    private static void BeginTurn(GameState state, TurnController turn)
    {
        state.Modifiers.CallHook((modifier, s) => modifier.OnTurnStart(s), state);
        turn.Advance(state);    // Start -> Cards
        turn.Advance(state);    // Cards -> Roll, because nobody holds cards yet
    }
}
