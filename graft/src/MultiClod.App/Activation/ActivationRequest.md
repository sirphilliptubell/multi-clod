# src/MultiClod.App/Activation/ActivationRequest.cs

- ActivationRequestKind · enum · L7-L11 — public enum ActivationRequestKind
- ActivationRequest · class · L21-L26 — public readonly record struct ActivationRequest(ActivationRequestKind Kind, string Payload)
- FromHere · method · L23-L23 — public static ActivationRequest FromHere(string directory) => new(ActivationRequestKind.FromHere, directory);
- UrlLink · method · L25-L25 — public static ActivationRequest UrlLink(string url) => new(ActivationRequestKind.UrlLink, url);
