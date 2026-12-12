using System.Text.Json;

namespace RiktigRefactor.CSharp.Tool;

/// <summary>Whether npm has a newer version of this tool, by the rules of npm/newer-version.js.</summary>
public static partial class NewerVersion
{
    /// <summary>The newest of the tags that apply to <paramref name="installedVersion"/> that is newer than it, or null.</summary>
    public static Release? Of(string installedVersion, IReadOnlyDictionary<string, string> distTags)
    {
        List<string> tagsToCompare = ["latest"];
        if (Parse(installedVersion)?.IsPrerelease == true)
        {
            tagsToCompare.Add("next");
        }

        Release? newest = null;
        foreach (var tag in tagsToCompare)
        {
            if (distTags.TryGetValue(tag, out var version) && IsNewer(version, installedVersion) && (newest is null || IsNewer(version, newest.Version)))
            {
                newest = new Release(tag, version);
            }
        }

        return newest;
    }

    /// <summary>The npm launcher skips its check under these conditions, and so does <c>doctor</c>.</summary>
    public static string? ReasonToSkip(string installedVersion, Func<string, string?> getVariable)
    {
        foreach (var name in new[] { "CI", "NO_UPDATE_NOTIFIER", "RIKTIG_NO_UPDATE_CHECK" })
        {
            if (!string.IsNullOrEmpty(getVariable(name)))
            {
                return $"{name} is set";
            }
        }

        return installedVersion == "0.0.0" ? "this is a build from source (version 0.0.0)" : null;
    }

    /// <summary>Asks the registry for the package's dist-tags. Throws when it can't be reached or answers badly.</summary>
    public static async Task<IReadOnlyDictionary<string, string>> FetchDistTagsAsync(string packageName, Func<string, string?> getVariable, CancellationToken cancellationToken)
    {
        var registry = getVariable("npm_config_registry") is { Length: > 0 } configured ? configured : "https://registry.npmjs.org/";
        registry = registry.TrimEnd('/') + "/";
        using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
        using var response = await client.GetAsync(new Uri($"{registry}-/package/{packageName}/dist-tags"), cancellationToken).ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException($"registry answered {(int)response.StatusCode}");
        }

        using var body = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false), cancellationToken: cancellationToken).ConfigureAwait(false);
        return body.RootElement.ValueKind == JsonValueKind.Object
            ? body.RootElement.EnumerateObject().Where(tag => tag.Value.ValueKind == JsonValueKind.String).ToDictionary(tag => tag.Name, tag => tag.Value.GetString()!)
            : throw new HttpRequestException("registry answered no dist-tags");
    }

    [System.Text.RegularExpressions.GeneratedRegex(@"^(\d+)\.(\d+)\.(\d+)(?:-main\.(\d+))?$")]
    private static partial System.Text.RegularExpressions.Regex VersionPattern();

    static Parsed? Parse(string text)
    {
        var match = VersionPattern().Match(text);
        if (!match.Success)
        {
            return null;
        }

        var prerelease = match.Groups[4];
        return new Parsed(Number(match.Groups[1]), Number(match.Groups[2]), Number(match.Groups[3]), prerelease.Success, prerelease.Success ? Number(prerelease) : 0);
    }

    static int Number(System.Text.RegularExpressions.Group group) => int.Parse(group.Value, System.Globalization.CultureInfo.InvariantCulture);

    static bool IsNewer(string candidateText, string installedText)
    {
        if (Parse(candidateText) is not { } candidate || Parse(installedText) is not { } installed)
        {
            return false;
        }

        if (candidate.Major != installed.Major)
        {
            return candidate.Major > installed.Major;
        }

        if (candidate.Minor != installed.Minor)
        {
            return candidate.Minor > installed.Minor;
        }

        if (candidate.Patch != installed.Patch)
        {
            return candidate.Patch > installed.Patch;
        }

        return candidate.IsPrerelease != installed.IsPrerelease ? installed.IsPrerelease : candidate.PrereleaseNumber > installed.PrereleaseNumber;
    }

    [System.Text.RegularExpressions.GeneratedRegex(@"^(\d+)\.(\d+)\.(\d+)(?:-main\.(\d+))?$")]
    private static partial System.Text.RegularExpressions.Regex MyRegex();

    public record Release(string Tag, string Version);

    record Parsed(int Major, int Minor, int Patch, bool IsPrerelease, int PrereleaseNumber);
}
