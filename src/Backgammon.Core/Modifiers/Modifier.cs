using System.Collections.Generic;
using Backgammon.Core.Game;
using Backgammon.Core.Types;

namespace Backgammon.Core.Modifiers;

// Base class of every modifier. Each hook does nothing until a subclass overrides it.
public abstract class Modifier
{
    public string Id { get; }
    public PlayerColor Owner { get; }

    protected Modifier(string id, PlayerColor owner)
    {
        Id = id;
        Owner = owner;
    }

    public virtual void OnTurnStart(GameState state) { }

    public virtual void ModifyRoll(DiceRoll roll) { }

    public virtual void FilterMoves(List<List<Move>> sequences) { }

    public virtual void OnHit(Move move) { }

    public virtual void OnTurnEnd(GameState state) { }
}
