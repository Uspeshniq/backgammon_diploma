using Backgammon.Core.Game;
using Backgammon.Core.Rules;
using Backgammon.Core.Types;

namespace Backgammon.Core.Commands;

public class MoveChecker : Command
{
    public Move Move { get; }

    public MoveChecker(PlayerColor player, Move move) : base(player)
    {
        Move = move;
    }

    public override bool Validate(GameState state)
    {
        return Player == state.Current && RulesEngine.IsLegal(state, Move);
    }

    public override void Execute(GameState state)
    {
        RulesEngine.Apply(state, Move);
    }
}
