using Backgammon.Core.Game;
using Backgammon.Core.Rules;
using Backgammon.Core.Types;

namespace Backgammon.Core.Commands;

public class EndTurn : Command
{
    public EndTurn(PlayerColor player) : base(player)
    {
    }

    // A turn can only end when the dice are used up or no legal move is left.
    public override bool Validate(GameState state)
    {
        return Player == state.Current
            && state.Roll != null
            && RulesEngine.LegalSequences(state).Count == 0;
    }

    public override void Execute(GameState state)
    {
        state.Modifiers.CallHook((modifier, s) => modifier.OnTurnEnd(s), state);
        state.Current = RulesEngine.Opponent(state.Current);
        state.Roll = null;
    }
}
