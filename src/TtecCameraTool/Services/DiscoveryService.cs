using TtecCameraTool.Models;

namespace TtecCameraTool.Services;

public sealed class DiscoveryService
{
    public Task<IReadOnlyList<CameraDiscoveryItem>> GetDevicesAsync()
    {
        IReadOnlyList<CameraDiscoveryItem> devices =
        [
            new CameraDiscoveryItem
            {
                IpAddress = "192.168.1.223",
                MacAddress = "DC:EE:14:0E:AA:5C",
                Model = "IPBP-2330M-M-Lite",
                SerialNumber = "2202380200141700920754",
                SdkPort = 3000,
                HttpPort = 80,
                ActivationStatus = "Active",
                ConnectionStatus = "Expected device",
                VideoChannelCount = 1
            }
        ];

        return Task.FromResult(devices);
    }

    public string GetSummary() =>
        "Manual seed active. SDK discovery will be plugged in after demo code verification.";
}
