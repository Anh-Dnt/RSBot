using System;
using System.Collections.Generic;
using System.Linq;
using RSBot.Core.Components;
using RSBot.Core.Components.Scripting;
using Xunit;

namespace RSBot.Core.Tests;

/// <summary>
///     A throwing script command left <see cref="ScriptManager.Running" /> set, so no script was ever started
///     again until the bot was stopped by hand.
/// </summary>
public class ScriptManagerTests : IDisposable
{
    private readonly Bot _bot = Kernel.Bot;

    public ScriptManagerTests()
    {
        Kernel.Bot = new Bot();

        // Registers every IScriptCommand of the loaded assemblies, including the one below.
        ScriptManager.Initialize();
    }

    public void Dispose()
    {
        ScriptManager.Stop();
        Kernel.Bot = _bot;
    }

    [Fact]
    public void RunScript_WhenACommandThrows_CanRunAgain()
    {
        var command = ScriptManager.CommandHandlers.OfType<ThrowingCommand>().Single();

        for (var run = 1; run <= 2; run++)
        {
            ScriptManager.Load(new[] { command.Name });

            Assert.Throws<InvalidOperationException>(() => ScriptManager.RunScript(false, true));
            Assert.False(ScriptManager.Running);
            Assert.Equal(run, command.Executions);
        }
    }

    public class ThrowingCommand : IScriptCommand
    {
        public int Executions { get; private set; }

        public string Name => "test-throw";

        public bool IsBusy => false;

        public Dictionary<string, string> Arguments => null;

        public bool Execute(string[] arguments = null)
        {
            Executions++;

            throw new InvalidOperationException();
        }

        public void Stop() { }
    }
}
