using System;
using System.Diagnostics;
using System.Threading;
using RSBot.Core.Components;
using Xunit;

namespace RSBot.Core.Tests;

/// <summary>
///     The bot loop runs inside a fire-and-forget task. When a botbase threw, the task faulted, nobody observed
///     the exception and the loop stopped for good - while <see cref="Bot.Running" /> stayed true, so the UI kept
///     claiming the bot was running. That is the silent freeze reported in issue #2.
/// </summary>
public class BotLoopResilienceTests : IDisposable
{
    private readonly Bot _bot = new();

    public BotLoopResilienceTests()
    {
        // Game.Initialize() does this in production; Bot.Stop() relies on it.
        ScriptManager.Initialize();

        Game.Ready = true;
    }

    public void Dispose()
    {
        _bot.Stop();
        Game.Ready = false;
    }

    [Fact]
    public void Start_WhenBotbaseTickThrows_KeepsTicking()
    {
        var botbase = new FakeBotbase { ThrowOnTick = true };
        _bot.SetBotbase(botbase);

        _bot.Start();

        Assert.True(
            WaitUntil(() => botbase.TickCount >= 3),
            $"The bot loop stopped after {botbase.TickCount} tick(s) instead of surviving the exception."
        );
    }

    [Fact]
    public void Start_WhenBotbaseStartThrows_StillEntersTheTickLoop()
    {
        var botbase = new FakeBotbase { ThrowOnStart = true };
        _bot.SetBotbase(botbase);

        _bot.Start();

        Assert.True(
            WaitUntil(() => botbase.TickCount >= 1),
            "The bot loop never started because Botbase.Start() threw."
        );
    }

    [Fact]
    public void Start_WhenTheGameIsNotReady_DoesNotBurnTheCpu()
    {
        var botbase = new FakeBotbase();
        _bot.SetBotbase(botbase);
        Game.Ready = false;

        var process = Process.GetCurrentProcess();
        var before = process.TotalProcessorTime;

        _bot.Start();
        Thread.Sleep(400);

        var consumed = Process.GetCurrentProcess().TotalProcessorTime - before;

        Assert.Equal(0, botbase.TickCount);
        Assert.True(
            consumed < TimeSpan.FromMilliseconds(150),
            $"The not-ready path spun instead of waiting: it burned {consumed.TotalMilliseconds:0} ms of CPU in 400 ms."
        );
    }

    [Fact]
    public void Start_WhenEveryTickThrows_StopsInsteadOfFailingForever()
    {
        var botbase = new FakeBotbase { ThrowOnTick = true };
        _bot.SetBotbase(botbase);

        _bot.Start();

        Assert.True(WaitUntil(() => botbase.TickCount >= 1), "The bot loop never started.");
        Assert.True(WaitUntil(() => !_bot.Running), "The bot kept failing every tick instead of giving up.");
        Assert.InRange(botbase.TickCount, 1, 20);
    }

    [Fact]
    public void Stop_WhenBotbaseStopThrows_StillClearsRunning()
    {
        var botbase = new FakeBotbase { ThrowOnStop = true };
        _bot.SetBotbase(botbase);
        _bot.Start();

        Assert.True(WaitUntil(() => botbase.TickCount >= 1), "The bot loop never started.");

        Record.Exception(() => _bot.Stop());

        Assert.False(_bot.Running);
    }

    [Fact]
    public void Start_WhenBotbaseIsHealthy_KeepsTicking()
    {
        var botbase = new FakeBotbase();
        _bot.SetBotbase(botbase);

        _bot.Start();

        Assert.True(WaitUntil(() => botbase.TickCount >= 3), "The bot loop did not tick.");
    }

    private static bool WaitUntil(Func<bool> condition, int timeoutMs = 5000)
    {
        var stopwatch = Stopwatch.StartNew();

        while (stopwatch.ElapsedMilliseconds < timeoutMs)
        {
            if (condition())
                return true;

            Thread.Sleep(20);
        }

        return condition();
    }
}
