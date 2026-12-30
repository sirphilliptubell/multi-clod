namespace MultiClod.App.Deeplink;

/// <summary>
/// The user declined to follow a redirect to another server, which ends the import. Not a
/// DeeplinkImportException, because there is nothing to report back to the person who chose it.
/// </summary>
internal sealed class DeeplinkDeclinedException : Exception
{
    public DeeplinkDeclinedException()
        : base("The user declined the redirect.")
    {
    }
}
