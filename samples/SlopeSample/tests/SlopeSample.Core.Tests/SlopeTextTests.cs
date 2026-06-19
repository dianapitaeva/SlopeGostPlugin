using SlopeSample.Core;
using Xunit;

namespace SlopeSample.Core.Tests;

public class SlopeTextTests
{
    [Fact]
    public void BuildPrefix_AddsSymbol_ToEmptyPrefix()
    {
        string result = SlopeText.BuildPrefix("", SlopeSide.Right);

        Assert.Equal(SlopeSymbols.Right, result);
    }

    [Fact]
    public void BuildPrefix_KeepsUserText_AfterSymbol()
    {
        string result = SlopeText.BuildPrefix("H=", SlopeSide.Right);

        Assert.Equal(SlopeSymbols.Right + "H=", result);
    }

    [Fact]
    public void BuildPrefix_IsIdempotent_OnRepeatedRuns()
    {
        string once = SlopeText.BuildPrefix("H=", SlopeSide.Right);
        string twice = SlopeText.BuildPrefix(once, SlopeSide.Right);

        // Символ не накапливается.
        Assert.Equal(once, twice);
    }

    [Fact]
    public void BuildPrefix_ReplacesOppositeSymbol_OnSideChange()
    {
        string right = SlopeText.BuildPrefix("H=", SlopeSide.Right);
        string left = SlopeText.BuildPrefix(right, SlopeSide.Left);

        Assert.Equal(SlopeSymbols.Left + "H=", left);
        Assert.DoesNotContain(SlopeSymbols.Right, left);
    }

    [Fact]
    public void StripSymbols_RemovesAllKnownSymbols()
    {
        string dirty = SlopeSymbols.Left + SlopeSymbols.Right + "H=";

        Assert.Equal("H=", SlopeText.StripSymbols(dirty));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void StripSymbols_HandlesEmpty(string? input)
    {
        Assert.Equal("", SlopeText.StripSymbols(input));
    }
}
