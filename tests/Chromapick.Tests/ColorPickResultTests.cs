using Chromapick.Core.Models;
using Xunit;

namespace Chromapick.Tests;

public class ColorPickResultTests
{
    [Fact]
    public void FromSuccess_CreatesValidResult()
    {
        var result = ColorPickResult.FromSuccess("#FF5733");

        Assert.True(result.Success);
        Assert.Equal("#FF5733", result.Hex);
        Assert.False(result.Canceled);
        Assert.Null(result.ErrorMessage);
    }

    [Fact]
    public void FromCancel_CreatesCanceledResult()
    {
        var result = ColorPickResult.FromCancel();

        Assert.False(result.Success);
        Assert.True(result.Canceled);
        Assert.Null(result.Hex);
        Assert.Null(result.ErrorMessage);
    }

    [Fact]
    public void FromError_CreatesErrorResult()
    {
        var result = ColorPickResult.FromError("Sampling failed");

        Assert.False(result.Success);
        Assert.False(result.Canceled);
        Assert.Null(result.Hex);
        Assert.Equal("Sampling failed", result.ErrorMessage);
    }
}
