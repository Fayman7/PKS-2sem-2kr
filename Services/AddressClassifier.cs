using System.Net;
using System.Net.Sockets;

namespace NetworkConnectionAnalyzer.Services;

public static class AddressClassifier
{
    public static string Classify(IPAddress address)
    {
        if (IPAddress.IsLoopback(address))
            return "loopback";

        if (address.AddressFamily == AddressFamily.InterNetworkV6)
        {
            if (address.IsIPv6LinkLocal)
                return "link-local (IPv6)";
            if (address.IsIPv6UniqueLocal)
                return "частный (IPv6 ULA)";
            return "публичный (IPv6)";
        }

        var bytes = address.GetAddressBytes();
        if (bytes.Length != 4)
            return "неизвестный";

        if (bytes[0] == 10)
            return "частный (10.0.0.0/8)";

        if (bytes[0] == 172 && bytes[1] >= 16 && bytes[1] <= 31)
            return "частный (172.16.0.0/12)";

        if (bytes[0] == 192 && bytes[1] == 168)
            return "частный (192.168.0.0/16)";

        if (bytes[0] == 169 && bytes[1] == 254)
            return "link-local (169.254.0.0/16)";

        return "публичный";
    }

    public static string? ClassifyHost(string host)
    {
        if (IPAddress.TryParse(host, out var address))
            return Classify(address);

        return null;
    }
}
