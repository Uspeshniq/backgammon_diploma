using Backgammon.Core.Game;
using Backgammon.Core.Types;

namespace Backgammon.Core.Commands;

// Carries the values it rolled, so a replay never has to roll again.
public class RollDice : Command
{
    public DiceRoll Values { get; }

    public RollDice(PlayerColor player, DiceRoll values) : base(player)
    {
        Values = values;
    }

    public override bool Validate(GameState state)
    {
        return Player == state.Current && state.Roll == null;
    }

    public override void Execute(GameState state)
    {
        DiceRoll roll = Values.Copy();
        state.Roll = roll;
        state.Modifiers.CallHook((modifier, _) => modifier.ModifyRoll(roll), state);
    }
}
