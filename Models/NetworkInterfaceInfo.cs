using System.Net.NetworkInformation;
using NetworkConnectionAnalyzer.Helpers;

namespace NetworkConnectionAnalyzer.Models;

public class NetworkInterfaceInfo
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<IpAddressInfo> IpAddresses { get; set; } = new();
    public string MacAddress { get; set; } = string.Empty;
    public OperationalStatus Status { get; set; }
    public long SpeedBitsPerSecond { get; set; }
    public NetworkInterfaceType InterfaceType { get; set; }

    public string DisplayName => $"{Name} ({Status})";

    public string IpAddressDisplay => FormattingHelper.FormatIpAddresses(IpAddresses);
    public string SubnetMaskDisplay => FormattingHelper.FormatSubnetMasks(IpAddresses);
    public string StatusDisplay => Status.ToString();
    public string SpeedDisplay => FormattingHelper.FormatSpeed(SpeedBitsPerSecond);
    public string TypeDisplay => InterfaceType.ToString();
}
