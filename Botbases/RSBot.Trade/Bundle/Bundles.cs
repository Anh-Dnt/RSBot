using RSBot.Core.Event;

namespace RSBot.Trade.Bundle;

internal static class Bundles
{
    public static TransportBundle TransportBundle { get; } = new();

    public static RouteBundle RouteBundle { get; } = new();

    public static AttackBundle AttackBundle { get; } = new();

    public static void Stop()
    {
        TransportBundle.Stop();
        AttackBundle.Stop();
        RouteBundle.Stop();

        EventManager.FireEvent("Bundle.Buff.Stop");
        EventManager.FireEvent("Bundle.Attack.Stop");
    }

    public static void Initialize()
    {
        TransportBundle.Initialize();
        RouteBundle.Initialize();
        AttackBundle.Initialize();
    }

    public static void Start()
    {
        TransportBundle.Start();
        AttackBundle.Start();
        RouteBundle.Start();
    }

    public static void Tick()
    {
        // Failures deliberately propagate to Bot's loop: it logs them and gives up after a number of
        // consecutive failures. Reporting them here left the loop believing every tick succeeded.
        AttackBundle.Tick();
        TransportBundle.Tick();
        RouteBundle.Tick();
    }
}
