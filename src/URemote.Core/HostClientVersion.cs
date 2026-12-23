using System.Globalization;

namespace URemote.Core;

public sealed record HostClientVersion(string Name, string Code)
{
    // Official UU Remote version identifiers are centralized in UuVersions.
    // UREMOTE_HOST_VERSION overrides the full Windows version at startup; its revision is the code.
    public static HostClientVersion Current { get; } = Resolve(HostWirePlatform.Windows,
        Environment.GetEnvironmentVariable("UREMOTE_HOST_VERSION"));

    public static HostClientVersion Resolve(bool windows, string? version)
    {
        if (!windows) return new(UuVersions.MacHostName, UuVersions.MacHostCode);
        if (!string.IsNullOrWhiteSpace(version) && Version.TryParse(version, out var parsed)
            && parsed.Revision > 0 && parsed.ToString(4) == version)
            return new(version, parsed.Revision.ToString(CultureInfo.InvariantCulture));
        return new(UuVersions.WindowsHostName, UuVersions.WindowsHostCode);
    }
}
