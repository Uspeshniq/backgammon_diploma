using System;
using System.Collections.Generic;
using Backgammon.Core.Game;

namespace Backgammon.Core.Modifiers;

// Holds the active modifiers and calls a hook on each of them.
public class ModifierManager
{
    private readonly List<Modifier> active = new();

    public void Add(Modifier mod) => active.Add(mod);

    public void CallHook(Action<Modifier, GameState> hook, GameState state)
    {
        foreach (Modifier mod in active)
        {
            hook(mod, state);
        }
    }
}
