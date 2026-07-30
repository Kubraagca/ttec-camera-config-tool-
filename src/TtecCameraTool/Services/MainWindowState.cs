using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using TtecCameraTool.Models;

namespace TtecCameraTool.Services;

public sealed class MainWindowState : INotifyPropertyChanged
{
    private readonly TiandySdkService _sdkService;
    private readonly DiscoveryService _discoveryService;
    private readonly CameraLoginService _cameraLoginService;
    private readonly NetworkConfigService _networkConfigService;
    private readonly PreviewService _previewService;
    private readonly StringBuilder _logBuilder = new();

    private CameraDiscoveryItem? _selectedDevice;
    private CameraDeviceInfo _deviceInfo = new();
    private string _headerStatus = "SDK not started";
    private string _loginIp = "192.168.1.223";
    private string _loginPort = "3000";
    private string _loginUsername = "admin";
    private string _loginPassword = string.Empty;
    private string _discoverySummary = "Ready";
    private string _sessionSummary = "No session yet.";

    public MainWindowState(
        TiandySdkService sdkService,
        DiscoveryService discoveryService,
        CameraLoginService cameraLoginService,
        NetworkConfigService networkConfigService,
        PreviewService previewService)
    {
        _sdkService = sdkService;
        _discoveryService = discoveryService;
        _cameraLoginService = cameraLoginService;
        _networkConfigService = networkConfigService;
        _previewService = previewService;

        _sdkService.LogProduced += AppendLog;
        _cameraLoginService.LogProduced += AppendLog;

        Devices = new ObservableCollection<CameraDiscoveryItem>();

        _sdkService.Start();
        HeaderStatus = _sdkService.StatusText;
        SessionSummary = $"{_networkConfigService.Summary} {_previewService.Summary}";
        _ = RefreshDevicesAsync();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public ObservableCollection<CameraDiscoveryItem> Devices { get; }

    public CameraDiscoveryItem? SelectedDevice
    {
        get => _selectedDevice;
        set
        {
            if (SetField(ref _selectedDevice, value))
            {
                if (value is not null)
                {
                    LoginIp = value.IpAddress;
                    LoginPort = value.SdkPort.ToString();
                }
            }
        }
    }

    public CameraDeviceInfo DeviceInfo
    {
        get => _deviceInfo;
        private set => SetField(ref _deviceInfo, value);
    }

    public string HeaderStatus
    {
        get => _headerStatus;
        private set => SetField(ref _headerStatus, value);
    }

    public string LoginIp
    {
        get => _loginIp;
        set => SetField(ref _loginIp, value);
    }

    public string LoginPort
    {
        get => _loginPort;
        set => SetField(ref _loginPort, value);
    }

    public string LoginUsername
    {
        get => _loginUsername;
        set => SetField(ref _loginUsername, value);
    }

    public string LoginPassword
    {
        get => _loginPassword;
        set => SetField(ref _loginPassword, value);
    }

    public string DiscoverySummary
    {
        get => _discoverySummary;
        private set => SetField(ref _discoverySummary, value);
    }

    public string SessionSummary
    {
        get => _sessionSummary;
        private set => SetField(ref _sessionSummary, value);
    }

    public string LogText
    {
        get => _logBuilder.ToString();
        private set
        {
            _logBuilder.Clear();
            _logBuilder.Append(value);
            OnPropertyChanged();
        }
    }

    public async Task RefreshDevicesAsync()
    {
        Devices.Clear();
        foreach (var device in await _discoveryService.GetDevicesAsync())
        {
            Devices.Add(device);
        }

        SelectedDevice = Devices.FirstOrDefault();
        DiscoverySummary = _discoveryService.GetSummary();
        AppendLog($"{DateTime.Now:HH:mm:ss} [ui] Device list refreshed.");
    }

    public void UseExpectedDevice()
    {
        SelectedDevice = Devices.FirstOrDefault();
        AppendLog($"{DateTime.Now:HH:mm:ss} [ui] Expected camera selected.");
    }

    public async Task LoginAsync()
    {
        HeaderStatus = "Connecting";
        SessionSummary = "Login in progress. Waiting for SDK logon status stabilization.";

        if (!int.TryParse(LoginPort, out var port))
        {
            AppendLog($"{DateTime.Now:HH:mm:ss} [ui] Invalid SDK port.");
            HeaderStatus = "Invalid port";
            return;
        }

        var result = await _cameraLoginService.LoginAsync(LoginIp, port, LoginUsername, LoginPassword);
        if (!result.Success)
        {
            DeviceInfo = new CameraDeviceInfo
            {
                LoginStatusText = $"Failed, lastError={result.LastError}",
                ConnectionSummary = $"{LoginIp}:{port}"
            };
            HeaderStatus = "Login failed";
            SessionSummary = "Camera login failed. Check credentials, camera reachability and SDK DLL set.";
            return;
        }

        DeviceInfo = MergeDiscoveryIntoDeviceInfo(result.DeviceInfo, SelectedDevice);
        HeaderStatus = "Logged in";
        SessionSummary = $"Connected with LogonId={result.LogonId}. Network config writes stay disabled until SDK command verification is completed.";
    }

    public async Task LogoutAsync()
    {
        await _cameraLoginService.LogoutAsync();
        DeviceInfo = new CameraDeviceInfo();
        HeaderStatus = _sdkService.StatusText;
        SessionSummary = "Session closed.";
    }

    public async Task ReloadInfoAsync()
    {
        if (!_cameraLoginService.IsLoggedIn)
        {
            AppendLog($"{DateTime.Now:HH:mm:ss} [ui] Reload skipped, no active session.");
            return;
        }

        var info = await _cameraLoginService.ReloadDeviceInfoAsync();
        DeviceInfo = MergeDiscoveryIntoDeviceInfo(info, SelectedDevice);
        HeaderStatus = "Info refreshed";
        SessionSummary = "Device info reloaded from SDK.";
    }

    private static CameraDeviceInfo MergeDiscoveryIntoDeviceInfo(CameraDeviceInfo deviceInfo, CameraDiscoveryItem? selectedDevice)
    {
        if (selectedDevice is null)
        {
            return deviceInfo;
        }

        if (string.IsNullOrWhiteSpace(deviceInfo.Model) || deviceInfo.Model == "-")
        {
            deviceInfo.Model = selectedDevice.Model;
        }

        if (string.IsNullOrWhiteSpace(deviceInfo.SerialNumber) || deviceInfo.SerialNumber == "-")
        {
            deviceInfo.SerialNumber = selectedDevice.SerialNumber;
        }

        if (string.IsNullOrWhiteSpace(deviceInfo.MacAddress) || deviceInfo.MacAddress == "-")
        {
            deviceInfo.MacAddress = selectedDevice.MacAddress;
        }

        if (deviceInfo.SdkPort == 0)
        {
            deviceInfo.SdkPort = selectedDevice.SdkPort;
        }

        if (deviceInfo.ChannelCount == 0)
        {
            deviceInfo.ChannelCount = selectedDevice.VideoChannelCount;
        }

        return deviceInfo;
    }

    private void AppendLog(string line)
    {
        _logBuilder.AppendLine(line);
        OnPropertyChanged(nameof(LogText));
    }

    private bool SetField<T>(ref T field, T value, [CallerMemberName] string propertyName = "")
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false;
        }

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    private void OnPropertyChanged([CallerMemberName] string propertyName = "")
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
