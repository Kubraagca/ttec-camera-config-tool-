namespace TtecCameraTool.Models;

public sealed class CameraDiscoveryItem
{
    public string IpAddress { get; set; } = string.Empty;
    public string MacAddress { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string SerialNumber { get; set; } = string.Empty;
    public int SdkPort { get; set; }
    public int HttpPort { get; set; }
    public string ActivationStatus { get; set; } = "Active";
    public string ConnectionStatus { get; set; } = "Reachable";
    public int VideoChannelCount { get; set; } = 1;
}
