using SlopeSample.Core;
using Xunit;

namespace SlopeSample.Core.Tests;

public class SlopeDirectionTests
{
    [Theory]
    // hasShoulder, shoulderOffset, fallbackOffset -> ожидаемая сторона
    [InlineData(true, 1.0, 0.0, SlopeSide.Right)]   // плечо справа
    [InlineData(true, -1.0, 0.0, SlopeSide.Left)]   // плечо слева
    [InlineData(true, 0.0, -2.0, SlopeSide.Left)]   // плечо ~0 -> запасная проекция
    [InlineData(false, 5.0, 3.0, SlopeSide.Right)]  // плеча нет -> запасная проекция (вправо)
    [InlineData(false, 5.0, -3.0, SlopeSide.Left)]  // плеча нет -> запасная проекция (влево)
    public void DetermineSide_ReturnsExpected(
        bool hasShoulder, double shoulderOffset, double fallbackOffset, SlopeSide expected)
    {
        SlopeSide side = SlopeDirection.DetermineSide(hasShoulder, shoulderOffset, fallbackOffset);

        Assert.Equal(expected, side);
    }

    [Fact]
    public void DetermineSide_DefaultsToRight_WhenEverythingZero()
    {
        SlopeSide side = SlopeDirection.DetermineSide(
            hasShoulder: true, shoulderOffset: 0.0, fallbackOffset: 0.0);

        Assert.Equal(SlopeSide.Right, side);
    }

    [Fact]
    public void DetermineSide_RespectsTolerance()
    {
        // Проекция плеча меньше допуска -> используется запасная.
        SlopeSide side = SlopeDirection.DetermineSide(
            hasShoulder: true, shoulderOffset: 1e-12, fallbackOffset: -1.0, tolerance: 1e-9);

        Assert.Equal(SlopeSide.Left, side);
    }
}
