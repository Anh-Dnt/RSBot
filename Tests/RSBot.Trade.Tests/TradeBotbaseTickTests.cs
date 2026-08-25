using System;
using RSBot.Core;
using RSBot.Core.Objects;
using Xunit;

namespace RSBot.Trade.Tests;

/// <summary>
///     Like the training botbase, the trade botbase used to swallow every tick failure itself. Bot's
///     consecutive-failure counter then never saw a failure and could never give up on a broken botbase.
/// </summary>
public class TradeBotbaseTickTests
{
    [Fact]
    public void Tick_WhenABundleThrows_PropagatesToTheBotLoop()
    {
        Game.ReferenceManager = new RSBot.Core.Client.ReferenceManager();
        Game.Player = new Player(1);
        Game.Ready = true;

        // The bundles were never constructed in the test process, so ticking them throws.
        Assert.ThrowsAny<Exception>(() => new TradeBotbase().Tick());
    }
}
