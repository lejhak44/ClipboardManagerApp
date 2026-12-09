using System.Diagnostics;
using System.Windows.Threading;
using ClipboardManager.Models;
using ClipboardManager.ViewModels;

namespace ClipboardManager.Tests;

/// <summary>
/// The reveal countdown of main-window fields. Timers are a few dozen milliseconds and the waits are generous,
/// so the tests check order of events, not exact timing (CI runners can be slow).
/// </summary>
public class RevealAutoHideTests
{
    private static readonly TimeSpan Short = TimeSpan.FromMilliseconds(50);
    private static readonly TimeSpan Patience = TimeSpan.FromSeconds(5);

    private static FieldViewModel Secret() => new(new CredentialField("Password", "s3cret", isSecret: true), 0);

    /// <summary>Runs the dispatcher until <paramref name="done"/> is true or <paramref name="limit"/> has passed.</summary>
    private static bool PumpUntil(Func<bool> done, TimeSpan limit)
    {
        var watch = Stopwatch.StartNew();
        while (!done() && watch.Elapsed < limit)
        {
            var frame = new DispatcherFrame();
            var poll = new DispatcherTimer(DispatcherPriority.Background) { Interval = TimeSpan.FromMilliseconds(10) };
            poll.Tick += (_, _) => { poll.Stop(); frame.Continue = false; };
            poll.Start();
            Dispatcher.PushFrame(frame);
        }
        return done();
    }

    /// <summary>Runs the dispatcher for <paramref name="duration"/> whatever happens.</summary>
    private static void Pump(TimeSpan duration) => PumpUntil(() => false, duration);

    [Fact]
    public void Timed_reveal_shows_the_value_and_masks_it_again()
    {
        Sta.Run(() =>
        {
            var field = Secret();
            var changed = new List<string?>();
            field.PropertyChanged += (_, e) => changed.Add(e.PropertyName);

            field.Reveal(Short);

            Assert.True(field.IsRevealed);
            Assert.Equal("s3cret", field.DisplayValue);
            Assert.Equal("🙈", field.RevealIcon);

            Assert.True(PumpUntil(() => !field.IsRevealed, Patience));
            Assert.Equal(new string('•', 10), field.DisplayValue);
            Assert.Equal("👁", field.RevealIcon);
            Assert.Contains(nameof(FieldViewModel.RevealIcon), changed);
            Assert.Contains(nameof(FieldViewModel.DisplayValue), changed);
        });
    }

    [Fact]
    public void Reveal_without_a_time_never_masks()
    {
        Sta.Run(() =>
        {
            var field = Secret();

            field.Reveal(null);
            Pump(TimeSpan.FromMilliseconds(300));

            Assert.True(field.IsRevealed);
        });
    }

    [Fact]
    public void Hiding_by_hand_cancels_the_countdown_and_a_new_reveal_gets_the_full_time()
    {
        Sta.Run(() =>
        {
            var field = Secret();
            var longer = TimeSpan.FromMilliseconds(1000);

            field.Reveal(longer);
            Pump(TimeSpan.FromMilliseconds(600));
            field.IsRevealed = false;
            field.Reveal(longer);

            // The first countdown would have ended about 400 ms from now (the new one only after 1000 ms); the value must still be shown then.
            Pump(TimeSpan.FromMilliseconds(600));
            Assert.True(field.IsRevealed);

            Assert.True(PumpUntil(() => !field.IsRevealed, Patience));
        });
    }

    [Fact]
    public void Hiding_by_hand_stops_the_countdown_from_doing_anything_later()
    {
        Sta.Run(() =>
        {
            var field = Secret();
            int hides = 0;
            field.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(FieldViewModel.IsRevealed) && !field.IsRevealed) hides++; };

            field.Reveal(Short);
            field.IsRevealed = false;
            Pump(TimeSpan.FromMilliseconds(300));

            Assert.False(field.IsRevealed);
            Assert.Equal(1, hides); // only the manual hide
        });
    }

    [Fact]
    public void Each_field_counts_down_on_its_own()
    {
        Sta.Run(() =>
        {
            var first = Secret();
            var second = Secret();

            first.Reveal(Short);
            second.Reveal(TimeSpan.FromSeconds(30));

            Assert.True(PumpUntil(() => !first.IsRevealed, Patience));
            Assert.True(second.IsRevealed);
        });
    }

    [Fact]
    public void StopAutoHide_keeps_the_value_as_it_is()
    {
        Sta.Run(() =>
        {
            var field = Secret();

            field.Reveal(Short);
            field.StopAutoHide();
            Pump(TimeSpan.FromMilliseconds(300));

            Assert.True(field.IsRevealed);
        });
    }
}
