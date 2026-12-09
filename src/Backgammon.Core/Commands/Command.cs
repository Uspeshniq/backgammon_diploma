using Backgammon.Core.Game;
using Backgammon.Core.Types;

namespace Backgammon.Core.Commands;

// One player action. The mouse, the bot and the network all produce commands,
// so the rules are checked in one place.
public abstract class Command
{
    public PlayerColor Player { get; }

    protected Command(PlayerColor player)
    {
        Player = player;
    }

    public abstract bool Validate(GameState state);

    public abstract void Execute(GameState state);
}
