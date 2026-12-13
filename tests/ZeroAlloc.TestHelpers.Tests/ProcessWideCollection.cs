using Xunit;

namespace ZeroAlloc.TestHelpers.Tests;

[CollectionDefinition(Name, DisableParallelization = true)]
public sealed class ProcessWideCollection
{
    public const string Name = "process-wide-allocation";
}
