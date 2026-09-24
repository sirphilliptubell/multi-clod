# src/MultiClod.Terminal.ConPty/Native/ProcessApi.cs

- ProcessApi · class · L9-L92 — internal static class ProcessApi
- STARTUPINFOEX · struct · L17-L22 — [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
- STARTUPINFO · struct · L24-L45 — [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
- PROCESS_INFORMATION · struct · L47-L54 — [StructLayout(LayoutKind.Sequential)]
- SECURITY_ATTRIBUTES · struct · L56-L62 — [StructLayout(LayoutKind.Sequential)]
- InitializeProcThreadAttributeList · method · L64-L67 — [DllImport("kernel32.dll", SetLastError = true)]
- UpdateProcThreadAttribute · method · L69-L73 — [DllImport("kernel32.dll", SetLastError = true)]
- CreateProcess · method · L78-L84 — [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
- DeleteProcThreadAttributeList · method · L86-L88 — [DllImport("kernel32.dll", SetLastError = true)]
- CloseHandle · method · L90-L91 — [DllImport("kernel32.dll", SetLastError = true)]
