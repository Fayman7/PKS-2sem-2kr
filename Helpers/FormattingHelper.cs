using System.Net.NetworkInformation;
using System.Text;
using NetworkConnectionAnalyzer.Models;

namespace NetworkConnectionAnalyzer.Helpers;

public static class FormattingHelper
{
    public static string FormatMacAddress(PhysicalAddress address)
    {
        var bytes = address.GetAddressBytes();
        if (bytes.Length == 0)
            return "—";

        return string.Join("-", bytes.Select(b => b.ToString("X2")));
    }

    public static string FormatSpeed(long speedBitsPerSecond)
    {
        if (speedBitsPerSecond < 0)
            return "неизвестно";

        var megabits = speedBitsPerSecond / 1_000_000.0;
        return $"{megabits:F0} Мбит/с";
    }

    public static string FormatIpAddresses(IEnumerable<IpAddressInfo> addresses)
    {
        if (!addresses.Any())
            return "—";

        return string.Join(", ", addresses.Select(a => a.Address));
    }

    public static string FormatSubnetMasks(IEnumerable<IpAddressInfo> addresses)
    {
        var masks = addresses
            .Select(a => a.SubnetMask)
            .Where(m => !string.IsNullOrEmpty(m))
            .Distinct()
            .ToList();

        return masks.Count == 0 ? "—" : string.Join(", ", masks);
    }

    public static Dictionary<string, string> ParseQueryString(string? query)
    {
        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (string.IsNullOrEmpty(query))
            return result;

        var trimmed = query.TrimStart('?');
        if (string.IsNullOrEmpty(trimmed))
            return result;

        foreach (var pair in trimmed.Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var parts = pair.Split('=', 2);
            var key = Uri.UnescapeDataString(parts[0]);
            var value = parts.Length > 1 ? Uri.UnescapeDataString(parts[1]) : string.Empty;
            result[key] = value;
        }

        return result;
    }

    public static string FormatQueryParameters(Dictionary<string, string> parameters)
    {
        if (parameters.Count == 0)
            return "—";

        var builder = new StringBuilder();
        foreach (var (key, value) in parameters)
        {
            builder.AppendLine($"  {key} = {value}");
        }

        return builder.ToString().TrimEnd();
    }
}
