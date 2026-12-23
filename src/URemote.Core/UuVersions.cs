namespace URemote.Core;

/// <summary>
/// Single source of truth for the emulated official NetEase UU Remote ("UU远程") version
/// identifiers. Latest official releases as published on https://uuyc.163.com/download/
/// (checked 2026-12-23): Windows 4.52.2 (2026-12-21), macOS/iOS/Android 4.52.0,
/// HarmonyOS 4.50.1, Android TV 3.5.0.
///
/// NetEase only publishes three version components. For the host platforms the trailing
/// code (X-Param-VC) is derived from the published digits because the official installer
/// build number is not exposed publicly; it participates only in the signed request headers
/// (the server validates the HMAC, which is self-consistent), so it does not affect protocol
/// interoperability. Replace it if an official installer filename (e.g.
/// UURemote_Setup_4.52.2.xxxx_..._gwqd.exe) becomes available.
/// </summary>
public static class UuVersions
{
    // Windows (and Linux-as-Windows) host 被控 identity. Real Windows clients report a
    // four-part version (e.g. the previous 4.48.0.5446); 4.52.2 is the official release.
    public const string WindowsHostName = "4.52.2.4522";
    public const string WindowsHostCode = "4522";

    // macOS host 被控 identity. macOS publishes a three-part version.
    public const string MacHostName = "4.52.0";
    public const string MacHostCode = "4520";

    // Controller 主控 identity, modelled as the Android app com.netease.uuremote (arm64).
    // The version code uses the app scheme: 4.52.0 -> 452000 (version digits + "00").
    public const string ControllerName = "4.52.0";
    public const string ControllerCode = "452000";

    // Client version reported in the WebRTC connect options sent to the remote host.
    public const string ConnectClientVersion = "4.52.0";

    // Streamer / SFU signalling protocol version. This is a separate axis from the app
    // version; no public release changed it, so it is left unchanged.
    public const string StreamerVersion = "V4.5.3";
}
