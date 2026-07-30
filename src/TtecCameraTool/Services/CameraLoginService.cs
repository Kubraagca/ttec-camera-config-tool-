using TtecCameraTool.Models;
using TtecCameraTool.Native;

namespace TtecCameraTool.Services;

public sealed class CameraLoginService : IDisposable
{
    private readonly TiandySdkService _sdkService;
    private int _currentLogonId = -1;
    private string _currentIp = string.Empty;

    public CameraLoginService(TiandySdkService sdkService)
    {
        _sdkService = sdkService;
    }

    public event Action<string>? LogProduced;

    public bool IsLoggedIn => _currentLogonId >= 0;

    public int CurrentLogonId => _currentLogonId;

    public async Task<LoginResult> LoginAsync(string ip, int port, string username, string password)
    {
        EnsureSdkStarted();

        if (_currentLogonId >= 0)
        {
            await LogoutAsync();
        }

        var logonId = TiandySdkNative.NetClient_Logon(string.Empty, ip, username, password, string.Empty, port);
        Log($"NetClient_Logon({ip}:{port}) => ret={logonId}, lastError={TiandySdkNative.NetClient_GetLastError()}");
        if (logonId < 0)
        {
            return new LoginResult(false, logonId, TiandySdkNative.NetClient_GetLastError(), new CameraDeviceInfo());
        }

        _currentLogonId = logonId;
        _currentIp = ip;

        var finalStatus = await WaitForLogonStatusAsync(logonId);
        var info = await ReadDeviceInfoAsync(logonId, ip, port);
        info.LoginStatusText = $"LogonId={logonId}, Status={finalStatus}";

        return new LoginResult(true, logonId, TiandySdkNative.NetClient_GetLastError(), info);
    }

    public async Task<CameraDeviceInfo> ReloadDeviceInfoAsync()
    {
        if (_currentLogonId < 0)
        {
            return new CameraDeviceInfo();
        }

        return await ReadDeviceInfoAsync(_currentLogonId, _currentIp, 3000);
    }

    public Task LogoutAsync()
    {
        if (_currentLogonId < 0)
        {
            return Task.CompletedTask;
        }

        var ret = TiandySdkNative.NetClient_Logoff(_currentLogonId);
        Log($"NetClient_Logoff({_currentLogonId}) => ret={ret}, lastError={TiandySdkNative.NetClient_GetLastError()}");
        _currentLogonId = -1;
        _currentIp = string.Empty;
        return Task.CompletedTask;
    }

    private static async Task<int> WaitForLogonStatusAsync(int logonId)
    {
        var finalStatus = -1;
        for (var i = 0; i < 8; i++)
        {
            finalStatus = TiandySdkNative.NetClient_GetLogonStatus(logonId);
            await Task.Delay(250);
        }

        return finalStatus;
    }

    private async Task<CameraDeviceInfo> ReadDeviceInfoAsync(int logonId, string ip, int port)
    {
        var deviceInfo = new CameraDeviceInfo
        {
            ConnectionSummary = $"{ip}:{port}"
        };

        await Task.Yield();

        var encoderInfo = new EncoderInfo
        {
            cHostName = new byte[32],
            cEncoder = new byte[16],
            cProxy = new byte[16],
            cFactoryID = new byte[32]
        };

        var devInfoRet = TiandySdkNative.NetClient_GetDevInfo(logonId, ref encoderInfo);
        Log($"NetClient_GetDevInfo({logonId}) => ret={devInfoRet}, lastError={TiandySdkNative.NetClient_GetLastError()}");

        if (devInfoRet == TiandySdkConstants.RetSuccess)
        {
            deviceInfo.Model = FixedString.Read(encoderInfo.cHostName);
            deviceInfo.SerialNumber = FixedString.Read(encoderInfo.cFactoryID);
            deviceInfo.SdkPort = encoderInfo.iPort;
            deviceInfo.ChannelCount = encoderInfo.iChanNum;
            deviceInfo.ConnectionSummary = $"IP={ip}, RecvMode={encoderInfo.iRecvMode}, ServerType={encoderInfo.iServerType}";
        }

        var httpPort = 0;
        var httpRet = TiandySdkNative.NetClient_GetHTTPPort(logonId, ref httpPort);
        Log($"NetClient_GetHTTPPort({logonId}) => ret={httpRet}, lastError={TiandySdkNative.NetClient_GetLastError()}");
        if (httpRet == TiandySdkConstants.RetSuccess)
        {
            deviceInfo.HttpPort = httpPort;
        }

        return deviceInfo;
    }

    private void EnsureSdkStarted()
    {
        if (!_sdkService.IsStarted)
        {
            _sdkService.Start();
        }
    }

    private void Log(string message)
    {
        LogProduced?.Invoke($"{DateTime.Now:HH:mm:ss} [login] {message}");
    }

    public void Dispose()
    {
        if (_currentLogonId >= 0)
        {
            TiandySdkNative.NetClient_Logoff(_currentLogonId);
            _currentLogonId = -1;
        }
    }
}

public sealed record LoginResult(bool Success, int LogonId, int LastError, CameraDeviceInfo DeviceInfo);
