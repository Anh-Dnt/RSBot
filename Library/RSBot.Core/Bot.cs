using System;
using System.Threading;
using System.Threading.Tasks;
using RSBot.Core.Components;
using RSBot.Core.Event;
using RSBot.Core.Plugins;

namespace RSBot.Core;

public class Bot
{
    /// <summary>
    ///     How many ticks in a row may fail before the bot gives up.
    /// </summary>
    private const int MaxConsecutiveTickFailures = 10;

    /// <summary>
    ///     Gets or sets a value indicating whether this <see cref="Bot" /> is running.
    /// </summary>
    /// <value>
    ///     <c>true</c> if running; otherwise, <c>false</c>.
    /// </value>
    public volatile bool Running;

    /// <summary>
    ///     Gets or sets to the <see cref="CancellationToken" />
    /// </summary>
    public CancellationTokenSource TokenSource;

    /// <summary>
    ///     Gets the base.
    /// </summary>
    /// <value>
    ///     The base.
    /// </value>
    public IBotbase Botbase { get; private set; }

    /// <summary>
    ///     Sets the botbase.
    /// </summary>
    /// <param name="botBase">The bot base.</param>
    public void SetBotbase(IBotbase botBase)
    {
        Botbase = botBase;
        Botbase.Initialize();

        EventManager.FireEvent("OnSetBotbase", botBase);
    }

    /// <summary>
    ///     Starts this instance.
    /// </summary>
    public void Start()
    {
        if (Running || Botbase == null)
            return;

        TokenSource = new CancellationTokenSource();

        Task.Factory.StartNew(
            async e =>
            {
                Running = true;

                EventManager.FireEvent("OnStartBot");

                // This task is never awaited, so an escaping exception would fault it unobserved: the loop would
                // stop for good while Running stayed true, leaving the bot frozen without a single log entry.
                try
                {
                    Botbase.Start();
                }
                catch (Exception ex)
                {
                    Log.Fatal(ex);
                }

                var consecutiveFailures = 0;

                while (!TokenSource.IsCancellationRequested)
                {
                    if (!Game.Ready)
                    {
                        // Waiting here instead of spinning: a bare continue skips the only await in the loop and
                        // burns a full core for as long as the player is teleporting or reconnecting.
                        await Task.Delay(100);

                        continue;
                    }

                    try
                    {
                        Botbase.Tick();

                        consecutiveFailures = 0;
                    }
                    catch (Exception ex)
                    {
                        Log.Fatal(ex);

                        // A deterministic failure repeats every tick. Give up rather than write a stack trace to
                        // disk ten times a second for the rest of the session.
                        if (++consecutiveFailures >= MaxConsecutiveTickFailures)
                        {
                            Log.Warn(
                                $"The botbase failed {consecutiveFailures} ticks in a row, stopping the bot."
                            );

                            try
                            {
                                Stop();
                            }
                            catch (Exception stopException)
                            {
                                Log.Fatal(stopException);
                            }

                            break;
                        }
                    }

                    await Task.Delay(100);
                }
            },
            TokenSource.Token,
            TaskCreationOptions.LongRunning
        );
    }

    /// <summary>
    ///     Stops this instance.
    /// </summary>
    public void Stop()
    {
        ScriptManager.Stop();
        ShoppingManager.Stop();
        PickupManager.Stop();

        if (Botbase == null)
            return;

        if (!Running)
            return;

        if (!TokenSource.IsCancellationRequested)
            TokenSource.Cancel();

        EventManager.FireEvent("OnStopBot");
        Log.Notify($"Stopping bot {Botbase.Title}");

        Game.SelectedEntity = null;

        try
        {
            Botbase.Stop();
        }
        finally
        {
            // A botbase that fails to shut down must not leave the bot marked as running forever - the UI would
            // keep claiming it runs and Start() would refuse to restart it.
            Running = false;
        }

        Log.Notify($"Stoped bot {Botbase.Title}");
        Log.Status("Bot stopped");
    }
}
