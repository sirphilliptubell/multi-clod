using System.Windows;

namespace MultiClod.App.Splash;

/// <summary>
/// A small borderless progress popup. Always constructed on its own dedicated thread - see
/// <see cref="ProgressSplash"/> - so it keeps animating while the main thread is busy/blocked.
/// </summary>
public partial class ProgressWindow : Window {
	public ProgressWindow(string title) {
		this.InitializeComponent();
		this.TitleText.Text = title;
	}

	public void SetProgress(int done, int total, string status) {
		this.StatusText.Text = status;
		if (total <= 0) {
			this.Bar.IsIndeterminate = true;
			return;
		}

		this.Bar.IsIndeterminate = false;
		this.Bar.Value = Math.Clamp((double)done / total, 0, 1);
	}
}
