using ClipboardManager.Services;

namespace ClipboardManager.Tests;

/// <summary>
/// Only the pure helpers are tested here. SetScale changes a shared WPF ScaleTransform,
/// which belongs to one UI thread and can't be driven from parallel test threads.
/// </summary>
public class UiScaleServiceTests
{
    [Fact]
    public void Levels_are_sorted_and_include_normal()
    {
        var values = UiScaleService.Levels.Select(l => l.Value).ToArray();
        Assert.Equal(values.Order(), values);
        Assert.Contains(1.0, values);
    }

    [Theory]
    [InlineData(1.0, 1.0)]
    [InlineData(1.15, 1.15)]
    [InlineData(1.2, 1.15)]
    [InlineData(1.24, 1.3)]
    [InlineData(0.1, 0.9)]
    [InlineData(5.0, 1.5)]
    public void Snap_returns_the_closest_supported_level(double input, double expected)
    {
        Assert.Equal(expected, UiScaleService.Snap(input));
    }

    [Theory]
    [InlineData(1.0, +1, 1.15)]
    [InlineData(1.0, -1, 0.9)]
    [InlineData(1.3, +1, 1.5)]
    [InlineData(1.5, +1, 1.5)]
    [InlineData(0.9, -1, 0.9)]
    public void Step_moves_one_level_and_stops_at_the_ends(double current, int direction, double expected)
    {
        Assert.Equal(expected, UiScaleService.Step(current, direction));
    }
}
