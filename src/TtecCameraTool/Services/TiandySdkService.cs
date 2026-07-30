using TtecCameraTool.Native;

namespace TtecCameraTool.Services;

public sealed class TiandySdkService : IDisposable
{
    private readonly TiandySdkNative.MainNotifyV4 _notifyCallback;
    private readonly List<string> _notifyLog = new();
    private bool _started;

    public TiandySdkService()
    {
        _notifyCallback = OnSdkNotify;
    }

    public event Action<string>? LogProduced;

    public bool IsStarted => _started;

    public IReadOnlyList<string> NotifyLog => _notifyLog;

    public string StatusText => _started ? "SDK Running" : "SDK Offline";

    public void Start()
    {
        if (_started)
        {
            return;
        }

        var startupRet = TiandySdkNative.NetClient_Startup_V4(0, 0, 0);
        Log($"NetClient_Startup_V4 => ret={startupRet}, lastError={TiandySdkNative.NetClient_GetLastError()}");
        if (startupRet != TiandySdkConstants.RetSuccess)
        {
            throw new InvalidOperationException("Tiandy SDK startup failed.");
        }

        var notifyRet = TiandySdkNative.NetClient_SetNotifyFunction_V4(
            _notifyCallback,
            IntPtr.Zero,
            IntPtr.Zero,
            IntPtr.Zero,
            IntPtr.Zero);

        Log($"NetClient_SetNotifyFunction_V4 => ret={notifyRet}, lastError={TiandySdkNative.NetClient_GetLastError()}");
        if (notifyRet != TiandySdkConstants.RetSuccess)
        {
            TiandySdkNative.NetClient_Cleanup();
            throw new InvalidOperationException("Tiandy SDK callback registration failed.");
        }

        _started = true;
        Log("SDK started and callbacks registered.");
    }

    private void OnSdkNotify(int logonId, long wParam, IntPtr lParam, IntPtr user)
    {
        var line = $"Notify: logonId={logonId}, wParam={wParam}, lParam=0x{lParam.ToInt64():X}";
        _notifyLog.Add(line);
        Log(line);
    }

    private void Log(string message)
    {
        LogProduced?.Invoke($"{DateTime.Now:HH:mm:ss} [sdk] {message}");
    }

    public void Dispose()
    {
        if (!_started)
        {
            return;
        }

        TiandySdkNative.NetClient_Cleanup();
        _started = false;
    }
}
