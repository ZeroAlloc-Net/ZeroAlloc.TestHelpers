using Xunit;

namespace ZeroAlloc.TestHelpers.Tests;

[CollectionDefinition(Name, DisableParallelization = true)]
public sealed class TrimmedPoolCollection
{
    public const string Name = "trimmed-pool";
}
