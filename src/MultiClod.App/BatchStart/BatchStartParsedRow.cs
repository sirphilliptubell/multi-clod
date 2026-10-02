namespace MultiClod.App.BatchStart;

internal sealed record BatchStartParsedRow(string SessionName, string Prompt, string Directory, string FromBranch, string ToBranch);
