using System;
using System.Threading;
using System.Windows.Forms;
using RSBot.Core.Objects;
using RSBot.Core.Plugins;

namespace RSBot.Core.Tests;

/// <summary>
///     A botbase that counts its ticks and can be told to throw, so the resilience of the bot loop can be
///     observed with real code instead of mocks.
/// </summary>
internal class FakeBotbase : IBotbase
{
    private int _tickCount;

    /// <summary>
    ///     When set, every <see cref="Tick" /> throws this kind of exception.
    /// </summary>
    public bool ThrowOnTick { get; set; }

    /// <summary>
    ///     When set, <see cref="Start" /> throws.
    /// </summary>
    public bool ThrowOnStart { get; set; }

    public int TickCount => Volatile.Read(ref _tickCount);

    public string Author => "tests";
    public string Description => "fake";
    public string Name => "RSBot.Tests.FakeBotbase";
    public string Title => "Fake";
    public string Version => "1.0.0";
    public bool Enabled { get; set; } = true;
    public Area Area => default;
    public Control View => null;

    public void Initialize() { }

    public void Translate() { }

    public void Enable() { }

    public void Disable() { }

    public void Start()
    {
        if (ThrowOnStart)
            throw new InvalidOperationException("botbase start blew up");
    }

    /// <summary>
    ///     When set, <see cref="Stop" /> throws.
    /// </summary>
    public bool ThrowOnStop { get; set; }

    public void Stop()
    {
        if (ThrowOnStop)
            throw new InvalidOperationException("botbase stop blew up");
    }

    public void Tick()
    {
        Interlocked.Increment(ref _tickCount);

        if (ThrowOnTick)
            throw new NullReferenceException("botbase tick blew up");
    }
}
