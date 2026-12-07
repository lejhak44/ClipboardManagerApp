using System.Runtime.ExceptionServices;

namespace ClipboardManager.Tests;

/// <summary>Runs code on a single-threaded apartment thread, which WPF objects such as FlowDocument require.</summary>
public static class Sta
{
    public static void Run(Action action)
    {
        Exception? error = null;
        var thread = new Thread(() =>
        {
            try { action(); }
            catch (Exception ex) { error = ex; }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
        if (error is not null) ExceptionDispatchInfo.Capture(error).Throw();
    }
}
