# src/MultiClod.App/App.xaml.cs

- App · class · L23-L271 — public partial class App : Application
- Main · method · L37-L53 — [STAThread]
- ActivationRequests · variable · L63-L63 — public ActivationRequestQueue ActivationRequests { get; } = new();
- UpdateCoordinator · variable · L70-L70 — public AppUpdateCoordinator? UpdateCoordinator => this.updateCoordinator;
- OnStartup · method · L72-L151 — protected override void OnStartup(StartupEventArgs e)
- OnExit · method · L153-L158 — protected override void OnExit(ExitEventArgs e)
- OnDispatcherUnhandledException · method · L160-L164 — private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
- OnAppDomainUnhandledException · method · L166-L168 — private static void OnAppDomainUnhandledException(object? sender, UnhandledExceptionEventArgs e)
- HandleCrash · method · L170-L182 — private static void HandleCrash(AppUpdateCoordinator? coordinator)
- ParseActivationArgument · method · L187-L197 — private static ActivationRequest? ParseActivationArgument(string[] args)
- SendToRunningInstance · method · L203-L215 — private static void SendToRunningInstance(ActivationRequest? request)
- EncodeActivationRequest · method · L217-L224 — private static string EncodeActivationRequest(ActivationRequest? request)
- DecodeActivationRequest · method · L226-L243 — private static ActivationRequest? DecodeActivationRequest(string? line)
- RunPipeServerAsync · method · L245-L270 — private async Task RunPipeServerAsync(CancellationToken cancellationToken)
