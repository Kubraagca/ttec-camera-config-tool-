using System.Runtime.InteropServices;

namespace TtecCameraTool.Native;

internal static class TiandySdkConstants
{
    public const int RetSuccess = 0;
    public const int WcmLogonNotify = 7;
}

[StructLayout(LayoutKind.Sequential)]
internal struct EncoderInfo
{
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
    public byte[] cHostName;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
    public byte[] cEncoder;

    public int iRecvMode;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
    public byte[] cProxy;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
    public byte[] cFactoryID;

    public int iPort;
    public int iNvsType;
    public int iChanNum;
    public int iLogonState;
    public int iServerType;
}

internal static class FixedString
{
    public static string Read(byte[] buffer)
    {
        var zeroIndex = Array.IndexOf(buffer, (byte)0);
        var count = zeroIndex >= 0 ? zeroIndex : buffer.Length;
        return System.Text.Encoding.ASCII.GetString(buffer, 0, count).Trim();
    }
}
