# src/MultiClod.App/EnvironmentVariables/ClaudeEnvironmentVariable.cs

- ClaudeEnvironmentVariable · class · L7-L10 — public sealed record ClaudeEnvironmentVariable(string Key, string Value, EnvironmentVariableSource Source)
- IsSecretLike · variable · L9-L9 — public bool IsSecretLike => ClaudeEnvVarNames.IsSecretLike(this.Key);
