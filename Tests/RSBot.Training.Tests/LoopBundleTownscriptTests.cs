using System;
using System.IO;
using RSBot.Core;
using RSBot.Core.Components;
using RSBot.Core.Objects;
using RSBot.Training.Bundle.Loop;
using Xunit;

namespace RSBot.Training.Tests;

/// <summary>
///     <see cref="LoopBundle.TownscriptRunning" /> suppresses buffing while the town script walks the character
///     around. If a failing town script leaves it set, the bot never casts a buff again for the rest of the
///     session - the same sticky flag problem as <see cref="LoopBundle.Running" />.
/// </summary>
public class LoopBundleTownscriptTests : GlobalStateTest
{
    [Fact]
    public void Start_WhenTheTownScriptThrows_ClearsTownscriptRunning()
    {
        Game.ReferenceManager = new RSBot.Core.Client.ReferenceManager();
        Game.Player = new Player(1);
        Kernel.Bot = new global::RSBot.Core.Bot { Running = true };

        // A town script for the player's region makes CheckForTownScript set the flag and run the script.
        // ScriptManager was never initialized, so executing the first command throws.
        var townScript = Path.Combine(
            ScriptManager.InitialDirectory,
            "Towns",
            Game.Player.Movement.Source.Region + ".rbs"
        );

        Directory.CreateDirectory(Path.GetDirectoryName(townScript));
        File.WriteAllLines(townScript, new[] { "move 1 1 1 1 1" });

        var bundle = new LoopBundle();

        Assert.ThrowsAny<Exception>(() => bundle.Start());
        Assert.False(bundle.TownscriptRunning);
        Assert.False(bundle.Running);
    }
}
