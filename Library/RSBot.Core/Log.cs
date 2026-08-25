using System;
using System.IO;
using RSBot.Core.Components;
using RSBot.Core.Event;

namespace RSBot.Core;

public class Log
{
    /// <summary>
    ///     Serializes the writes to the exception log file.
    /// </summary>
    private static readonly object _exceptionFileLock = new();

    /// <summary>
    ///     Guards <see cref="Fatal" /> against re-entering itself on the same thread.
    /// </summary>
    [ThreadStatic]
    private static bool _reportingFatal;

    /// <summary>
    ///     Replaces the format item in a specified string with the string
    ///     representation of a corresponding object in a specified array
    /// </summary>
    /// <param name="logLevel">The message level</param>
    /// <param name="format">The format</param>
    /// <param name="args">The args</param>
    public static void AppendFormat(LogLevel logLevel, string format, params object[] args)
    {
        EventManager.FireEvent("OnAddLog", string.Format(format, args), logLevel);
    }

    /// <summary>
    ///     Appends the given message to the log using the provided log level.
    /// </summary>
    /// <param name="logLevel"></param>
    /// <param name="message"></param>
    public static void Append(LogLevel logLevel, string message)
    {
        EventManager.FireEvent("OnAddLog", message, logLevel);
    }

    /// <summary>
    ///     Appends the specified message.
    /// </summary>
    /// <param name="obj">The message.</param>
    /// <param name="level">The level.</param>
    public static void Notify(object obj)
    {
        EventManager.FireEvent("OnAddLog", obj.ToString(), LogLevel.Notify);
    }

    /// <summary>
    ///     Appends the specified language key.
    /// </summary>
    /// <param name="obj">The message.</param>
    /// <param name="level">The level.</param>
    public static void NotifyLang(string key, params object[] args)
    {
        EventManager.FireEvent("OnAddLog", LanguageManager.GetLang(key, args), LogLevel.Notify);
    }

    /// <summary>
    ///     Append specified debug message
    /// </summary>
    /// <param name="obj">The message</param>
    public static void Debug(object obj)
    {
        EventManager.FireEvent("OnAddLog", obj.ToString(), LogLevel.Debug);
    }

    /// <summary>
    ///     Append specified Warning message
    /// </summary>
    /// <param name="obj">The message</param>
    public static void Warn(object obj)
    {
        EventManager.FireEvent("OnAddLog", obj.ToString(), LogLevel.Warning);
    }

    /// <summary>
    ///     Appends the specified language key.
    /// </summary>
    /// <param name="obj">The message.</param>
    /// <param name="level">The level.</param>
    public static void WarnLang(string key, params object[] args)
    {
        EventManager.FireEvent("OnAddLog", LanguageManager.GetLang(key, args), LogLevel.Warning);
    }

    /// <summary>
    ///     Append specified Error message
    /// </summary>
    /// <param name="obj">The message</param>
    public static void Error(object obj)
    {
        EventManager.FireEvent("OnAddLog", obj.ToString(), LogLevel.Error);
    }

    /// <summary>
    ///     Change status message on ui
    /// </summary>
    /// <param name="obj">The message</param>
    public static void Status(object obj)
    {
        EventManager.FireEvent("OnChangeStatusText", obj.ToString());
    }

    /// <summary>
    ///     Change status message on ui by language key.
    /// </summary>
    /// <param name="obj">The message.</param>
    /// <param name="level">The level.</param>
    public static void StatusLang(string key, params object[] args)
    {
        EventManager.FireEvent("OnChangeStatusText", LanguageManager.GetLang(key, args));
    }

    /// <summary>
    ///     Append specified fatal message
    /// </summary>
    /// <param name="obj">The message</param>
    public static void Fatal(Exception obj)
    {
        // Reporting the message fires OnAddLog, and EventManager reports a throwing handler with Log.Fatal -
        // straight back into this method. Without this guard that recursion is a StackOverflow, which no catch
        // block can stop.
        if (_reportingFatal)
            return;

        _reportingFatal = true;

        // This is called from catch blocks that are the last line of defense - the packet processor, the event
        // manager, the kernel loop and the never-awaited bot loop. An exception escaping here would take the
        // caller down with it, so the crash logger must never throw.
        try
        {
            Warn(obj.Message);

            var filePath = Path.Combine(
                Kernel.BasePath,
                "Data",
                "Logs",
                "Exceptions",
                $"{DateTime.Now:dd-MM-yyyy}.txt"
            );

            Directory.CreateDirectory(Path.GetDirectoryName(filePath));

            // File.AppendText opens with FileShare.Read, so concurrent writers collide. The lock covers this
            // process; the catch covers a second bot instance sharing the same directory.
            lock (_exceptionFileLock)
            {
                using var stream = File.AppendText(filePath);

                stream.WriteLine(obj.ToString());
            }
        }
        catch
        {
            // Nothing left to do: reporting the failure would land right back here.
        }
        finally
        {
            _reportingFatal = false;
        }
    }
}
