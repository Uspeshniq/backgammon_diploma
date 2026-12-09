using Backgammon.Core.Commands;
using Backgammon.Core.Rules;
using Backgammon.Core.Types;

namespace Backgammon.Core.Game;

// The turn phases: Start -> Cards -> Roll -> Move -> End.
public class TurnController
{
    public TurnPhase Phase { get; private set; } = TurnPhase.Start;

    public bool CanExecute(Command cmd)
    {
        return cmd switch
        {
            RollDice => Phase == TurnPhase.Roll,
            MoveChecker => Phase == TurnPhase.Move,
            EndTurn => Phase == TurnPhase.Move,
            _ => false
        };
    }

    // After End the next turn starts, unless all of a player's checkers are off.
    public void Advance(GameState state)
    {
        Phase = Phase switch
        {
            TurnPhase.Start => TurnPhase.Cards,
            TurnPhase.Cards => TurnPhase.Roll,
            TurnPhase.Roll => TurnPhase.Move,
            TurnPhase.Move => TurnPhase.End,
            _ => RulesEngine.CheckEnd(state) == null ? TurnPhase.Start : TurnPhase.End
        };
    }
}
