using System;
using RSBot.Core;
using RSBot.Core.Objects;
using Xunit;

namespace RSBot.Training.Tests;

/// <summary>
///     The botbase must let a failing tick reach the bot loop. Catching it here logged the stack trace and
///     carried on, so Bot's consecutive-failure counter never saw a single failure and a deterministic error
///     wrote a full stack trace to disk ten times a second for the rest of the session.
/// </summary>
public class BootstrapTickTests : GlobalStateTest
{
    [Fact]
    public void Tick_WhenTheWalkbackTriggerThrows_PropagatesToTheBotLoop()
    {
        Kernel.Bot = new global::RSBot.Core.Bot { Running = true };

        // Spawned entities resolve their reference record on construction.
        Game.ReferenceManager = new RSBot.Core.Client.ReferenceManager();
        Game.Player = new Player(1);

        // Container.Bot is null in the test process, so the walkback trigger throws.
        Assert.ThrowsAny<Exception>(() => new Bootstrap().Tick());
    }
}
