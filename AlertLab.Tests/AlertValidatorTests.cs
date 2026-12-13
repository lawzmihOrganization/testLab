using AlertLab.Api;
using Xunit;

namespace AlertLab.Tests;

public class AlertValidatorTests
{
    [Fact]
    public void ValidRequest_ReturnsNull() =>
        Assert.Null(AlertValidator.Validate(new AlertRequest("error", "База недоступна")));

    [Theory]
    [InlineData("fatal", "текст")]
    [InlineData(null, "текст")]
    [InlineData("error", "")]
    [InlineData("error", "   ")]
    public void InvalidRequest_ReturnsError(string? level, string? message) =>
        Assert.NotNull(AlertValidator.Validate(new AlertRequest(level, message)));

    [Fact]
    public void TooLongMessage_ReturnsError()
    {
        var message = new string('x', AlertValidator.MaxMessageLength + 1);
        Assert.NotNull(AlertValidator.Validate(new AlertRequest("info", message)));
    }
}
