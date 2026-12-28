using Xunit;

// The tests drive process-wide static state (Game.Ready, Game.ReferenceManager, Kernel.Bot), so they must not
// run against each other.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
