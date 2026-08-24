using RSBot.Core;
using RSBot.Core.Objects;
using Xunit;

namespace RSBot.Training.Tests;

/// <summary>
///     Everything the botbase does per tick has to stay inside its own error handling. The walkback trigger sat
///     outside the try/catch, so a throwing walkback escaped the botbase entirely (issue #2).
/// </summary>
public class BootstrapTickTests
{
    [Fact]
    public void Tick_WhenTheWalkbackTriggerThrows_DoesNotEscapeTheBotbase()
    {
        Kernel.Bot = new global::RSBot.Core.Bot { Running = true };

        // Spawned entities resolve their reference record on construction.
        Game.ReferenceManager = new RSBot.Core.Client.ReferenceManager();
        Game.Player = new Player(1);

        // Container.Bot is null in the test process, so the walkback trigger throws.
        var exception = Record.Exception(() => new Bootstrap().Tick());

        Assert.Null(exception);
    }
}
