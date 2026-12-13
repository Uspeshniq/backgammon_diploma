using Backgammon.Core.Commands;
using Backgammon.Core.Game;
using Backgammon.Core.Types;

namespace Backgammon.Controllers.Players;

// Where a player's next command comes from.
public abstract class PlayerController
{
    public PlayerColor Color { get; }

    protected PlayerController(PlayerColor color)
    {
        Color = color;
    }

    public abstract Command? RequestCommand(GameState state);
}
