using System.Collections.Generic;
using System.Linq;
using Backgammon.Core.Board;
using Backgammon.Core.Game;
using Backgammon.Core.Types;

namespace Backgammon.Core.Rules;

// The rules of backgammon. Has no state: every answer comes from the GameState it is given.
public static class RulesEngine
{
    public static PlayerColor Opponent(PlayerColor color)
    {
        return color == PlayerColor.White ? PlayerColor.Black : PlayerColor.White;
    }

    // Every way the current player can legally play the dice that are left.
    public static List<List<Move>> LegalSequences(GameState state)
    {
        var found = new List<List<Move>>();
        if (state.Roll == null)
        {
            return found;
        }

        Search(state.Board, state.Current, state.Roll.Remaining(), new List<Move>(), found);
        if (found.Count == 0)
        {
            return found;
        }

        // A player must use as many dice as they can...
        int longest = found.Max(sequence => sequence.Count);
        found.RemoveAll(sequence => sequence.Count < longest);

        // ...and if only one die can be played, it must be the higher one.
        if (longest == 1)
        {
            int highest = found.Max(sequence => sequence[0].Die);
            found.RemoveAll(sequence => sequence[0].Die != highest);
        }

        state.Modifiers.CallHook((modifier, _) => modifier.FilterMoves(found), state);
        return found;
    }

    public static bool IsLegal(GameState state, Move move)
    {
        return LegalSequences(state).Any(sequence => sequence[0] == move);
    }

    public static void Apply(GameState state, Move move)
    {
        bool hit = IsHit(state.Board, state.Current, move);
        Step(state.Board, state.Current, move);
        state.Roll!.Use(move.Die);

        if (hit)
        {
            state.Modifiers.CallHook((modifier, _) => modifier.OnHit(move), state);
        }
    }

    // The winner, or null while the round is still going.
    public static PlayerColor? CheckEnd(GameState state)
    {
        if (state.Board.OffCount(PlayerColor.White) == BoardState.CheckersPerPlayer)
        {
            return PlayerColor.White;
        }
        if (state.Board.OffCount(PlayerColor.Black) == BoardState.CheckersPerPlayer)
        {
            return PlayerColor.Black;
        }
        return null;
    }

    // Tries every die on a copy of the board until no more moves are possible.
    private static void Search(
        BoardState board,
        PlayerColor color,
        List<int> dice,
        List<Move> path,
        List<List<Move>> found)
    {
        bool moved = false;

        foreach (int die in dice.Distinct())
        {
            foreach (Move move in MovesForDie(board, color, die))
            {
                moved = true;

                BoardState next = board.Clone();
                Step(next, color, move);

                var diceLeft = new List<int>(dice);
                diceLeft.Remove(die);

                Search(next, color, diceLeft, new List<Move>(path) { move }, found);
            }
        }

        if (!moved && path.Count > 0)
        {
            found.Add(path);
        }
    }

    private static List<Move> MovesForDie(BoardState board, PlayerColor color, int die)
    {
        var moves = new List<Move>();

        // A checker on the bar must enter before anything else can move.
        if (board.BarCount(color) > 0)
        {
            int entry = color == PlayerColor.White ? 24 - die : die - 1;
            if (IsOpen(board, color, entry))
            {
                moves.Add(new Move(Move.Bar, entry, die));
            }
            return moves;
        }

        int direction = color == PlayerColor.White ? -1 : 1;

        for (int from = 0; from < BoardState.PointCount; from++)
        {
            if (board.Count(from, color) == 0)
            {
                continue;
            }

            int to = from + direction * die;
            bool onBoard = to >= 0 && to < BoardState.PointCount;

            if (onBoard && IsOpen(board, color, to))
            {
                moves.Add(new Move(from, to, die));
            }
            else if (!onBoard && CanBearOff(board, color, from, die))
            {
                moves.Add(new Move(from, Move.Off, die));
            }
        }

        return moves;
    }

    // A point is closed when the opponent holds it with two or more checkers.
    private static bool IsOpen(BoardState board, PlayerColor color, int point)
    {
        return board.Count(point, Opponent(color)) < 2;
    }

    private static bool CanBearOff(BoardState board, PlayerColor color, int from, int die)
    {
        if (!board.AllInHome(color))
        {
            return false;
        }

        int distance = color == PlayerColor.White ? from + 1 : 24 - from;
        if (die == distance)
        {
            return true;
        }

        // A higher die can only bear off when no checker is further back.
        for (int further = distance + 1; further <= 6; further++)
        {
            int point = color == PlayerColor.White ? further - 1 : 24 - further;
            if (board.Count(point, color) > 0)
            {
                return false;
            }
        }
        return true;
    }

    private static bool IsHit(BoardState board, PlayerColor color, Move move)
    {
        return move.To != Move.Off && board.Count(move.To, Opponent(color)) == 1;
    }

    private static void Step(BoardState board, PlayerColor color, Move move)
    {
        if (IsHit(board, color, move))
        {
            board.MoveChecker(Opponent(color), move.To, Move.Bar);
        }
        board.MoveChecker(color, move.From, move.To);
    }
}
