# src/MultiClod.App/App.xaml.cs

- App · class · L24-L280 — public partial class App : Application
- Main · method · L38-L54 — [STAThread]
- ActivationRequests · variable · L64-L64 — public ActivationRequestQueue ActivationRequests { get; } = new();
- UpdateCoordinator · variable · L71-L71 — public AppUpdateCoordinator? UpdateCoordinator => this.updateCoordinator;
- GitServices · variable · L78-L78 — internal GitServices GitServices { get; } = GitServices.CreateDefault();
- OnStartup · method · L80-L159 — protected override void OnStartup(StartupEventArgs e)
- OnExit · method · L161-L167 — protected override void OnExit(ExitEventArgs e)
- OnDispatcherUnhandledException · method · L169-L173 — private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
- OnAppDomainUnhandledException · method · L175-L177 — private static void OnAppDomainUnhandledException(object? sender, UnhandledExceptionEventArgs e)
- HandleCrash · method · L179-L191 — private static void HandleCrash(AppUpdateCoordinator? coordinator)
- ParseActivationArgument · method · L196-L206 — private static ActivationRequest? ParseActivationArgument(string[] args)
- SendToRunningInstance · method · L212-L224 — private static void SendToRunningInstance(ActivationRequest? request)
- EncodeActivationRequest · method · L226-L233 — private static string EncodeActivationRequest(ActivationRequest? request)
- DecodeActivationRequest · method · L235-L252 — private static ActivationRequest? DecodeActivationRequest(string? line)
- RunPipeServerAsync · method · L254-L279 — private async Task RunPipeServerAsync(CancellationToken cancellationToken)
