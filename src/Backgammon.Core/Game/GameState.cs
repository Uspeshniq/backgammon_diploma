using Backgammon.Core.Board;
using Backgammon.Core.Modifiers;
using Backgammon.Core.Types;

namespace Backgammon.Core.Game;

// Everything the rules read and change during a round.
public class GameState
{
    public BoardState Board { get; }
    public PlayerColor Current { get; set; }
    public DiceRoll? Roll { get; set; }
    public ModifierManager Modifiers { get; } = new();

    public GameState(PlayerColor first) : this(new BoardState(), first, null)
    {
    }

    public GameState(BoardState board, PlayerColor current, DiceRoll? roll)
    {
        Board = board;
        Current = current;
        Roll = roll;
    }

    // Each player always has 15 checkers: on the board, on the bar or borne off.
    // The other invariants hold by design: one signed number per point can never
    // mean both colours, and DiceRoll cannot use more dice than it has.
    public bool CheckInvariants()
    {
        foreach (PlayerColor color in new[] { PlayerColor.White, PlayerColor.Black })
        {
            int checkers = Board.BarCount(color) + Board.OffCount(color);
            for (int point = 0; point < BoardState.PointCount; point++)
            {
                checkers += Board.Count(point, color);
            }

            if (checkers != BoardState.CheckersPerPlayer)
            {
                return false;
            }
        }
        return true;
    }
}
