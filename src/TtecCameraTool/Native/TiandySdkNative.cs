using System.Runtime.InteropServices;

namespace TtecCameraTool.Native;

internal static class TiandySdkNative
{
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void MainNotifyV4(int logonId, long wParam, IntPtr lParam, IntPtr user);

    [DllImport("NVSSDK.dll")]
    public static extern int NetClient_Startup_V4(int serverPort, int clientPort, int wnd);

    [DllImport("NVSSDK.dll")]
    public static extern int NetClient_Cleanup();

    [DllImport("NVSSDK.dll")]
    public static extern int NetClient_SetNotifyFunction_V4(
        MainNotifyV4 mainNotify,
        IntPtr alarmNotify,
        IntPtr paraNotify,
        IntPtr comNotify,
        IntPtr proxyNotify);

    [DllImport("NVSSDK.dll", CharSet = CharSet.Ansi)]
    public static extern int NetClient_Logon(
        string proxy,
        string ip,
        string userName,
        string password,
        string productId,
        int port);

    [DllImport("NVSSDK.dll")]
    public static extern int NetClient_Logoff(int logonId);

    [DllImport("NVSSDK.dll")]
    public static extern int NetClient_GetLogonStatus(int logonId);

    [DllImport("NVSSDK.dll")]
    public static extern int NetClient_GetDevInfo(int logonId, ref EncoderInfo encoderInfo);

    [DllImport("NVSSDK.dll")]
    public static extern int NetClient_GetHTTPPort(int logonId, ref int port);

    [DllImport("NVSSDK.dll")]
    public static extern int NetClient_GetLastError();
}
