using System;
using RSBot.Core;
using RSBot.Core.Client;
using RSBot.Core.Components;
using RSBot.Core.Objects;

namespace RSBot.Training.Tests;

/// <summary>
///     Restores the process-wide state a test replaces, so the outcome does not depend on the test order.
/// </summary>
public abstract class GlobalStateTest : IDisposable
{
    private readonly global::RSBot.Core.Bot _bot = Kernel.Bot;
    private readonly ReferenceManager _referenceManager = Game.ReferenceManager;
    private readonly Player _player = Game.Player;
    private readonly bool _scriptRunning = ScriptManager.Running;

    public void Dispose()
    {
        Kernel.Bot = _bot;
        Game.ReferenceManager = _referenceManager;
        Game.Player = _player;
        ScriptManager.Running = _scriptRunning;
    }
}
