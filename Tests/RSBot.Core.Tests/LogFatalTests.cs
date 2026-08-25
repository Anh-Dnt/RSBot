using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;
using Xunit;

namespace RSBot.Core.Tests;

/// <summary>
///     Log.Fatal is the last line of defense: it is called from catch blocks in the packet processor, the event
///     manager, the kernel loop and the never-awaited bot loop. If it throws, the exception escapes that catch
///     and the caller dies - which for the bot loop means the silent freeze all over again.
/// </summary>
public class LogFatalTests
{
    [Fact]
    public void Fatal_WhenCalledConcurrently_NeverThrows()
    {
        var escaped = new ConcurrentBag<Exception>();

        Parallel.For(
            0,
            64,
            _ =>
            {
                try
                {
                    Log.Fatal(new InvalidOperationException("boom"));
                }
                catch (Exception ex)
                {
                    escaped.Add(ex);
                }
            }
        );

        Assert.Empty(escaped);
    }

    [Fact]
    public void Fatal_WhenALogHandlerThrows_DoesNotReenterItself()
    {
        // Fatal writes the message to the UI log first. EventManager catches a throwing handler and reports it
        // with Log.Fatal - straight back into this method. Unbounded, that is a StackOverflow, which no catch
        // block can stop, so the handler below stops throwing at a depth the test can survive.
        var invocations = 0;

        Event.EventManager.SubscribeEvent(
            "OnAddLog",
            new Action<string, LogLevel>(
                (_, _) =>
                {
                    if (++invocations < 100)
                        throw new InvalidOperationException("log handler blew up");
                }
            )
        );

        Log.Fatal(new InvalidOperationException("boom"));

        Assert.Equal(1, invocations);
    }
}
