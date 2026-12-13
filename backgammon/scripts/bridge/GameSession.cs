using System.Collections.Generic;
using System.Linq;
using Backgammon.Controllers.Players;
using Backgammon.Core.Commands;
using Backgammon.Core.Game;
using Backgammon.Core.Rules;
using Backgammon.Core.Types;
using Godot;

namespace Backgammon.Bridge;

// The only class the scenes talk to: methods go in, signals come out.
public partial class GameSession : Node
{
    public const int BarPoint = Move.Bar;
    public const int OffPoint = Move.Off;
    public const int White = (int)PlayerColor.White;
    public const int Black = (int)PlayerColor.Black;

    [Signal]
    public delegate void DiceRolledEventHandler(int[] values);

    [Signal]
    public delegate void CheckerMovedEventHandler(int from, int to, bool hit);

    [Signal]
    public delegate void TurnChangedEventHandler(int player);

    [Signal]
    public delegate void MatchEndedEventHandler(int winner);

    [Signal]
    public delegate void StateChangedEventHandler();

    private Match match = null!;
    private PlayerController[] players = null!;

    private Round CurrentRound => match.Round;
    private GameState State => CurrentRound.State;

    public int CurrentPlayer => (int)State.Current;

    public bool CanRoll => CurrentRound.Phase == TurnPhase.Roll;

    public bool CanUndo => CurrentRound.CanUndo;

    public bool CanEndTurn
    {
        get
        {
            return CurrentRound.Phase == TurnPhase.Move && new EndTurn(State.Current).Validate(State);
        }
    }

    public bool HasDiceLeft => State.Roll != null && State.Roll.Remaining().Count > 0;

    public void StartMatch()
    {
        match = new Match(new ClassicMode(1), System.Random.Shared.Next());
        players = new PlayerController[]
        {
            new LocalController(PlayerColor.White),
            new LocalController(PlayerColor.Black)
        };
        EmitSignal(SignalName.StateChanged);
    }

    public int Count(int point, int color) => State.Board.Count(point, (PlayerColor)color);

    public int BarCount(int color) => State.Board.BarCount((PlayerColor)color);

    public int OffCount(int color) => State.Board.OffCount((PlayerColor)color);

    public int[] GetDice() => State.Roll == null ? new int[0] : State.Roll.Values.ToArray();

    public bool[] GetDiceUsed()
    {
        DiceRoll? roll = State.Roll;
        if (roll == null)
        {
            return new bool[0];
        }
        return Enumerable.Range(0, roll.Values.Count).Select(roll.IsUsed).ToArray();
    }

    // The points a checker on this point can legally move to right now.
    public int[] GetLegalTargets(int from)
    {
        return NextMoves().Where(move => move.From == from).Select(move => move.To).Distinct().ToArray();
    }

    public void RollDice()
    {
        if (CanRoll && Submit(CurrentRound.NextRoll()))
        {
            EmitSignal(SignalName.DiceRolled, GetDice());
            EmitSignal(SignalName.StateChanged);
        }
    }

    public void MoveChecker(int from, int to)
    {
        foreach (Move move in NextMoves())
        {
            if (move.From != from || move.To != to)
            {
                continue;
            }

            bool hit = to != OffPoint && State.Board.Count(to, RulesEngine.Opponent(State.Current)) == 1;

            if (Submit(new MoveChecker(State.Current, move)))
            {
                EmitSignal(SignalName.CheckerMoved, from, to, hit);
                EmitSignal(SignalName.StateChanged);

                // The last checker is off: nothing is left to play, so the round ends now.
                if (CurrentRound.Winner != null)
                {
                    EndTurn();
                }
            }
            return;
        }
    }

    public void UndoMove()
    {
        CurrentRound.Undo();
        EmitSignal(SignalName.StateChanged);
    }

    public void EndTurn()
    {
        if (!Submit(new EndTurn(State.Current)))
        {
            return;
        }

        PlayerColor? winner = CurrentRound.Winner;
        if (winner == null)
        {
            EmitSignal(SignalName.TurnChanged, CurrentPlayer);
        }
        else
        {
            match.OnRoundEnd(winner.Value);
            if (match.IsOver())
            {
                EmitSignal(SignalName.MatchEnded, (int)winner.Value);
            }
            else
            {
                match.StartRound();
            }
        }
        EmitSignal(SignalName.StateChanged);
    }

    private IEnumerable<Move> NextMoves()
    {
        return RulesEngine.LegalSequences(State).Select(sequence => sequence[0]).Distinct();
    }

    // Every action goes the same way: to the player's controller, then to the round.
    private bool Submit(Command cmd)
    {
        PlayerController player = players[CurrentPlayer];
        if (player is LocalController local)
        {
            local.Submit(cmd);
        }

        Command? next = player.RequestCommand(State);
        return next != null && CurrentRound.Execute(next);
    }
}
