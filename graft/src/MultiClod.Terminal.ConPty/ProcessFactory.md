# src/MultiClod.Terminal.ConPty/ProcessFactory.cs

- ProcessFactory · class · L15-L120 — internal static class ProcessFactory
- Start · method · L17-L22 — internal static Win32Process Start(string commandLine, string workingDirectory, IntPtr attributes, IntPtr hPC)
- ConfigureProcessThread · method · L24-L66 — private static STARTUPINFOEX ConfigureProcessThread(IntPtr hPC, IntPtr attributes)
- RunProcess · method · L68-L101 — private static PROCESS_INFORMATION RunProcess(ref STARTUPINFOEX startupInfo, string commandLine, string workingDirectory)
- BuildEnvironmentBlock · method · L109-L119 — private static IntPtr BuildEnvironmentBlock()
