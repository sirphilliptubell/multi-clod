using System.Text.Json;
using System.Text.Json.Nodes;

namespace MultiClod.App.ClaudeSettings;

/// <summary>
/// What Claude adds to commits and pull requests: the attribution setting's three parts, combined
/// with the two other ways a file can turn them off - "attribution": false, and the deprecated
/// "includeCoAuthoredBy": false, which only counts while neither text is set.
/// </summary>
internal sealed record ClaudeAttribution
{
    public const string Key = "attribution";

    private const string CommitKey = "commit";
    private const string PullRequestKey = "pr";
    private const string SessionLinkKey = "sessionUrl";
    private const string DeprecatedKey = "includeCoAuthoredBy";

    /// <summary>The whole attribution value when it's neither an object nor false, so none of the parts can be read.</summary>
    public string? InvalidJson { get; private init; }

    private string? Commit { get; init; }

    private string? PullRequest { get; init; }

    private string? SessionLink { get; init; }

    public static ClaudeAttribution Read(JsonObject root)
    {
        var creditOff = ClaudeSettingJson.FromText(string.Empty);
        if (root.TryGetPropertyValue(Key, out var node) && node is not JsonObject)
        {
            return IsFalse(node)
                ? new ClaudeAttribution { Commit = creditOff, PullRequest = creditOff, SessionLink = ClaudeSettingJson.False }
                : new ClaudeAttribution { InvalidJson = ClaudeSettingJson.FromNode(node) };
        }

        var parts = node as JsonObject;
        var isCreditOff = IsDeprecatedFormInEffect(root, parts);
        return new ClaudeAttribution
        {
            Commit = isCreditOff ? creditOff : ReadPart(parts, CommitKey),
            PullRequest = isCreditOff ? creditOff : ReadPart(parts, PullRequestKey),
            SessionLink = ReadPart(parts, SessionLinkKey),
        };
    }

    public ClaudeChoice Resolve(ClaudeChoiceSetting part) =>
        this.InvalidJson is { } invalid ? ClaudeChoiceSetting.Unrecognized(invalid) : part.Resolve(this.Get(part));

    /// <summary>
    /// Sets one part (null removes it), first spelling out the other ways of turning things off as
    /// individual parts, so the rest keep their effect. Returns whether anything changed.
    /// </summary>
    public static bool Edit(JsonObject root, ClaudeChoiceSetting part, string? json)
    {
        var current = Read(root);
        if (current.InvalidJson is null && current.Get(part) == json)
        {
            return false;
        }

        root.TryGetPropertyValue(Key, out var node);
        if (node is not JsonObject parts)
        {
            // Never written back as false: Claude Code before v2.1.281 rejects the entire file then.
            parts = new JsonObject();
            if (IsFalse(node))
            {
                parts[CommitKey] = string.Empty;
                parts[PullRequestKey] = string.Empty;
                parts[SessionLinkKey] = false;
            }

            root[Key] = parts;
        }

        if (IsDeprecatedFormInEffect(root, parts))
        {
            parts[CommitKey] = string.Empty;
            parts[PullRequestKey] = string.Empty;
        }

        // Even if it had no effect so far, it could gain one once a text is removed.
        if (root.TryGetPropertyValue(DeprecatedKey, out var deprecated) && IsFalse(deprecated))
        {
            root.Remove(DeprecatedKey);
        }

        if (json is null)
        {
            parts.Remove(GetPartKey(part));
        }
        else
        {
            parts[GetPartKey(part)] = JsonNode.Parse(json);
        }

        if (parts.Count == 0)
        {
            root.Remove(Key);
        }

        return true;
    }

    private static bool IsDeprecatedFormInEffect(JsonObject root, JsonObject? parts) =>
        root.TryGetPropertyValue(DeprecatedKey, out var deprecated)
        && IsFalse(deprecated)
        && parts?.ContainsKey(CommitKey) != true
        && parts?.ContainsKey(PullRequestKey) != true;

    private static bool IsFalse(JsonNode? node) => node?.GetValueKind() == JsonValueKind.False;

    private static string? ReadPart(JsonObject? parts, string key) =>
        parts is not null && parts.TryGetPropertyValue(key, out var node) ? ClaudeSettingJson.FromNode(node) : null;

    private static string GetPartKey(ClaudeChoiceSetting part) => part.Key[(Key.Length + 1)..];

    private string? Get(ClaudeChoiceSetting part) => GetPartKey(part) switch
    {
        CommitKey => this.Commit,
        PullRequestKey => this.PullRequest,
        SessionLinkKey => this.SessionLink,
        _ => throw new ArgumentException($"{part.Key} isn't a part of attribution.", nameof(part)),
    };
}
