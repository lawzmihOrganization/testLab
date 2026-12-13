using AlertLab.Api;
using Xunit;

namespace AlertLab.Tests;

public class AlertStatsTests
{
    [Fact]
    public void CountByLevel_GroupsAlerts()
    {
        Alert[] alerts =
        [
            new() { Level = "error", Message = "a" },
            new() { Level = "error", Message = "b" },
            new() { Level = "info", Message = "c" },
        ];

        var result = AlertStats.CountByLevel(alerts);

        Assert.Equal(2, result["error"]);
        Assert.Equal(1, result["info"]);
    }
}
