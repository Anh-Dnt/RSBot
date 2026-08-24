using System;
using RSBot.Training.Bundle.Loop;
using Xunit;

namespace RSBot.Training.Tests;

/// <summary>
///     <see cref="LoopBundle.Running" /> gates the whole botbase: while it is set, <c>Bootstrap.Tick</c> returns
///     early. If the walkback throws half way through, the flag must not stay stuck at <c>true</c> - that would
///     leave the bot alive but permanently idle, which is the second half of the freeze in issue #2.
/// </summary>
public class LoopBundleTests
{
    [Fact]
    public void Start_WhenTheWalkbackThrows_ClearsRunning()
    {
        // Game.Player is null in the test process, so CheckForTownScript throws while Running is set.
        var bundle = new LoopBundle();

        Assert.ThrowsAny<Exception>(() => bundle.Start());
        Assert.False(bundle.Running);
    }
}
