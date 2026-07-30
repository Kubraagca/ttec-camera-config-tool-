using System.Windows;
using TtecCameraTool.Services;

namespace TtecCameraTool;

public partial class App : Application
{
    private TiandySdkService? _sdkService;
    private CameraLoginService? _cameraLoginService;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        _sdkService = new TiandySdkService();
        var discoveryService = new DiscoveryService();
        _cameraLoginService = new CameraLoginService(_sdkService);
        var networkConfigService = new NetworkConfigService();
        var previewService = new PreviewService();

        var state = new MainWindowState(
            _sdkService,
            discoveryService,
            _cameraLoginService,
            networkConfigService,
            previewService);

        var mainWindow = new MainWindow(state);
        MainWindow = mainWindow;
        mainWindow.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _cameraLoginService?.Dispose();
        _sdkService?.Dispose();
        base.OnExit(e);
    }
}
