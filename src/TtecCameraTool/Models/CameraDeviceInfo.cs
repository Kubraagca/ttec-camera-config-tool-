namespace TtecCameraTool.Models;

public sealed class CameraDeviceInfo
{
    public string Model { get; set; } = "-";
    public string SerialNumber { get; set; } = "-";
    public string MacAddress { get; set; } = "-";
    public string FirmwareVersion { get; set; } = "Pending SDK cmd";
    public int SdkPort { get; set; }
    public int HttpPort { get; set; }
    public int ChannelCount { get; set; }
    public string LoginStatusText { get; set; } = "Not logged in";
    public string ConnectionSummary { get; set; } = "No active session";
}
