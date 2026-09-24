# src/MultiClod.App/Activation/ActivationRequest.cs

- ActivationRequestKind · enum · L7-L11 — public enum ActivationRequestKind
- ActivationRequest · class · L20-L25 — public readonly record struct ActivationRequest(ActivationRequestKind Kind, string Payload)
- FromHere · method · L22-L22 — public static ActivationRequest FromHere(string directory) => new(ActivationRequestKind.FromHere, directory);
- Deeplink · method · L24-L24 — public static ActivationRequest Deeplink(string source) => new(ActivationRequestKind.Deeplink, source);
