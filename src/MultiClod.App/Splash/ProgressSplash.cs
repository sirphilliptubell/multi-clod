using System.Windows.Threading;

namespace MultiClod.App.Splash;

/// <summary>
/// Shows <see cref="ProgressWindow"/> on its own STA thread/Dispatcher (same reasoning as
/// <see cref="StartupSplash"/>): session restore on startup and session teardown on shutdown both
/// block the UI thread, which would otherwise freeze the progress bar.
/// </summary>
public sealed class ProgressSplash {
	private readonly Thread thread;
	private ProgressWindow? window;
	private Dispatcher? dispatcher;

	public ProgressSplash(string title) {
		using var ready = new ManualResetEventSlim();

		this.thread = new Thread(() => this.RunThread(title, ready)) { IsBackground = true };
		this.thread.SetApartmentState(ApartmentState.STA);
		this.thread.Start();

		ready.Wait();
	}

	private void RunThread(string title, ManualResetEventSlim ready) {
		this.window = new ProgressWindow(title);
		this.window.Show();
		this.dispatcher = this.window.Dispatcher;
		ready.Set();
		Dispatcher.Run();
	}

	/// <summary>Safe to call from any thread. A non-positive <paramref name="total"/> shows an indeterminate bar.</summary>
	public void Report(int done, int total, string status) {
		this.dispatcher?.BeginInvoke(() => this.window?.SetProgress(done, total, status));
	}

	public void Close() {
		var dispatcher = this.dispatcher;
		if (dispatcher is null) {
			return;
		}

		dispatcher.Invoke(() => {
			this.window?.Close();
			dispatcher.InvokeShutdown();
		});

		this.thread.Join(TimeSpan.FromSeconds(2));
	}
}
