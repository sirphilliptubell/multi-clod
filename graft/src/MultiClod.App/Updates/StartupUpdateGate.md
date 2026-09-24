# src/MultiClod.App/Updates/StartupUpdateGate.cs

- StartupUpdateGate · class · L9-L17 — public sealed class StartupUpdateGate
- BeginCheck · method · L12-L12 — public void BeginCheck() => this.gate.Reset();
- EndCheck · method · L14-L14 — public void EndCheck() => this.gate.Set();
- WaitForCheckToFinish · method · L16-L16 — public void WaitForCheckToFinish(int timeoutMs) => this.gate.Wait(timeoutMs);
