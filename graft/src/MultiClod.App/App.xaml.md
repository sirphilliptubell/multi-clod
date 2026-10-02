# src/MultiClod.App/App.xaml.cs

- App · class · L24-L251 — public partial class App : Application
- Main · method · L38-L54 — [STAThread]
- ActivationRequests · variable · L64-L64 — public ActivationRequestQueue ActivationRequests { get; } = new();
- UpdateCoordinator · variable · L71-L71 — public AppUpdateCoordinator? UpdateCoordinator => this.updateCoordinator;
- GitServices · variable · L78-L78 — internal GitServices GitServices { get; } = GitServices.CreateDefault();
- OnStartup · method · L80-L159 — protected override void OnStartup(StartupEventArgs e)
- OnExit · method · L161-L167 — protected override void OnExit(ExitEventArgs e)
- OnDispatcherUnhandledException · method · L169-L173 — private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
- OnAppDomainUnhandledException · method · L175-L177 — private static void OnAppDomainUnhandledException(object? sender, UnhandledExceptionEventArgs e)
- HandleCrash · method · L179-L191 — private static void HandleCrash(AppUpdateCoordinator? coordinator)
- ParseActivationArgument · method · L198-L208 — private static ActivationRequest? ParseActivationArgument(string[] args)
- SendToRunningInstance · method · L211-L223 — private static void SendToRunningInstance(ActivationRequest? request)
- RunPipeServerAsync · method · L225-L250 — private async Task RunPipeServerAsync(CancellationToken cancellationToken)
