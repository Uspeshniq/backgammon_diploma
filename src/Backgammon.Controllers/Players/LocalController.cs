using Backgammon.Core.Commands;
using Backgammon.Core.Game;
using Backgammon.Core.Types;

namespace Backgammon.Controllers.Players;

// A person at this computer. The mouse hands in a command and it waits here.
public class LocalController : PlayerController
{
    private Command? pending;

    public LocalController(PlayerColor color) : base(color)
    {
    }

    public void Submit(Command cmd) => pending = cmd;

    public override Command? RequestCommand(GameState state)
    {
        Command? cmd = pending;
        pending = null;
        return cmd;
    }
}
