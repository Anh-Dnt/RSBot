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
}
