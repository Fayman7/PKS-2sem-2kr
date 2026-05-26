using System.Net.NetworkInformation;
using System.Net.Sockets;
using NetworkConnectionAnalyzer.Helpers;
using NetworkConnectionAnalyzer.Models;

namespace NetworkConnectionAnalyzer.Services;

public class NetworkInterfaceService
{
    public IReadOnlyList<NetworkInterfaceInfo> GetAllInterfaces()
    {
        return NetworkInterface.GetAllNetworkInterfaces()
            .Select(MapInterface)
            .OrderBy(i => i.Name)
            .ToList();
    }

    private static NetworkInterfaceInfo MapInterface(NetworkInterface networkInterface)
    {
        var properties = networkInterface.GetIPProperties();
        var ipAddresses = properties.UnicastAddresses
            .Where(u => u.Address.AddressFamily == AddressFamily.InterNetwork)
            .Select(u => new IpAddressInfo
            {
                Address = u.Address.ToString(),
                SubnetMask = u.IPv4Mask?.ToString() ?? "—"
            })
            .ToList();

        return new NetworkInterfaceInfo
        {
            Id = networkInterface.Id,
            Name = networkInterface.Name,
            Description = networkInterface.Description,
            IpAddresses = ipAddresses,
            MacAddress = FormattingHelper.FormatMacAddress(networkInterface.GetPhysicalAddress()),
            Status = networkInterface.OperationalStatus,
            SpeedBitsPerSecond = networkInterface.Speed,
            InterfaceType = networkInterface.NetworkInterfaceType
        };
    }
}
