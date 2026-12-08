using System.Windows;
using ClipboardManager.Models;
using ClipboardManager.Services;

namespace ClipboardManager.Tests;

public sealed class LayoutTests
{
    private static readonly Rect Screen = new(0, 0, 1920, 1080);

    private static (double Width, double Height, bool PositionUsable) Fit(double left, double top, double width, double height) =>
        WindowPlacementService.Fit(new WindowPlacement(left, top, width, height, false), 600, 400, Screen);

    [Fact]
    public void A_placement_on_screen_is_reused_as_it_is()
    {
        Assert.Equal((800, 500, true), Fit(100, 50, 800, 500));
    }

    [Theory]
    [InlineData(3000, 100)]  // on a monitor to the right that is gone
    [InlineData(-900, 100)]  // on a monitor to the left that is gone
    [InlineData(100, -500)]  // title bar above the screen
    [InlineData(100, 1060)]  // title bar below the screen
    public void A_position_off_every_screen_is_ignored_but_the_size_is_kept(double left, double top)
    {
        Assert.Equal((800, 500, false), Fit(left, top, 800, 500));
    }

    [Fact]
    public void The_size_is_limited_to_the_minimum_and_the_screen()
    {
        Assert.Equal((600, 400, true), Fit(0, 0, 10, 10));
        Assert.Equal((1920, 1080, true), Fit(0, 0, 5000, 5000));
    }

    [Fact]
    public void Columns_get_their_defaults_and_keep_chosen_widths_when_there_is_room()
    {
        var (side, list) = ColumnLayout.Fit(null, null, 1500);
        Assert.Equal((170, 260), (side.Width, list.Width));

        (side, list) = ColumnLayout.Fit(300, 500, 1500);
        Assert.Equal((300, 500), (side.Width, list.Width));
        Assert.Equal((320, 520), (side.Max, list.Max));
    }

    [Fact]
    public void Columns_stay_within_their_minimum_and_maximum()
    {
        var (side, list) = ColumnLayout.Fit(1, 1, 1500);
        Assert.Equal((140, 220), (side.Width, list.Width));

        (side, list) = ColumnLayout.Fit(9000, 9000, 1500);
        Assert.Equal((320, 520), (side.Width, list.Width));
    }

    [Fact]
    public void A_narrow_window_shrinks_the_preset_list_before_the_side_menu()
    {
        // 912 available leaves 488 for both columns after the dividers and the 400 detail area.
        var (side, list) = ColumnLayout.Fit(200, 500, 912);
        Assert.Equal((200, 288), (side.Width, list.Width));

        (side, list) = ColumnLayout.Fit(320, 500, 912);
        Assert.Equal((268, 220), (side.Width, list.Width));
    }

    [Fact]
    public void A_divider_cannot_squeeze_the_detail_area()
    {
        var (side, list) = ColumnLayout.Fit(170, 260, 912);
        Assert.Equal(228, side.Max);  // 488 - 260
        Assert.Equal(318, list.Max);  // 488 - 170
    }

    [Fact]
    public void Far_too_narrow_gives_the_minimums_with_valid_limits()
    {
        var (side, list) = ColumnLayout.Fit(320, 520, 100);
        Assert.Equal((140, 220), (side.Width, list.Width));
        Assert.True(side.Min <= side.Max && list.Min <= list.Max);
    }
}
