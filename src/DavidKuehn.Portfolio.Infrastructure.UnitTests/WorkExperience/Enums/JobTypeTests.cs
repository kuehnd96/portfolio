using DavidKuehn.Portfolio.Core.WorkExperience.Enums;

namespace DavidKuehn.Portfolio.Infrastructure.UnitTests.WorkExperience.Enums;

public class JobTypeTests
{
    [Fact]
    public void JobType_WhenCastedToInt_HasExpectedDatabaseValues()
    {
        var actual = new[]
        {
            (int)JobType.Unknown,
            (int)JobType.Office,
            (int)JobType.Remote,
            (int)JobType.Hybrid
        };

        Assert.Equal([0, 1, 2, 3], actual);
    }
}
