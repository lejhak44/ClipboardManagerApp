using System.Reflection;

namespace ClipboardManager.Services;

/// <summary>Facts about this build, read from the assembly attributes that Directory.Build.props sets.</summary>
public static class AppInfo
{
    private static readonly Assembly s_assembly = typeof(AppInfo).Assembly;

    /// <summary>The release version, e.g. "1.0.0".</summary>
    public static string Version { get; } =
        CleanVersion(s_assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion);

    /// <summary>The project's GitHub address, or "" when the build has none.</summary>
    public static string RepositoryUrl { get; } =
        s_assembly.GetCustomAttributes<AssemblyMetadataAttribute>().FirstOrDefault(a => a.Key == "RepositoryUrl")?.Value ?? "";

    /// <summary>True when <see cref="RepositoryUrl"/> is a real https address, not the YOUR-USERNAME placeholder.</summary>
    public static bool HasRepositoryUrl => IsRealUrl(RepositoryUrl);

    /// <summary>Drops build metadata such as a "+commit" suffix: "1.0.0+abc123" becomes "1.0.0".</summary>
    public static string CleanVersion(string? informationalVersion) =>
        string.IsNullOrWhiteSpace(informationalVersion) ? "0.0.0" : informationalVersion.Split('+')[0];

    public static bool IsRealUrl(string? url) =>
        Uri.TryCreate(url, UriKind.Absolute, out var uri) &&
        uri.Scheme == Uri.UriSchemeHttps &&
        !url!.Contains("YOUR-USERNAME", StringComparison.OrdinalIgnoreCase);
}
