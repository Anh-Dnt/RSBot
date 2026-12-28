using Xunit;

// The tests drive global state (Game.Player, Game.ReferenceManager, Kernel.Bot), so they must not run in parallel.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
