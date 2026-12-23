using URemote.Core;

static class HostClientVersionTests
{
    public static void Run(Action<bool, string> check)
    {
        var expected = new HostClientVersion("4.52.2.4522", "4522");
        check(HostClientVersion.Current == expected, "host defaults to the verified official Windows release");
        foreach (var value in new string?[] { null, "", " ", "4.52.2", "4.52.2.0", "4.52.2.4522\r\n", "4.52.2.-1", "4.52.2.2147483648", "04.52.2.4522" })
            check(HostClientVersion.Resolve(true, value) == expected, "missing or invalid host version falls back as a complete pair");
        check(HostClientVersion.Resolve(true, "4.42.0.2770") == new HostClientVersion("4.42.0.2770", "2770"),
            "Windows version override derives its code from the full version");
        check(HostClientVersion.Resolve(false, "4.52.2.4522") == new HostClientVersion("4.52.0", "4520"),
            "Windows version override preserves the macOS host profile");
    }

    public static void CheckHeaders(HttpRequestMessage request)
    {
        if (request.Headers.GetValues("X-Param-VN").Single() != "4.52.2.4522"
            || request.Headers.GetValues("X-Param-VC").Single() != "4522")
            throw new Exception("Host API request did not use the centralized version pair.");
    }
}
